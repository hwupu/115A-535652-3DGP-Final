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
        public int Strokes { get; private set; }

        public event Action<int> StrokesChanged;

        /// <summary>One accepted ShotController.ShotTaken event is one stroke, whatever the club or outcome.</summary>
        public void CountStroke(ShotInfo shot)
        {
            Strokes++;
            StrokesChanged?.Invoke(Strokes);
        }

        /// <summary>Snapshot this level's result. Score stays 0 until the formula is implemented in #43.</summary>
        public LevelResult BuildResult(float remainingSeconds) =>
            new(gameObject.scene.name, Strokes, remainingSeconds, score: 0);

        public void ResetScore()
        {
            Strokes = 0;
            StrokesChanged?.Invoke(Strokes);
        }
    }
}
