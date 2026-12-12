using Project3DGP.Game.Golf;
using Project3DGP.Game.Session;
using UnityEngine;

namespace Project3DGP.Game.Levels.Desert
{
    /// <summary>
    /// L2 bonus banner (#75), the desert version of L1's splash trap: hitting the banner with the ball levels the
    /// hamster up to Bonus Level once, which applies that level's unlocks from GameSession (level 2 = Sledgehammer).
    /// The banner is a BallHitTarget OUTSIDE Gameplay/Goal, so the level's goals don't require it (optional bonus).
    /// BallHitTarget does the hit detection and its own feedback (Flip Part, Show / Hide When Met); this script adds
    /// the level-up and an optional effect and sound. The level-up notice appears by itself (GameSession event).
    /// If the player is already at Bonus Level (e.g. got the Sledgehammer in L1), it gives nothing more.
    /// </summary>
    [RequireComponent(typeof(BallHitTarget))]
    public class DesertBannerBonus : MonoBehaviour
    {
        [Tooltip("The player level this bonus brings the hamster up to (2 = Sledgehammer, see GameSession's unlock table).")]
        [SerializeField] int bonusLevel = 2;
        [Tooltip("Optional: a particle effect played when the banner is hit.")]
        [SerializeField] ParticleSystem hitEffect;
        [Tooltip("Optional: a sound played when the banner is hit.")]
        [SerializeField] AudioClip hitSound;

        BallHitTarget _target;

        /// <summary>XP given by the hit (0 if already at Bonus Level or there is no GameSession).</summary>
        public int LastXpGiven { get; private set; }

        void Awake() => _target = GetComponent<BallHitTarget>();
        void OnEnable() => _target.Reached += OnReached;
        void OnDisable() => _target.Reached -= OnReached;

        void OnReached(Scoring.LevelGoal _)
        {
            if (hitEffect != null)
                hitEffect.Play();
            DesertAudio.Play(hitSound, transform.position);

            // Top the XP up to exactly what Bonus Level needs: GameSession levels up and applies the unlocks.
            var session = GameSession.Instance;
            if (session == null || session.PlayerLevel >= bonusLevel)
            {
                LastXpGiven = 0;
                return;
            }
            LastXpGiven = Mathf.Max(0, session.XpForLevel(bonusLevel) - session.Xp);
            session.AddXp(LastXpGiven);
        }
    }
}
