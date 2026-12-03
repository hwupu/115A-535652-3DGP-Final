using System;
using Project3DGP.Game.Danger;
using Project3DGP.Game.Flow;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Scoring;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project3DGP.Game.Player
{
    /// <summary>
    /// Development helper (#88): does the avatar wiring that LevelManager (#27, Pongpat) does in the game, so the
    /// avatar can be tried in the Shot Test Area. Not part of the game. TEMP(#27): it also stands in for LevelManager
    /// in level scenes as Systems/AvatarWiring_TEMP (Magic > Level > Add Ball, Shot and Avatar); delete that object
    /// once LevelManager does this wiring.
    ///   ball stops -> TeleportTo     shot -> PlaySwing     club change -> SetTool     aiming -> FaceYaw
    ///   exit opened -> WalkTo(exit.WalkTarget) (LevelManager then loads the next level; here it only logs)
    /// Test keys (Input System): C = PlayCelebrate, X = PlayFail, G = open the exit (as if all goals were met).
    /// TEMP(#27): also a minimal ILevelFlow, so the HUD menu button, Esc and the pause dialog work in the levels:
    /// pause (timeScale 0, shot input off), Retry (reloads the scene), Main menu (loads MainMenu).
    /// Optional timer, strokes and goals (L1, Magic > Level > Garden: Turn On Timer; empty = none, as in L2/L3), wired
    /// as docs/danger-timer.md and docs/cup-scoring.md describe for LevelManager:
    ///   Start -> danger.Begin     shot -> danger.ApplyShot + score.CountStroke     ball stops -> danger.OnBallAtRest
    ///   pause -> danger.Pause / Resume     danger Failed -> the level fails (as ForceFail)
    ///   all goals met -> danger.Pause, GameSession.RecordResult, LevelCompleted, exit.Open
    /// ILevelCheats: GodKeys F6 fails the level (LevelFailed -> cat wakes up in L1, then the time-up dialog).
    /// </summary>
    public class GolferAvatarTestWiring : MonoBehaviour, ILevelFlow, ILevelCheats
    {
        [SerializeField] ShotController shot;
        [SerializeField] GolfBall ball;
        [SerializeField] GolferAvatar avatar;
        [Tooltip("Optional: the level's exit (#38).")]
        [SerializeField] LevelExit exit;
        [Tooltip("On = the avatar teleports to the ball when it stops (classic). Off = explore mode (#19): " +
                 "PlayerModeController lets the player walk to the ball; the stance is kept only while shooting.")]
        [SerializeField] bool teleportToBall = true;
        [Header("Optional: timer, strokes, goals (TEMP(#27))")]
        [Tooltip("The level's DangerManager (#7). Empty = no timer.")]
        [SerializeField] DangerManager danger;
        [Tooltip("The level's ScoreKeeper (#18). Empty = no strokes.")]
        [SerializeField] ScoreKeeper score;
        [Tooltip("The level's LevelGoals (#18). Empty = only the G key / GodKeys open the exit.")]
        [SerializeField] LevelGoals goals;

        // ---------- TEMP(#27) ILevelFlow: LevelManager does all of this ----------
        public LevelPhase Phase => _failed ? LevelPhase.Failed : _completed || (exit != null && exit.IsOpen) ? LevelPhase.Completed : LevelPhase.Playing;
        public IDangerTimer Danger => danger;   // DangerManager (#7)
        public IStrokeCounter Strokes => score; // ScoreKeeper (#18)
        public bool IsPaused { get; private set; }
        public event Action<bool> PausedChanged;
        public event Action LevelStarted;
        public event Action<LevelResult> LevelCompleted;
        public event Action LevelFailed;

        bool _failed, _completed;

        /// <summary>GodKeys F6 (#143) and the timer running out: the cat wakes, LevelMenus shows the time-up dialog.</summary>
        public void ForceFail()
        {
            if (Phase != LevelPhase.Playing)
                return;
            _failed = true;   // first: unpausing must not resume the timer (and re-enter here through Failed)
            SetPaused(false);
            if (danger != null)
                danger.Pause();
            shot.InputEnabled = false;
            LevelFailed?.Invoke();
        }

        public void SetPaused(bool paused)
        {
            if (paused == IsPaused)
                return;
            IsPaused = paused;
            if (danger != null)
            {
                if (paused) danger.Pause();
                else if (Phase == LevelPhase.Playing) danger.Resume();
            }
            Time.timeScale = paused ? 0f : 1f;
            shot.InputEnabled = !paused && (exit == null || !exit.IsOpen);
            PausedChanged?.Invoke(paused);
        }

        public void Retry()
        {
            SetPaused(false);
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void GoToMainMenu()
        {
            SetPaused(false);
            SceneManager.LoadScene(GameScenes.MainMenu);
        }

        void OnDestroy()
        {
            if (IsPaused)
                Time.timeScale = 1f;
        }

        void Start()
        {
            avatar.SetTool(shot.CurrentClub);
            avatar.TeleportTo(ball.Position, shot.AimYaw);
            if (danger != null)
                danger.Begin();
            LevelStarted?.Invoke();
        }

        void OnEnable()
        {
            ball.CameToRest += OnCameToRest;
            shot.ShotTaken += OnShotTaken;
            shot.ClubChanged += avatar.SetTool;
            if (exit != null)
                exit.Opened += OnExitOpened;
            if (danger != null)
                danger.StateChanged += OnDangerChanged;
            if (goals != null)
                goals.AllMet += OnAllGoalsMet;
        }

        void OnDisable()
        {
            ball.CameToRest -= OnCameToRest;
            shot.ShotTaken -= OnShotTaken;
            shot.ClubChanged -= avatar.SetTool;
            if (exit != null)
                exit.Opened -= OnExitOpened;
            if (danger != null)
                danger.StateChanged -= OnDangerChanged;
            if (goals != null)
                goals.AllMet -= OnAllGoalsMet;
        }

        void OnDangerChanged(DangerState state)
        {
            if (state == DangerState.Failed)
                ForceFail();
        }

        // Called by the cup before the ball stops: pause first, so the last shot can't fail the level (danger-timer.md).
        void OnAllGoalsMet()
        {
            if (Phase != LevelPhase.Playing)
                return;
            _completed = true;
            if (danger != null)
                danger.Pause();
            var result = score != null
                ? score.BuildResult(danger != null ? danger.RemainingSeconds : 0f)
                : new LevelResult(SceneManager.GetActiveScene().name, 0, danger != null ? danger.RemainingSeconds : 0f, 0);
            var session = Session.GameSession.Instance;
            if (session != null)
                session.RecordResult(result);
            LevelCompleted?.Invoke(result);
            if (exit != null)
                exit.Open();
        }

        void Update()
        {
            // Only while the player can shoot: input off (pause, game over, GodKeys demo shot) keeps the avatar's own facing.
            if (shot.InputEnabled && shot.Phase == ShotPhase.Aiming && ball.IsAtRest && !avatar.IsWalking && (exit == null || !exit.IsOpen))
                avatar.FaceYaw(shot.AimYaw);   // TEMP(#19): CameraRig.AimYaw

            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard == null)
                return;
            if (keyboard.cKey.wasPressedThisFrame)
                avatar.PlayCelebrate();
            if (keyboard.xKey.wasPressedThisFrame)
                avatar.PlayFail();
            if (keyboard.gKey.wasPressedThisFrame && exit != null)
                exit.Open();
        }

        void OnExitOpened()
        {
            shot.InputEnabled = false;
            avatar.WalkTo(exit.WalkTarget.position, () => Debug.Log("[TEMP(#27)] Hamster reached the exit: LevelManager loads the next level here."));
        }

        void OnCameToRest()
        {
            if (danger != null)
                danger.OnBallAtRest();
            if (teleportToBall && (exit == null || !exit.IsOpen))
                avatar.TeleportTo(ball.Position, shot.AimYaw);
        }

        void OnShotTaken(ShotInfo info)
        {
            if (danger != null)
                danger.ApplyShot(info);
            if (score != null)
                score.CountStroke(info);
            avatar.PlaySwing(info.Club);
        }
    }
}
