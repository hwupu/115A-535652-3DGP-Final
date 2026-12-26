using Project3DGP.Game.Effects;
using Project3DGP.Game.Golf;
using Project3DGP.Game.Session;
using UnityEngine;

namespace Project3DGP.Game.Levels.Garden
{
    /// <summary>
    /// The water-splash trap (#31, proposal §7 L1), an optional bonus (PO 2026-12-03): hitting the target on the
    /// branch (a BallHitTarget outside Gameplay/Goal, so LevelGoals does not require it) splashes the pond and
    /// levels the hamster up once, which unlocks the second club (Lv2 = Sledgehammer, GameSession unlocks).
    /// Only up to Bonus Level: once the player is there, retrying the level gives the splash but no more XP.
    /// It stands clear of the cat's search area (GardenCat Search Centre): the ball often comes to rest in front of it.
    /// </summary>
    [RequireComponent(typeof(BallHitTarget))]
    public class GardenSplashTrap : MonoBehaviour
    {
        [Tooltip("The pond's splash (its BallTriggerEffect: particles + sound), played at Splash Point.")]
        [SerializeField] BallTriggerEffect splash;
        [Tooltip("Where the water splashes. Empty = the splash effect's own place.")]
        [SerializeField] Transform splashPoint;
        [Tooltip("The player level this bonus brings the hamster up to (2 = the second club).")]
        [SerializeField] int bonusLevel = 2;

        BallHitTarget _target;

        /// <summary>XP given by the last hit (0 if the player was already at Bonus Level or there is no session).</summary>
        public int LastXpGiven { get; private set; }

        void Awake() => _target = GetComponent<BallHitTarget>();
        void OnEnable() => _target.Reached += OnReached;
        void OnDisable() => _target.Reached -= OnReached;

        void OnReached(Scoring.LevelGoal _)
        {
            if (splash != null)
                splash.Play(splashPoint != null ? splashPoint.position : splash.transform.position);
            LastXpGiven = GiveBonus(GameSession.Instance, bonusLevel);
        }

        /// <summary>Tops the XP up to the bonus level (levels up and applies its unlocks). Returns the XP given.</summary>
        public static int GiveBonus(GameSession session, int level)
        {
            if (session == null || session.PlayerLevel >= level)
                return 0;
            var xp = session.XpForLevel(level) - session.Xp;
            session.AddXp(xp);
            return Mathf.Max(0, xp);
        }

        internal void SetForTests(BallTriggerEffect effect, int level)
        {
            splash = effect;
            bonusLevel = level;
        }
    }
}
