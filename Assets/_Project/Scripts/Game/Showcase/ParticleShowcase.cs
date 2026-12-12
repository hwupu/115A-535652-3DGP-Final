using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project3DGP.Game.Showcase
{
    /// <summary>One particle effect on display: what it is, what triggers it in the game, where the camera looks.</summary>
    [Serializable]
    public class ParticleStation
    {
        public string Title = "Effect";
        [Tooltip("What triggers it in the game (shown under the title).")]
        public string Trigger = "";
        public ParticleSystem Effect;
        [Tooltip("What the camera looks at. Empty = the effect.")]
        public Transform Focus;
        [Tooltip("Camera position relative to the focus.")]
        public Vector3 ViewOffset = new(0f, 1.5f, -4f);
    }

    /// <summary>
    /// Recording scene for the slides (#54; Form A: particle systems must be shown as video). The game's particle
    /// prefabs (Prefabs/FX) stand in a row next to the props they belong to; the camera glides from one to the next.
    /// One-shot effects replay every few seconds while selected; looping ones simply run.
    ///   Left / Right   previous / next effect        Space   replay now
    ///   P              tour: every effect in turn     H       hide the captions (clean footage)
    /// L2 / L3 owners: add your effect to the scene and a row to Stations in the Inspector.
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

        void Start()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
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
            if (effect != null && !effect.main.loop && Time.time >= _nextReplay)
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
            cameraTransform.position = focus + stations[_index].ViewOffset;
            cameraTransform.rotation = Quaternion.LookRotation(focus - cameraTransform.position);
        }

        void Step(int direction) => Select(((_index + direction) % stations.Count + stations.Count) % stations.Count);

        void Select(int index)
        {
            _index = index;
            _nextTourStep = Time.time + tourSeconds;
            Replay();
        }

        void Replay()
        {
            var effect = stations[_index].Effect;
            _nextReplay = Time.time + repeatSeconds;
            if (effect == null)
                return;
            if (effect.main.loop)
            {
                if (!effect.isPlaying)
                    effect.Play(true);
                return;
            }
            effect.Clear(true);
            effect.Play(true);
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
            ShowcaseOverlay.Caption($"{_index + 1}/{stations.Count}   {station.Title}", station.Trigger);
        }
    }
}
