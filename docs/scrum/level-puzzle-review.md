# Level puzzle review · [#35](https://github.com/hwupu/115A-535652-3DGP-Final/issues/35)

The [Garden splash is optional](../architecture.md#6-decided-po-2026-10-26), the Desert key operates the arena gate, and the [Lake switches](../decisions/0021-lake-chained-switches.md) require two ordered hits.

## Playthrough

Start a fresh game from `MainMenu` in Unity 6000.3.26f1 or the matching build. Play with normal controls and no demo keys, teleports or Inspector changes. Record the revision, platform and any misses or blocked paths. Keep the same run through Ending.

### Sunny Garden

- [ ] Aim at the branch target by the pond. Try two near-full-power Standard shots, adjusting the second from the first landing. On contact, confirm the pond splashes and the Sledgehammer unlocks at level 2. A ball falling into the pond alone does not count.
- [ ] Check that the bonus leaves the exit closed. Sink the cup before the cat wakes. Watch the hamster walk through the gate into Windy Desert with the club still available.
- [ ] In a separate attempt, skip the target and confirm that the cup still wins the level.

### Windy Desert

- [ ] Try a full-power Sledgehammer shot diagonally left from the tee through the wind streaks. Check that the airborne ball drifts and can settle after landing.
- [ ] Find the glowing hot plate by the arena gate. Walk onto it and steer toward the floating key during the jump. Confirm that the key disappears and the grid sinks.
- [ ] Pass through the open gate with the hamster and ball. The banner button is a separate bonus. Sink the cup and follow the automatic walk into Frozen Lake.

### Frozen Lake

- [ ] Aim at the right bank marker with the Standard club at about three-quarters power. Watch the rebound hit the rescue lever. The lever flips and the ice golem turns away. The HUD directs you to the east lever. The cup stays locked.
- [ ] Let the eight-second distraction expire. Check that patrol resumes and the second lever stays available. Play through the [west and east gaps](../images/lake-expanded-course-plan.svg).
- [ ] Hit the lever beyond the east opening. Check that it flips, chimes and loses its green marker. Confirm the cup unlocks, then play the narrow final approach.
- [ ] On a separate Retry, check that the second lever ignores early hits and the cup is locked again.
- [ ] Sink the ball and watch the victory walk load Ending. Compare the three results and total strokes against the run. Check for Console errors.

## Sign-off

Each reviewer plays all three routes and signs only their own row after the checks pass. Link a clip or note the failing step and reproduction details on [#35](https://github.com/hwupu/115A-535652-3DGP-Final/issues/35). Keep the issue open until all three have signed.

| Reviewer | Revision and platform | Evidence or blockers | Signature and date |
| --- | --- | --- | --- |
| Henry (@hwupu) | | | Pending |
| Bahadir (@bahadir-koksal) | | | Pending |
| Pongpat (@empongpat) | | | Pending |

## Automated coverage

Run [LevelPuzzleFlowTests](../../Assets/_Project/Tests/PlayMode/LevelPuzzleFlowTests.cs) under **Window > General > Test Runner > PlayMode**. It starts Garden, controls aim and timing, and follows the actual victory walks to Ending. It checks the splash and club unlock, wind drift, hot plate launch and key collection, a shot through the open gate, bank contact, golem turn, a second lever hit through the east gap, cup triggers and ordered stroke records.

The test moves the golfer into shooting stance, places the walker at the hot plate and sets up shots near the gate, east gap and each cup. The resulting 3, 3 and 3 strokes are expected test values. Continuous navigation, difficulty, visual and audio cues, and sign-off require the playthrough above.
