using System;
using System.Collections;
using System.Collections.Generic;
using Project3DGP.Game.Levels.Lake;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project3DGP.Game.Showcase
{
    /// <summary>One particle effect on display: what it is, what triggers it in the game, where the camera looks.</summary>
    [Serializable]
    public class ParticleStation
    {
        public string Title = "Effect";
        [Tooltip("Where it is used, e.g. \"L2 Windy Desert\" (shown under the title).")]
        public string Level = "";
        [Tooltip("What triggers it in the game (shown under the title).")]
        public string Trigger = "";
        public ParticleSystem Effect;
        [Tooltip("What the camera looks at. Empty = the effect.")]
        public Transform Focus;
        [Tooltip("Camera position relative to the focus.")]
        public Vector3 ViewOffset = new(0f, 1.5f, -4f);
        [Tooltip("Optional: the level's sky, shown while this effect is selected.")]
        public Material Sky;
        [Tooltip("Sun and ambient light while this effect is selected (1 = day). Dusk shows pale and glowing particles better.")]
        [Range(0f, 1f)] public float Daylight = 1f;

        [Tooltip("Looping effects that come in bursts (ice gusts): start again this often, so the camera never waits. 0 = just runs.")]
        public float LoopRestartSeconds;

        [Header("Effects that a script emits in the game")]
        [Tooltip("Optional: the ball. It moves from Ball From to Ball To, then the effect bursts (Emit Count).")]
        public Transform Ball;
        [Tooltip("Relative to the station.")]
        public Vector3 BallFrom, BallTo;
        public float BallSeconds = 0.5f;
        [Tooltip("Particles of the burst when the ball arrives.")]
        public int EmitCount;
        [Tooltip("On = the ball leaves twin skid marks on its way, as LakeBallSnow does on ice (no burst).")]
        public bool Skid;
        [Tooltip("Optional: the ice cracks that open while the chips fly (LakeCrackSpread, as in L3).")]
        public Renderer[] Cracks = Array.Empty<Renderer>();
    }

    /// <summary>
    /// Recording scene for the slides (#54; Form A: particle systems must be shown as video). Every particle effect of
    /// the three levels stands next to the props it belongs to, sorted from the most eye-catching to the least; the
    /// camera cuts from one to the next. One-shot effects replay every few seconds while selected; looping ones simply run.
    /// Effects that a script emits in the game (snow impact, ice skid, crack chips) are acted out with the ball or the cracks.
    ///   Left / Right   previous / next effect        Space   replay now
    ///   P              tour: every effect in turn     H       hide the captions (clean footage)
    /// Built by Magic > Showcase > Build Particle Effects Scene.
    /// </summary>
    public class ParticleShowcase : MonoBehaviour
    {
        [Tooltip("The camera to move. Empty = the main camera.")]
        [SerializeField] Transform cameraTransform;
        [SerializeField] List<ParticleStation> stations = new();
        [Tooltip("A one-shot effect replays this often while it is selected (seconds).")]
        [SerializeField] float repeatSeconds = 2.5f;
        [Tooltip("Seconds on each effect during the tour (P).")]
        [SerializeField] float tourSeconds = 6f;
        [Tooltip("Seconds the camera takes to glide to the next effect (about).")]
        [SerializeField] float glideSeconds = 0.8f;
        [Tooltip("On = the tour starts with Play mode.")]
        [SerializeField] bool startTour;

        int _index;
        float _nextReplay, _nextTourStep;
        bool _touring, _hidden;
        Vector3 _cameraVelocity;
        Coroutine _act;
        Light _sun;
        float _sunIntensity;

        const float CutDistance = 12f;   // further apart than this: cut instead of gliding

        void Start()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
            _sun = RenderSettings.sun != null ? RenderSettings.sun : FindAnyObjectByType<Light>();
            if (_sun != null)
                _sunIntensity = _sun.intensity;
            if (stations.Count == 0)
                return;
            Select(0);
            SnapCamera();
            if (startTour)
                ToggleTour();
        }

        void Update()
        {
            if (stations.Count == 0)
                return;
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.rightArrowKey.wasPressedThisFrame) Step(1);
                if (keyboard.leftArrowKey.wasPressedThisFrame) Step(-1);
                if (keyboard.spaceKey.wasPressedThisFrame) Replay();
                if (keyboard.pKey.wasPressedThisFrame) ToggleTour();
                if (keyboard.hKey.wasPressedThisFrame) _hidden = !_hidden;
            }

            var effect = stations[_index].Effect;
            if (effect != null && (!effect.main.loop || stations[_index].LoopRestartSeconds > 0f || IsActed(stations[_index])) && Time.time >= _nextReplay)
                Replay();
            if (_touring && Time.time >= _nextTourStep)
                Step(1);
        }

        void LateUpdate()
        {
            if (cameraTransform == null || stations.Count == 0)
                return;
            var focus = FocusPoint(stations[_index]);
            var target = focus + stations[_index].ViewOffset;
            cameraTransform.position = Vector3.SmoothDamp(cameraTransform.position, target, ref _cameraVelocity, glideSeconds * 0.35f);
            var look = Quaternion.LookRotation(focus - cameraTransform.position);
            cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, look, 1f - Mathf.Exp(-8f * Time.deltaTime));
        }

        static Vector3 FocusPoint(ParticleStation station) =>
            station.Focus != null ? station.Focus.position : station.Effect != null ? station.Effect.transform.position : Vector3.zero;

        void SnapCamera()
        {
            if (cameraTransform == null)
                return;
            var focus = FocusPoint(stations[_index]);
            _cameraVelocity = Vector3.zero;
            cameraTransform.position = focus + stations[_index].ViewOffset;
            cameraTransform.rotation = Quaternion.LookRotation(focus - cameraTransform.position);
        }

        void Step(int direction) => Select(((_index + direction) % stations.Count + stations.Count) % stations.Count);

        internal IReadOnlyList<ParticleStation> Stations => stations;

        internal void Select(int index)
        {
            var from = FocusPoint(stations[_index]);
            _index = index;
            var sky = stations[index].Sky;
            if (sky != null && RenderSettings.skybox != sky)
                RenderSettings.skybox = sky;
            RenderSettings.ambientIntensity = stations[index].Daylight;
            if (_sun != null)
                _sun.intensity = _sunIntensity * stations[index].Daylight;
            DynamicGI.UpdateEnvironment();
            if (Vector3.Distance(from, FocusPoint(stations[index])) > CutDistance)
                SnapCamera();
            _nextTourStep = Time.time + tourSeconds;
            Replay();
        }

        void Replay()
        {
            var effect = stations[_index].Effect;
            _nextReplay = Time.time + repeatSeconds;
            if (_act != null)
                StopCoroutine(_act);
            _act = null;
            if (effect == null)
                return;
            if (IsActed(stations[_index]))
            {
                _nextReplay += 1.5f;
                _act = StartCoroutine(Act(stations[_index]));
                return;
            }
            var restart = stations[_index].LoopRestartSeconds;
            if (restart > 0f)
                _nextReplay = Time.time + restart;
            else if (effect.main.loop)
            {
                if (!effect.isPlaying)
                    effect.Play(true);
                return;
            }
            effect.Clear(true);
            effect.Play(true);
        }

        static bool IsActed(ParticleStation station) => station.Ball != null || station.Cracks.Length > 0;

        // Plays what triggers the effect in the game: the ball slides or drops, or the ice cracks open.
        IEnumerator Act(ParticleStation station)
        {
            var effect = station.Effect;
            effect.Clear(true);
            if (station.Cracks.Length > 0)
            {
                const float spreadSeconds = 2.2f, spreadEnd = 0.45f;   // every crack is open at 0.45 of LakeCrackSpread's progress
                var spread = new LakeCrackSpread(station.Cracks, Array.Empty<LineRenderer>());
                for (var t = 0f; t < spreadSeconds; t += Time.deltaTime)
                {
                    spread.Draw(0.1f + (spreadEnd - 0.1f) * t / spreadSeconds, effect);
                    yield return null;
                }
                yield break;
            }

            var origin = station.Ball.parent.position;
            Vector3 from = origin + station.BallFrom, to = origin + station.BallTo;
            var forward = (to - from).normalized;
            var nextSkid = 0f;
            for (var t = 0f; t < station.BallSeconds; t += Time.deltaTime)
            {
                station.Ball.position = Vector3.Lerp(from, to, t / station.BallSeconds);
                if (station.Skid)
                {
                    if (!effect.isPlaying) effect.Play(false);
                    station.Ball.Rotate(Vector3.Cross(Vector3.up, forward), 720f * Time.deltaTime, Space.World);
                    for (; nextSkid <= t; nextSkid += 0.02f)   // one pair per physics step, as in the game
                        EmitSkid(effect, Vector3.Lerp(from, to, nextSkid / station.BallSeconds), forward,
                            Vector3.Distance(from, to) / station.BallSeconds);
                }
                yield return null;
            }
            station.Ball.position = to;
            if (station.Skid)
                yield break;
            effect.transform.SetPositionAndRotation(new Vector3(to.x, origin.y + 0.02f, to.z), Quaternion.LookRotation(Vector3.up));
            if (!effect.isPlaying) effect.Play(false);
            effect.Emit(station.EmitCount);
        }

        // The same paired streaks as LakeBallSnow.Skid.
        static void EmitSkid(ParticleSystem effect, Vector3 ball, Vector3 forward, float speed)
        {
            var side = Vector3.Cross(Vector3.up, -forward);
            var drift = -forward * Mathf.Clamp(speed * 0.12f, 0.4f, 2f);
            for (var sign = -1; sign <= 1; sign += 2)
                effect.Emit(new ParticleSystem.EmitParams
                {
                    position = new Vector3(ball.x, ball.y - 0.075f, ball.z) + side * (sign * 0.035f),
                    velocity = drift + side * (sign * 0.18f),
                }, 1);
        }

        void ToggleTour()
        {
            _touring = !_touring;
            _nextTourStep = Time.time + tourSeconds;
        }

        void OnGUI()
        {
            if (_hidden || stations.Count == 0)
                return;
            ShowcaseOverlay.Help((_touring ? "P stop tour" : "P tour") + "   ·   Left / Right previous / next   ·   Space replay   ·   H hide text");
            var station = stations[_index];
            ShowcaseOverlay.Caption($"{_index + 1}/{stations.Count}   {station.Title}",
                string.IsNullOrEmpty(station.Level) ? station.Trigger : $"{station.Level}   ·   {station.Trigger}");
        }
    }
}
