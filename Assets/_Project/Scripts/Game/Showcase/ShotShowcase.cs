using System.Collections;
using System.Collections.Generic;
using Project3DGP.Core.Cameras;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project3DGP.Game.Showcase
{
    /// <summary>
    /// Recording scene for the slides (#54): the hamster's swing with every club. Stands in for the level wiring
    /// (like GolferAvatarTestWiring) but keeps the hamster on the tee: after each shot the ball comes back.
    ///   P      auto demo: every club in turn (switch, swing, scripted flight to that club's typical distance), looping
    ///   1-3 / wheel + left click   a real shot (aim = camera direction, as in the game)
    ///   R      ball back to the tee now          F   camera on the hamster / on the ball
    ///   H      hide the captions (clean footage)
    /// The impact sparks and the shot / bounce sounds come from the same components as in the levels
    /// (ShotImpactEffect, GameplaySounds). Built by Magic > Showcase > Build Shot + Clubs Scene.
    /// </summary>
    public class ShotShowcase : MonoBehaviour
    {
        const float SwingImpactDelay = 0.4f;   // as GodKeys: the ball leaves at the swing's impact

        [SerializeField] ShotController shot;
        [SerializeField] GolfBall ball;
        [SerializeField] GolferAvatar avatar;
        [Tooltip("Optional: the orbit camera (F switches its target between the hamster and the ball).")]
        [SerializeField] OrbitFollowCamera orbit;
        [Tooltip("Direction of the auto demo shots (degrees around Y, 0 = +Z).")]
        [SerializeField] float downrangeYaw;
        [Tooltip("Power of the auto demo shots (0..1 of the club's speed range); sets the landing distance.")]
        [SerializeField, Range(0f, 1f)] float demoPower = 0.75f;
        [Tooltip("Seconds between switching the club and the swing (time to see the new tool).")]
        [SerializeField] float pauseBeforeShot = 1.2f;
        [Tooltip("Seconds the ball lies where it landed before it comes back to the tee.")]
        [SerializeField] float resetDelay = 1.5f;
        [Tooltip("On = the auto demo starts with Play mode.")]
        [SerializeField] bool startAutoDemo;

        Vector3 _tee;
        Coroutine _demo, _reset;
        bool _hidden, _followBall;

        void Awake() => _tee = ball.Position;

        void OnEnable()
        {
            shot.ShotTaken += OnShotTaken;
            shot.ClubChanged += avatar.SetTool;
            ball.CameToRest += OnCameToRest;
        }

        void OnDisable()
        {
            shot.ShotTaken -= OnShotTaken;
            shot.ClubChanged -= avatar.SetTool;
            ball.CameToRest -= OnCameToRest;
        }

        void Start()
        {
            avatar.SetTool(shot.CurrentClub);
            avatar.TeleportTo(_tee, downrangeYaw);
            if (orbit != null)
                orbit.Target = avatar.transform;
            if (startAutoDemo)
                ToggleDemo();
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.pKey.wasPressedThisFrame) ToggleDemo();
                if (keyboard.rKey.wasPressedThisFrame) ReturnBall();
                if (keyboard.hKey.wasPressedThisFrame) _hidden = !_hidden;
                if (keyboard.fKey.wasPressedThisFrame && orbit != null)
                {
                    _followBall = !_followBall;
                    orbit.Target = _followBall ? ball.transform : avatar.transform;
                }
            }

            // Manual mode: the hamster turns with the aim (the camera's direction), as in the levels.
            if (_demo == null && shot.InputEnabled && shot.Phase == ShotPhase.Aiming && ball.IsAtRest && BallOnTee)
                avatar.FaceYaw(shot.AimYaw);
        }

        bool BallOnTee => (ball.Position - _tee).sqrMagnitude < 0.01f;

        void OnShotTaken(ShotInfo info)
        {
            if (_reset != null)
            {
                StopCoroutine(_reset);
                _reset = null;
            }
            avatar.PlaySwing(info.Club);
        }

        // A real shot stopped somewhere: bring the ball back after a moment (the demo does its own).
        void OnCameToRest()
        {
            if (_demo == null && _reset == null && !BallOnTee)
                _reset = StartCoroutine(ReturnLater());
        }

        IEnumerator ReturnLater()
        {
            yield return new WaitForSeconds(resetDelay);
            _reset = null;
            ReturnBall();
        }

        /// <summary>Ball back on the tee (a very short scripted hop; it stops there and raises CameToRest).</summary>
        void ReturnBall()
        {
            if (BallOnTee && ball.IsAtRest)
                return;
            ball.FlyTo(_tee, 0f, 0.1f, 0f);
        }

        void ToggleDemo()
        {
            if (_demo != null)
            {
                StopCoroutine(_demo);
                _demo = null;
                shot.InputEnabled = true;
                return;
            }
            if (_reset != null)
            {
                StopCoroutine(_reset);
                _reset = null;
            }
            shot.InputEnabled = false;   // no clicks in between; the demo picks the clubs itself
            _demo = StartCoroutine(Demo());
        }

        IEnumerator Demo()
        {
            while (true)
            {
                var clubs = new List<ClubProfile>(shot.AvailableClubs);
                if (clubs.Count == 0)
                    yield break;
                foreach (var club in clubs)
                {
                    if (!BallOnTee || !ball.IsAtRest)
                    {
                        ReturnBall();
                        yield return new WaitUntil(() => ball.IsAtRest);
                    }
                    shot.SelectClub(club);
                    avatar.TeleportTo(_tee, downrangeYaw);
                    yield return new WaitForSeconds(pauseBeforeShot);

                    var landed = false;
                    if (shot.TakeScriptedShot(LandingPoint(club), SwingImpactDelay, () => landed = true))
                        yield return new WaitUntil(() => landed);
                    yield return new WaitForSeconds(resetDelay);
                    ReturnBall();
                    yield return new WaitForSeconds(0.5f);
                }
            }
        }

        // The club's typical carry at demoPower: projectile range v^2 sin(2 pitch) / g, without drag.
        Vector3 LandingPoint(ClubProfile club)
        {
            var speed = Mathf.Lerp(club.MinSpeed, club.MaxSpeed, demoPower);
            var range = speed * speed * Mathf.Sin(2f * club.LaunchPitch * Mathf.Deg2Rad) / Mathf.Abs(Physics.gravity.y);
            range = Mathf.Clamp(range, 3f, 40f);
            return _tee + Quaternion.Euler(0f, downrangeYaw, 0f) * Vector3.forward * range;
        }

        void OnGUI()
        {
            if (_hidden)
                return;
            ShowcaseOverlay.Help(_demo != null
                ? "P stop auto demo   ·   F camera: hamster / ball   ·   right-drag orbit   ·   H hide text"
                : "P auto demo   ·   1-3 club   ·   click shoot   ·   R ball to tee   ·   F camera: hamster / ball   ·   right-drag orbit   ·   H hide text");
            var club = shot.CurrentClub;
            if (club == null)
                return;
            ShowcaseOverlay.Caption(club.DisplayName,
                $"Swing: {club.Swing}   ·   speed {club.MinSpeed:0}-{club.MaxSpeed:0} m/s   ·   aim cone {club.AimConeDegrees:0}°   ·   power marker {club.MarkerCycleSeconds:0.0} s");
        }
    }
}
