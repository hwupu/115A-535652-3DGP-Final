# Sound list (event → sound)

Shared gameplay effects and most UI sounds come from **Kenney Impact Sounds** (CC0), committed in `Assets/ThirdParty/Kenney/ImpactSounds`. Each group has 5 variants (`_000`–`_004`), and one is picked at random with a small pitch change. *Magic > Game > Add Sounds* creates the sets and wires them into the open scene. To change a sound, drag other clips into the SoundSet asset or component in the Inspector; no code changes.

Use this list in the report and slides (Form B: ≥ 4 sound effects per member).

## Shared events (every level, `GameplaySounds`, Henry)
Each level has its own `Settings/Audio/Sounds_<Level>.asset`; the cells show what differs per level.

| Event | Code | L1 Garden | L2 Desert | L3 Lake |
|---|---|---|---|---|
| Shot, club | `ShotController.ShotTaken` (`ClubProfile.Swing` = Club) | impactWood_medium | same | same |
| Shot, sledgehammer | (Swing = Hammer) | impactMetal_heavy | same | same |
| Shot, mysterious tool | (Swing = Tap) | impactPlate_light | same | same |
| Ball lands on the ground | `GolfBall.Collided`, contact facing up | impactSoft_medium (grass) | impactSoft_heavy (sand) | impactGlass_light (ice) |
| Ball hits something hard | `GolfBall.Collided`, other contacts | impactWood_light | impactMining (rock) | impactGlass_medium |
| Out of bounds | `GolfBall.WentOutOfBounds` | impactGeneric_light | same | same |
| Hamster footsteps | avatar walking (every 0.7 m) | footstep_grass | footstep_carpet (soft, sand-like) | LakeIceStep1/2 or LakeSnowStep1/2 on grounded steps |
| Goal met (cup, target) | `LevelGoal.Reached` | impactTin_medium | same | same |
| Gate opens | `LevelExit.Opened` | impactWood_heavy | impactWood_heavy | impactMetal_medium |
| XP seed collected | `XpCollectible.Collected` | impactGlass_light | same | same |
| Level up | `GameSession.LeveledUp` | impactBell_heavy | same | same |
| Time up | `ILevelFlow.LevelFailed` | impactPunch_heavy | same | same |

The bounce volume follows the impact speed, so rolling onto the next ground block is silent.

## Level extras (`SoundSet.Extras`, played with `GameplaySounds.PlayExtra(name, position)`)
| Level | Name | Sound | Event | Wired by |
|---|---|---|---|---|
| L1 | `CatSuspicious` | impactPlank_medium | cat turns Suspicious (`GardenCat.StateChanged`) | `GardenSounds` (Henry) |
| L1 | `CatWake` | impactMining | cat wakes up (`GardenCat.WokeUp`) | `GardenSounds` (Henry) |
| L1 | `PondSplash` | impactSoft_heavy | ball enters the pond (`BallTriggerEffect` on the pond) | Add Sounds (Henry) |
| L3 | `LakeFracture` | Sharp ice split | First fissure by the tee begins spreading after 10 seconds of danger budget have been spent | `LakeIceDanger.Tick` (Pongpat, #73) |
| L3 | `SnowCatch` | Muffled impact and powder crunch | A solid snow surface catches a landing or roll-in, once at the contact point | `LakeBallSnow.TryCatch` (Pongpat, #73) |
| L3 | `RescueChime` | Glass bell | Each lever registers its first accepted ball hit | `BallHitTarget.Reached` in `LakeRescuePuzzle` (Pongpat, #73) |
| L3 | `PatrolResume` | Mechanical clunk | The golem leaves Distracted after eight seconds and resumes patrol | `LakeIceGolem.Update` (Pongpat, #73) |

**Frozen Lake setup.** Magic > Level > Lake: Set Up Audio runs the shared Add Sounds command for HUD, menus and eight gameplay voices. It adds missing Lake extras and the music player. Each extra uses its own mono WAV named after its key in `Assets/_Project/Audio/`, with slight pitch variation and the session SFX volume. Each lever also receives the shared goal cue. The count excludes shared events, music and both reused golem sounds.

For slide 16, record the Lake directly. Wait at the tee for the first fissure, roll onto a snow trap, then hit the rescue lever and keep the golem in frame through the end of its distraction. A shot advances the crack budget, but the reveal waits for play to resume after flight.

**Placeholder entries.** The older `ScarabHit` and `SandLanding` extras in L2 and `IceCrack`, `GuardianHit` and `SnowLanding` in L3 remain in the sound sets for compatibility with the existing showcase. They are unused in gameplay. The Desert's four effects are below.

## L2 Windy Desert sounds (Bahadir, #42; Freesound, not Kenney)
| Sound | File (`Assets/ThirdParty/Freesound/`) | Event | Wired by |
|---|---|---|---|
| Storm wind (loop) | `sfx_wind_storm_loop_136287.mp3` | always, near each wind zone (3D Audio Source on `WindZone`, `WindZone (1)`) | scene (Bahadir) |
| Gate opening | `sfx_gate_open_348961.mp3` | the key is collected and the door opens (`DesertDoor.Open`) | `DesertDoor` Open Sound |
| Golem "huh" | `sfx_golem_huh_812300.mp3` | the golem notices the resting ball (`DesertGolem` enters Chase) | `DesertGolem` Notice Sound |
| Golem kick | `sfx_golem_kick_19081.mp3` | the golem's foot hits the ball (`DesertGolem.KickBall`) | `DesertGolem` Kick Sound |
| Fanfare (reused) | `sfx_fanfare_580310.mp3` | ball sinks in the cup | `DesertHoleFinish` |

**Level 2 review for #73.** The gate and golem one-shots use `DesertAudio`, which reads SFX volume. The optional key and banner sound slots are empty. The four dedicated effects are wired.

**Wind volume gap for Bahadir.** In L2, open Settings, leave Master at 100%, and set SFX to zero. In Play Mode both wind sources kept playing at volume 1 with no mute or mixer assignment. The wind should follow the SFX slider. Music muted and returned to 0.22 when its slider went from zero to 100% in both L2 and L3.

Credits: `CREDITS.md` (juskiddink CC BY 4.0, scriotxstudios CC BY 4.0, Sadiquecat CC0, jesges Sampling+ 1.0).


## L3 walking and finish (#46)

**Magic > Level > Lake: Apply Balance and Finish** adds `LakeFootsteps` to the avatar. The ice and snow cues have two variants each at volumes 0.22 and 0.14. The existing showcase keeps its original `footstep_snow` sample. On completion, the cup plays `LakeVictory.wav` once in 2D at 0.65 times the SFX setting.

## L3 Frozen Lake ice golem (Pongpat, #26)

The ice golem reuses both Freesound clips credited for the Desert golem. Magic > Level > Lake: Set Up Ice Golem adds two 3D Audio Sources under GuardianPlaceholder. They use the current SFX setting, with full volume through 15 m and linear falloff to silence at 60 m.

| Event | Clip | Source |
|---|---|---|
| A path to the resting ball succeeds and Chase begins | `sfx_golem_huh_812300.mp3` | Notice |
| The foot launches the ball, after the wind-up | `sfx_golem_kick_19081.mp3` | Kick |

## GUI (`UiSounds` on every canvas, Henry)
| Event | Sound |
|---|---|
| Button click | impactWood_light |
| Back / Cancel / Close / Skip / Resume | impactSoft_medium |
| Volume slider drag | impactPlate_light (quiet, at most every 0.08 s) |
| Club card select | `ClubPanelView` keeps its own sound (Freesound "invalid1") |

Sounds play at the **SFX volume** from Settings; GUI sounds also play while the game is paused.

## Music (BGM)
Picked by Henry (PO) on 2026-11-04. Files are mp3 128 kbps, loudness-matched to about -18 LUFS, so one music volume fits all (except PulseBox, see below).

**Playback:** `Effects/MusicPlayer` (one per scene): plays its track from the start with a 1 s fade-in, loops, plays an optional jingle once at the same moment, keeps playing while paused, and follows the **Music** volume setting live. `Play(clip, …)` switches tracks and `Stop(fade)` fades out, for later use (e.g. the shared audio manager, #42). *Magic > Game > Add Music* adds it to **MainMenu, L1_Garden and Ending** (Henry); L2 has its own player. *Magic > Level > Lake: Set Up Audio* assigns the L3 loop at the same 0.22 volume as L2.

| Scene | Track | File | Loop |
|---|---|---|---|
| MainMenu | Kevin MacLeod – Carefree | `ThirdParty/FreeMusicArchive/bgm_menu_carefree_kevin-macleod.mp3` | yes |
| L1 Garden | PulseBox – Comedy Background | `ThirdParty/FreeMusicArchive/bgm_l1_comedy-background_pulsebox.mp3` | yes |
| L2 Desert | ZHRØ – Desert ambient music | `ThirdParty/Freesound/bgm_l2_desert_ambient_686838.mp3` | yes |
| L3 Lake | Sirkoto51 – Ice Cavern Loop | `ThirdParty/Freesound/bgm_l3_ice_cavern_loop_368574.mp3` | yes (made as a seamless loop) |
| Ending (happy) | Alena Smirnova – Moderate Passion Tango, **plus** colorsCrimsonTears – Fanfare 2 played **once** at the start, at the same time | `ThirdParty/FreeMusicArchive/bgm_ending_happy_tango_alena-smirnova.mp3` + `ThirdParty/Freesound/sfx_fanfare_580310.mp3` | tango yes, fanfare no |
| (not used yet) | HoliznaCC0 – Game Over 4, kept for a bad ending | `ThirdParty/FreeMusicArchive/bgm_ending_bad_game-over-4_holiznacc0.mp3` | yes |

- **PulseBox is CC BY-ND (no derivatives):** the file is only re-encoded, never edited or normalized. It's about 7 dB louder than the others, so play it at an AudioSource volume of about **0.45**.
- **Tango is CC BY-NC:** fine for this non-commercial class project; it must not be used commercially.
- **Game Over 4 is kept for later** (PO 2026-11-04): the game has no bad-ending scene yet (time up shows the level's fail scene and the time-up dialog). The team decides where it plays.
- **Gapless loop:** mp3 can add a few milliseconds of silence at the start. If the L3 loop clicks, ask for a `.wav` copy.
- *Add Music* sets every `bgm_*` file to Streaming + Vorbis, so long tracks don't sit decompressed in memory.
- Originals stay outside the repo (Henry: `~/Downloads/3DGP-music-originals`).
