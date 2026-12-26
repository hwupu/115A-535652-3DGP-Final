using System;
using Project3DGP.Game.Golf;
using UnityEngine;

namespace Project3DGP.Game.Scoring
{
    /// <summary>
    /// Stroke count for one level attempt (#18, architecture §4.6). LevelManager (#27) wires ShotTaken to
    /// CountStroke, exposes this as ILevelFlow.Strokes to the HUD, and calls ResetScore on retry.
    /// </summary>
    public class ScoreKeeper : MonoBehaviour, IStrokeCounter
    {
        const int CompletionPoints = 10_000;
        const int PointsPerStroke = 300;

        public int Strokes { get; private set; }

        public event Action<int> StrokesChanged;

        /// <summary>One accepted ShotController.ShotTaken event is one stroke, whatever the club or outcome.</summary>
        public void CountStroke(ShotInfo shot)
        {
            Strokes++;
            StrokesChanged?.Invoke(Strokes);
        }

        /// <summary>Only whole seconds earn points. Keep the precise time for best-result tie breaks.</summary>
        public LevelResult BuildResult(float remainingSeconds)
        {
            int points = CompletionPoints - PointsPerStroke * Strokes + Mathf.FloorToInt(remainingSeconds);
            return new LevelResult(gameObject.scene.name, Strokes, remainingSeconds, Mathf.Max(0, points));
        }

        public void ResetScore()
        {
            Strokes = 0;
            StrokesChanged?.Invoke(Strokes);
        }

        internal void RestoreStrokes(int strokes)
        {
            Strokes = strokes;
            StrokesChanged?.Invoke(strokes);
        }
    }
}
