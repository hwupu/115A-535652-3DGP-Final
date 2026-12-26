using System;
using System.Collections;
using Project3DGP.Core.Movement;
using Project3DGP.Core.UI;
using Project3DGP.Game.Cameras;
using Project3DGP.Game.Controls;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Explore;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using Project3DGP.Game.Scoring;
using Project3DGP.Game.Session;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.Game.Flow
{
    /// <summary>
    /// One authored level's coordinator (#27): shot, timer, strokes, avatar, goals and exit.
    /// References are assigned by the level setup tool; no scene objects are constructed at runtime.
    /// Esc belongs to LevelMenus. The shared GolfInput supplies only the Retry shortcut here.
    /// </summary>
    [DisallowMultipleComponent]
    public class LevelManager : MonoBehaviour, ILevelFlow, ILevelCheats
    {
        [SerializeField] GolfBall ball;
        [SerializeField] ShotController shot;
        [SerializeField] GolferAvatar avatar;
        [SerializeField] CameraRig cameraRig;
        [SerializeField] DangerManager danger;
        [SerializeField] ScoreKeeper score;
        [SerializeField] LevelGoals goals;
        [SerializeField] LevelExit exit;
        [SerializeField] GolfInput input;
        [Tooltip("Optional authored full-screen fade. Empty = load the next scene directly.")]
        [SerializeField] ScreenFader fader;

        PlayerModeController _playerMode;
        CharacterWalker _walker;
        bool _started;
        bool _loading;
        Coroutine _restResolution;
        bool _restResolutionPending;
        LevelSnapshot _resume;

        public GolfBall Ball => ball;
        public ShotController Shot => shot;
        public GolferAvatar Avatar => avatar;
        public CameraRig CameraRig => cameraRig;
        public DangerManager DangerManager => danger;
        public ScoreKeeper Score => score;
        public LevelGoals Goals => goals;
        public LevelExit Exit => exit;
        public IDangerTimer Danger => danger;
        public IStrokeCounter Strokes => score;
        public LevelPhase Phase { get; private set; } = LevelPhase.Intro;
        public bool IsPaused { get; private set; }

        public event Action LevelStarted;
        public event Action<LevelResult> LevelCompleted;
        public event Action LevelFailed;
        public event Action<bool> PausedChanged;

        void OnEnable()
        {
            if (shot != null)
            {
                shot.ShotTaken += OnShotTaken;
                shot.ClubChanged += OnClubChanged;
            }
            if (ball != null) ball.CameToRest += OnBallAtRest;
            if (goals != null) goals.AllMet += OnAllMet;
            if (danger != null) danger.StateChanged += OnDangerChanged;
            if (input != null)
            {
                input.Acquire();
                input.Retry += Retry;
            }
            if (_started && Phase == LevelPhase.Playing)
            {
                if (!IsPaused) danger.Resume();
                if (ball.IsAtRest && danger.RemainingSeconds <= 0f)
                    QueueFinalRestResolution();
                RestorePlayingInput();
            }
        }

        void OnDisable()
        {
            CancelPendingRestResolution();
            if (shot != null)
            {
                shot.ShotTaken -= OnShotTaken;
                shot.ClubChanged -= OnClubChanged;
            }
            if (ball != null) ball.CameToRest -= OnBallAtRest;
            if (goals != null) goals.AllMet -= OnAllMet;
            if (danger != null)
            {
                danger.StateChanged -= OnDangerChanged;
                danger.Pause();
            }
            if (input != null)
            {
                input.Retry -= Retry;
                input.Release();
            }
            if (IsPaused)
            {
                IsPaused = false;
                Time.timeScale = 1f;
            }
        }

        void Start() => StartLevel();

        public void StartLevel()
        {
            // Retry reloads the authored scene, including its closed exit and original player placement.
            if (_started || _loading)
                return;
            if (ball == null || shot == null || avatar == null || danger == null || score == null ||
                goals == null || exit == null || input == null)
            {
                Debug.LogError("[Level] LevelManager needs ball, shot, avatar, danger, score, goals, exit and input references. " +
                               "Run Magic > Level > Add Level Systems, then Validate Level Scene.", this);
                if (shot != null) shot.InputEnabled = false;
                if (input != null) input.GameplayEnabled = false;
                return;
            }

            _playerMode = FindPlayerMode();
            _walker = avatar.GetComponent<CharacterWalker>();
            score.ResetScore();
            goals.ResetGoals();
            avatar.SetTool(shot.CurrentClub);
            if (_playerMode == null)
                avatar.TeleportTo(ball.Position, AimYaw);

            danger.Begin();
            if (!danger.IsRunning)
            {
                shot.InputEnabled = false;
                input.GameplayEnabled = false;
                return; // DangerManager explains an unset or invalid config in the Console.
            }
            var session = GameSession.Instance;
            if (session != null && session.PendingResume is { } saved)
            {
                session.PendingResume = null; // never reapply on Retry or the next level
                if (saved.LevelScene == gameObject.scene.name)
                    _resume = saved.Attempt;
            }
            _started = true;
            Phase = LevelPhase.Playing;
            RestorePlayingInput();
            LevelStarted?.Invoke();
        }

        float AimYaw => cameraRig != null ? cameraRig.AimYaw : shot.AimYaw;

        void LateUpdate()
        {
            // Every Start has now bound its listeners, selected clubs and initialized navigation.
            if (_resume != null)
            {
                var saved = _resume;
                _resume = null;
                saved.Restore(this, _playerMode);
                if (saved.FinalRestPending) QueueFinalRestResolution();
                RestorePlayingInput();
                return;
            }
            if (Phase == LevelPhase.Playing && !IsPaused && !_loading)
            {
                if (_restResolutionPending)
                {
                    // Other rest listeners may change the shooting mode after our own callback.
                    // No new gameplay input is accepted until the landing's physics step resolves.
                    shot.InputEnabled = false;
                    input.GameplayEnabled = false;
                    return;
                }
                if (shot.InputEnabled && shot.Phase == ShotPhase.Aiming && ball.IsAtRest && !avatar.IsWalking)
                    avatar.FaceYaw(AimYaw);
                return;
            }
            if (Phase == LevelPhase.Completed || Phase == LevelPhase.Failed)
            {
                // A ball-rest callback may already be queued on the explore controller when failure disables it.
                // Reassert the terminal lock after all callbacks, regardless of their subscription order.
                StopPlayerControl();
            }
        }

        void OnShotTaken(ShotInfo info)
        {
            if (Phase != LevelPhase.Playing || IsPaused || _loading)
                return;
            shot.InputEnabled = false;
            input.GameplayEnabled = false;
            // Count first: state listeners may complete a goal synchronously when the shot changes danger.
            score.CountStroke(info);
            danger.ApplyShot(info);
            if (Phase == LevelPhase.Playing)
                avatar.PlaySwing(info.Club);
        }

        void OnClubChanged(ClubProfile club)
        {
            if (avatar != null) avatar.SetTool(club);
        }

        void OnBallAtRest()
        {
            if (Phase != LevelPhase.Playing || _loading)
                return;
            if (danger.RemainingSeconds <= 0f)
            {
                QueueFinalRestResolution();
                return;
            }
            ResolveBallRest();
        }

        void QueueFinalRestResolution()
        {
            if (_restResolutionPending || Phase != LevelPhase.Playing || _loading)
                return;
            _restResolutionPending = true;
            shot.InputEnabled = false;
            input.GameplayEnabled = false;
            _restResolution = StartCoroutine(ResolveFinalRestAfterPhysics());
        }

        IEnumerator ResolveFinalRestAfterPhysics()
        {
            // Scripted flight can set its final Rigidbody position and publish CameToRest after
            // physics has run. Give that landing one completed physics step to deliver Cup triggers
            // before deciding that the last shot missed. This also waits naturally while paused.
            yield return new WaitForFixedUpdate();
            _restResolution = null;
            _restResolutionPending = false;
            if (Phase == LevelPhase.Playing && !_loading)
                ResolveBallRest();
        }

        void CancelPendingRestResolution()
        {
            if (_restResolution != null)
                StopCoroutine(_restResolution);
            _restResolution = null;
            _restResolutionPending = false;
        }

        void ResolveBallRest()
        {
            danger.OnBallAtRest();
            if (Phase != LevelPhase.Playing)
                return;
            if (_playerMode == null)
                avatar.TeleportTo(ball.Position, AimYaw);
            RestorePlayingInput();
        }

        public void SetPaused(bool paused)
        {
            if (paused == IsPaused || (paused && (Phase != LevelPhase.Playing || _loading)))
                return;
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            if (paused)
            {
                danger.Pause();
                shot.InputEnabled = false;
                input.GameplayEnabled = false;
            }
            else if (Phase == LevelPhase.Playing && !_loading)
            {
                danger.Resume(); // Flight suspension is independent of this menu pause.
                RestorePlayingInput();
            }
            PausedChanged?.Invoke(paused);
        }

        void RestorePlayingInput()
        {
            var playing = Phase == LevelPhase.Playing && !IsPaused && !_loading && !_restResolutionPending;
            // CameToRest may reach us before ShotController updates its own phase. The ball has already
            // stopped before it publishes that event, so use its state rather than callback order.
            // A guardian can kick a resting ball while the player is still exploring.
            input.GameplayEnabled = playing && (ball.IsAtRest || (_playerMode != null &&
                _playerMode.Mode == PlayerMode.Walking && shot.Phase == ShotPhase.Aiming));
            shot.InputEnabled = playing && ball.IsAtRest &&
                                (_playerMode == null || _playerMode.Mode == PlayerMode.Shooting);
        }

        void OnAllMet()
        {
            if (Phase != LevelPhase.Playing || _loading)
                return;
            // Stop failure resolution before processing a zero-budget winning shot's rest.
            Phase = LevelPhase.Completed;
            CancelPendingRestResolution();
            danger.Pause();
            SetPaused(false);
            var result = score.BuildResult(danger.RemainingSeconds);
            GameSession.Instance?.RecordResult(result);
            exit.Open();
            StopPlayerControl();
            if (cameraRig != null)
            {
                cameraRig.FollowShotsAutomatically = false;
                cameraRig.Player = avatar.transform;
                cameraRig.SetView(CameraView.ThirdPerson);
            }
            LevelCompleted?.Invoke(result);
            avatar.WalkTo(exit.WalkTarget.position, LoadNext);
        }

        void OnDangerChanged(DangerState state)
        {
            if (state == DangerState.Failed)
                FailLevel();
        }

        void FailLevel()
        {
            if (Phase != LevelPhase.Playing || _loading)
                return;
            Phase = LevelPhase.Failed;
            CancelPendingRestResolution();
            danger.Pause();
            SetPaused(false);
            StopPlayerControl();
            avatar.PlayFail();
            LevelFailed?.Invoke();
        }

        /// <summary>Dev hook for GodKeys F6: follows the same failure event path as an exhausted timer.</summary>
        public void ForceFail()
        {
            if (Phase != LevelPhase.Playing || _loading)
                return;
            danger.ForceFail();
        }

        void StopPlayerControl()
        {
            shot.InputEnabled = false;
            input.GameplayEnabled = false;
            if (_playerMode != null) _playerMode.enabled = false;
            if (_walker != null) _walker.enabled = false;
        }

        PlayerModeController FindPlayerMode()
        {
            foreach (var root in gameObject.scene.GetRootGameObjects())
                foreach (var mode in root.GetComponentsInChildren<PlayerModeController>(true))
                    if (mode.isActiveAndEnabled)
                        return mode;
            return null;
        }

        public void Retry() => RequestScene(gameObject.scene.path);

        public void GoToMainMenu() => RequestScene(GameScenes.MainMenu);

        public void LoadNext()
        {
            if (Phase != LevelPhase.Completed)
                return;
            var next = gameObject.scene.name switch
            {
                "L1_Garden" => "L2_Desert",
                "L2_Desert" => "L3_Lake",
                "L3_Lake" => GameScenes.Ending,
                _ => null,
            };
            RequestScene(next);
        }

        void RequestScene(string sceneName)
        {
            if (_loading)
                return;
            if (string.IsNullOrEmpty(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError("[Level] Cannot load the requested scene. Check Magic > Scenes > Sync Build Settings.", this);
                return;
            }
            _loading = true;
            CancelPendingRestResolution();
            danger?.Pause();
            SetPaused(false);
            if (shot != null) shot.InputEnabled = false;
            if (input != null) input.GameplayEnabled = false;
            StartCoroutine(ChangeScene(sceneName));
        }

        IEnumerator ChangeScene(string sceneName)
        {
            if (fader != null)
                yield return fader.FadeTo(1f, 0.25f);
            Time.timeScale = 1f;
            if (input != null) input.GameplayEnabled = true;
            SceneManager.LoadScene(sceneName);
        }

        internal bool FinalRestPending => _restResolutionPending;
        internal PlayerModeController Modes => _playerMode;
    }
}
