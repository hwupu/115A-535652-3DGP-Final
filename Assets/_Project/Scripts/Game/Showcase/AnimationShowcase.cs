using System;
using System.Collections.Generic;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace Project3DGP.Game.Showcase
{
    /// <summary>One animation clip of one character.</summary>
    [Serializable]
    public class AnimationEntry
    {
        public string Character = "";
        public string Title = "Clip";
        [Tooltip("When the game plays it (shown under the title).")]
        public string Trigger = "";
        public Animator Animator;
        public AnimationClip Clip;
        [Tooltip("Optional: the club in the hamster's hand for this clip.")]
        public ClubProfile Tool;
        public Transform Focus;
        [Tooltip("Camera position relative to the focus.")]
        public Vector3 ViewOffset = new(0f, 0.6f, -3f);
    }

    /// <summary>
    /// Recording scene for the slides (#54): every character animation clip, sorted from the most eye-catching to the
    /// least. Each clip plays directly on its character (a PlayableGraph over the Animator), so no game state is needed
    /// and it can repeat as often as you like: looping clips run, the others replay after a short pause.
    ///   Left / Right   previous / next clip          Space   replay now
    ///   P              tour: every clip in turn      H       hide the captions (clean footage)
    /// Built by Magic > Showcase > Build Character Animations Scene.
    /// </summary>
    public class AnimationShowcase : MonoBehaviour
    {
        [Tooltip("The camera to move. Empty = the main camera.")]
        [SerializeField] Transform cameraTransform;
        [SerializeField] GolferAvatar golfer;
        [SerializeField] List<AnimationEntry> entries = new();
        [Tooltip("Shortest time on each clip during the tour (P); longer clips play to the end.")]
        [SerializeField] float tourSeconds = 4f;
        [Tooltip("Pause on the last frame before a one-shot clip replays (seconds).")]
        [SerializeField] float replayPause = 0.6f;

        PlayableGraph _graph;
        int _index;
        float _nextReplay, _nextTourStep;
        bool _touring, _hidden;

        void Start()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
            if (entries.Count > 0)
                Select(0);
        }

        void OnDestroy() => StopClip();

        void Update()
        {
            if (entries.Count == 0)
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
            if (_touring && Time.time >= _nextTourStep)
                Step(1);
            else if (!entries[_index].Clip.isLooping && Time.time >= _nextReplay)
                Replay();
        }

        void Step(int direction) => Select(((_index + direction) % entries.Count + entries.Count) % entries.Count);

        internal int Count => entries.Count;

        internal void Select(int index)
        {
            _index = index;
            var entry = entries[index];
            if (golfer != null && entry.Tool != null)
                golfer.SetTool(entry.Tool);
            if (cameraTransform != null && entry.Focus != null)
            {
                var focus = entry.Focus.position;
                cameraTransform.position = focus + entry.ViewOffset;
                cameraTransform.rotation = Quaternion.LookRotation(focus - cameraTransform.position);
            }
            _nextTourStep = Time.time + TourTime(entry.Clip);
            Replay();
        }

        // One-shot clips play in full (at least once, then the pause); short ones repeat until tourSeconds is over.
        float TourTime(AnimationClip clip)
        {
            var once = clip.isLooping ? clip.length : clip.length + replayPause;
            return once * Mathf.Max(1f, Mathf.Ceil(tourSeconds / once));
        }

        void Replay()
        {
            StopClip();
            var entry = entries[_index];
            AnimationPlayableUtilities.PlayClip(entry.Animator, entry.Clip, out _graph);
            _nextReplay = Time.time + entry.Clip.length + replayPause;
        }

        void StopClip()
        {
            if (_graph.IsValid())
                _graph.Destroy();   // the character goes back to its own Animator Controller (Idle)
        }

        void ToggleTour()
        {
            _touring = !_touring;
            _nextTourStep = Time.time + TourTime(entries[_index].Clip);
        }

        void OnGUI()
        {
            if (_hidden || entries.Count == 0)
                return;
            ShowcaseOverlay.Help((_touring ? "P stop tour" : "P tour") + "   ·   Left / Right previous / next   ·   Space replay   ·   H hide text");
            var entry = entries[_index];
            ShowcaseOverlay.Caption($"{_index + 1}/{entries.Count}   {entry.Character}: {entry.Title}", entry.Trigger);
        }
    }
}
