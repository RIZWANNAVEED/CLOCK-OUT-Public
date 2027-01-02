# CLOCK OUT — project status

## Android v33 · 1.0.33 (33)

[Get the Android APK](https://github.com/RIZWANNAVEED/CLOCK-OUT-Public/releases/download/v33/CLOCK-OUT-Overtime-v33.apk) · [Release notes](https://github.com/RIZWANNAVEED/CLOCK-OUT-Public/releases/tag/v33)

The campaign has eleven chapters and 28 playable checkpoints. [No Way Down](NO_WAY_DOWN.md) adds the security desk, speaker routes and skybridge before The Rescue. [Security doors](SECURITY_DOORS.md) explains the two timed boards on Hard and the locked box in Power Failure. Existing saves keep their checkpoint numbers. The following v29 and earlier entries are historical.

## Android v29 · 1.0.29 (29)

Android ARM64 · com.deadbolt.clockout · 344788232 bytes · SHA-256 86d2ccbd7508255fbb9ab9ef2bb0bea9c00b9794bbbff7734c21f41069672690. Verified APK signature and certificate match against v28. [Download v29](https://github.com/RIZWANNAVEED/CLOCK-OUT-Public/releases/download/v29/CLOCK-OUT-Overtime-v29.apk).

The v29 build includes the post-v28 work below. The exit approach now scales Ayaan and nearby infected together from their feet to match the security door and ID reader. The title fades in through rain. Office lightning, thunder, the associated flinch, both opening phone buzzes and the lift door buzzer are retired. The service reset clicks. Distraction audio and ending music remain.

See [test report](TEST_REPORT.md) for validation and phone checks. Earlier build numbers and local-only notes are milestone history.

## Chapter 07 access changes after v28

The car and booth now have separate access requirements. After discovering the missing key, Ayaan looks for something useful without naming a bag or bay. INSPECT opens the B-10 bag photograph. Select the wire for the B-12 lock. Checking the locked booth starts a second search. Inspect the scattered belongings near B-14 and select the guard's ID. Each photograph has six selectable items. The ID opens the booth only. The gate still needs its mechanical release. See [The Last Exit](LAST_EXIT.md) for controls and retry behaviour. Included in v29.

## Infected pursuit and bedroom entry follow-up

The two rear pursuers use the Service and Executive infected plates with separate head shapes, worn uniforms, grasping hands and no watches. The final bedroom doorway stays fixed and cuts on the step through the opening. Ayaan keeps his floor height and carries the shoulder movement forward. Music cues, interaction rules and checkpoints are unchanged. The previous reset guard direction fix was checked before and after lift activation. Included in v29.

## Screenshot fixes in v29

The workday uses stationary meeting faces and board, static screen artwork and a furnished view through the manager's door. The Detour guard faces the actual movement step. Run Home tracks distinct solid impacts until retry, displays strikes and triggers capture on the third. Infected grabs and loss of the chase lead remain separate risks. Two staggered rear runners use the sprint rig or its sprite fallback. The folded letter stays outside searchable rooms and the extra chest is gone from the bedroom reveal. The existing v28 APK predates these changes.

## Opening posture in v29

Chair, seated torso and framing use the keyboard centre through the workday. The forearms settle before Ayaan lowers his head behind the shoulders. Included in v29.

## Android v28 · Batches 01–15

Android v28 · `Builds/CLOCK-OUT-Overtime-v28.apk` · 1.0.28 (28) · 343,502,260 bytes. Includes pause difficulty changes, infected and patrol variety, the optional third-desk crossing and the phone cooldown optimization. Package and signing certificate match v27. Physical installation, save retention and performance still need device testing. Earlier packaging notes below are historical.

## Batch 15 · Editor checks and Android readiness

Campaign, frame, house coverage, sound and profiling checks passed in Unity. See [results and limits](TEST_REPORT.md#batch-15--campaign-and-android-readiness). Local gallery at `Builds/Batch15/Review.html`. The audit now uses the live station coordinates. Reusing phone countdown text removed 378 gameplay allocation events across the seven measured workloads.

**Hardware sign-off pending.** No phone was listed by ADB. The latest APK remains v27 (Batches 01–12), debug-signed. Batches 13–15 are local source only. Use the configured external Android toolchain and preserve the signing identity for test upgrades. Check the version before producing a new build.

## Batch 14 · Local infected and pacing pass

Four recurring Walker roles now share the office and street rigs. Two new three-view head and torso sets distinguish the executive and service worker from the original pair. Patrols vary their pace during ordinary rounds. Engineering desk three offers a timed crossing as an alternative to calling. See [design](GAME_DESIGN.md), [art](VISUAL_DESIGN.md) and [checks](TEST_REPORT.md).

Batches 13 and 14 are local source changes. The existing v27 APK ends at Batch 12. Keep the next device and release checks separate.

## Batch 13 · Local source after v27

Pause → Difficulty now supports changes during a playthrough. Active challenges can defer the change. See [switching rules](DIFFICULTY_SYSTEM.md). The v27 APK and source at 6070f4a cover Batches 01–12. Batch 13 requires a later build.

## Android v27 · Batches 01–12

`Builds/CLOCK-OUT-Overtime-v27.apk` · 1.0.27 (27) · 342,256,036 bytes · ARM64. Includes the Chapter 10 entrance revision at 2b9ae3b. Signature matches v26. Device testing pending.

## v27 polish · Batch 12 · Chapter 10 arrival

Number 27 now stays fixed as Ayaan climbs the porch steps and pushes the door. The cut follows him into the TV lounge mid-stride. The player still chooses ENTER. The rest of the house, song and slots 23–25 are unchanged. See [entrance notes](THE_BROKEN_PROMISE.md) and [checks](TEST_REPORT.md). Local evidence lives in `Builds/v27-Arrival-12/`.

## v27 polish · Batch 11 · Chapter 09 The Run Home

Four infected surround the wreck. The last alarm still draws them away. During the 620 m sprint, two separate arrow taps within 0.72 seconds or one horizontal swipe now move Ayaan by **one lane**. The pace increases with distance. After the last hazard, Ayaan turns off Canal Road, reaches the locked society gate and climbs the adjacent brick wall. The player holds Right to run home. He slows near number 27. Saves 16, 17, 18 and 23 retain their meanings.

[Route and controls](RUN_HOME.md) · [Checks](TEST_REPORT.md) · Local gallery at `Builds/v27-Run-11/Review.html` and silent excerpts at `Builds/RunHome-20261230-144811.mp4`. These are Editor changes. v26 remains the last packaged build.

## v27 polish · Batch 10 · Chapter 08 The Road Home

The four districts now use rain on the windscreen, broken reflections under vehicles and shopfronts, wet lane markings, service wires and side streets. The steering hub is aligned to the right-hand instrument cluster. A crossing infected keeps its appearance on contact. Cracks spread from the point of impact and remain after the attacker falls. A late runner emerges from behind a parked truck. Braking and a left correction begin before the glancing impact, followed by the existing green belt, tree and wreck.

[Route and shot timings](ROAD_HOME.md) · [Verification](TEST_REPORT.md) · Local gallery at `Builds/v27-Road-10/Review.html`. The 60-second drive, difficulty settings, 40 km/h escape rule and slots 14–16 are unchanged. v26 remains the last packaged build. The wreck and playable sprint belong to Chapter 09.

## v27 polish · Batch 09 · Chapter 07 The Last Exit

Seven infected patrol the basement. Optional loose wheel trims let Ayaan throw a distraction left or right from cover. Check the driver's door at B-12, select wire in the B-10 bag inspection and return to B-12. Solve the car lock and battery puzzles, route the ignition signals and start the engine. Find the security ID after checking the booth. The booth bolt still releases the gate. On the return, the driver's door locks after seating and START ENGINE + LIGHTS begins the getaway.

[Controls and checkpoint behaviour](LAST_EXIT.md) · [Tuning](DIFFICULTY_SYSTEM.md) · [Test report](TEST_REPORT.md). The local comparison gallery is `Builds/v27-Garage-09/Review.html`. Slots 11–13 and the transition to 14 are unchanged. v26 remains the last packaged build. The playable driving section is a separate batch.

## v27 polish · Batch 08 · Chapter 06 The Detour

Start at slot 8 for the faulty lift, 9 for the sealed storage route or 10 for the service panel. The CCTV desk now sits at waist height. Trapped infected strike the steel grille in response to footsteps. Beyond shutter B, a workshop replaces the repeated reception. Walk quietly over the stationary glass fragments. Level both landing sensors with DRIVE and TRIM before restarting. Sprint back, enter the lift and choose B to return to the basement. The doors now close after Ayaan moves inside.

[Route and controls](ELEVATOR_ESCAPE.md#chapter-06--the-detour) · [Tuning](DIFFICULTY_SYSTEM.md) · [Checks](TEST_REPORT.md). The local comparison gallery is `Builds/v27-Detour-08/Review.html`. Save IDs and checkpoint order are unchanged. v26 remains the latest packaged build.

## v27 polish · Batch 07 · Chapter 05 The Lobby

The drawer reveals the override tray. Place it on the counter beside the brass bell, then use TAKE KEY. The spill now suggests the red wall alarm before winding it. Sofa sight and reach use the same wider openings. The trolley rolls in front of the seating with Ayaan's hands on the handle. Relay hints reflect the current board. In the lift, tap the physical B control on the left or use the HUD or keyboard. The nearest infected takes the push first. A delayed reaction can pass to a crowded neighbour.

[Route and controls](ELEVATOR_ESCAPE.md) · [Mode tuning](DIFFICULTY_SYSTEM.md) · [Results](TEST_REPORT.md). Local comparison gallery at `Builds/v27-Lobby-07/Review.html`. Slots 5–7 and all progress IDs remain unchanged. The latest packaged build is v26. Batch 08 covers The Detour.

## v27 polish · Batch 06 Rescue escort and escape

Sana backsteps without flipping and pauses under cover when a patrol blocks her crossing. Two wired shutter releases share their coordinates with the characters' hands. During scripted beats the patrols continue moving without starting a capture. The chair incident returns control earlier. The rescue shows the grab, individual pushes and required final count. A hinged fire door secures the stairs and Chapter 04 now previews Chapter 05's darker lobby. See [controls and progression](THE_RESCUE.md) and [test evidence](TEST_REPORT.md). No checkpoint or save migration. The last packaged APK remains v26.

## v27 polish · Batch 05 Rescue opening and traversal

Chapter 04 now uses a silent hand signal, separated opening patrols, cabinet footholds, a tracked climb and a distance-driven vent crawl. A broken grille triggers a pull-down and local duct retry. Reunion poses and cover props have updated grounding. See [The Rescue](THE_RESCUE.md) and [verification](TEST_REPORT.md). Slots 19–22 are unchanged.

## v27 polish · Batch 04 shared stealth

Office, Rescue and garage investigations now track sound and last sightings separately from confirmed vision. Lobby sofa art and gameplay share a measured backrest span. Storage occupants respond to nearby footsteps with staggered impacts behind the closed shutter. See [stealth rules](DIFFICULTY_SYSTEM.md) and [verification](TEST_REPORT.md). Checkpoint IDs, puzzles and scripted chase outcomes are unchanged.

## v27 polish · Batch 03 office levels

See the [office route](SECURITY_DOORS.md) and [test report](TEST_REPORT.md). Levels 01–03 now have distinct exit views, an optional timed patrol crossing in Hardware, named Records desk prompts, recessed Power Failure cover and a key attached to the animated lock. Save IDs, story, existing puzzle solutions and difficulty selection are unchanged.

## v27 polish · Batch 02 opening

The local Unity project now includes the [opening changes](OPENING_SEQUENCE.md). The latest Android package is still v26. See [reference shots and approved batch order](V27_BASELINE.md) and the [test report](TEST_REPORT.md). The seated rig faces the monitor through work and sleep, the meeting group moves subtly and the night phone shows 10% and Wife. The desk photograph stays visible through the transition to hiding. The opening wife message, dark manager doorway, checkpoint IDs and ending are preserved.

Use **Check workday frames** for the complete simulated touch route through the first lure and exit from cover. Avoid the long native Workday video encode pending investigation of the Batch 01 crash.

## v26 handoff

Open the Unity project in the checkout. See the README for setup.

Historical v26 baseline.

**Phone package** — `Builds/CLOCK-OUT-Overtime-v26.apk` · 1.0.26 (26) · ARM64 · minimum API 25 · 342,170,164 bytes. Zero build errors or warnings. Signature verified and package ID and certificate match v25. See [build hash and tests](TEST_REPORT.md). Physical installation and save retention are pending.

### What changed

- Opening and 01–03. Chair armrest, typing, nighttime monitor, 9:40 return clock, cautious walk, hiding depth, capture timing, register guidance, desk labels and service gate lock.
- 04. Sana's reactions, lever contact, cover depth, shorter chair exchange and checkpoint 19 retry without the initial conversation.
- 08–09. Roadside approach toward the car, windshield variety, sprint posture, tap wording, junctions, paired cars and staggered gate reaches.
- 10. Arrival and denial lines, one-time upstairs hint, master bedroom direction, OPEN feedback, reveal pacing and the letter callback. Preserve the [song cues](THE_BROKEN_PROMISE.md#sang-banay-jahan--music-and-picture-cues), all 24 playable checkpoints and completion slot 25.

### What passed during development

| Unity check | Recorded result |
| --- | --- |
| Check office rules | Passed at 24, 30, 60 and 120 Hz |
| Check security doors | Passed wiring, desk search, keypad, retry and gate |
| Check Walker attacks | Initially missed a witnessed bite. Fixed and passed 20 attacks and 619 jaw checks |
| Check The Rescue | Passed cover, companion commands, switch retry, pursuit and lobby handoff |
| Check The Road Home | Passed approach, speed threshold, riders, release, impacts, retries and tree crash |
| Check The Run Home | Passed five simulation rates, touch, keys, pause and retries |
| Check The Broken Promise | Passed search, stairs, letter, song cues, credits and replay |
| Check and record opening | Passed 73 simulated touch checks and automated ten-chapter progression |

These are Editor results from the v26 work, not a physical phone playthrough. One MCP reconnect warning occurred during reload. The final Console check was clear. No dedicated new lobby, garage or all-difficulties run is claimed. Local evidence includes `Builds/Opening-20261226-201947.mp4` (opening only) and `Library/ArtReview/` (regenerable captures).

### Remaining verification and work

1. **Phone first.** With permission to use the test phone, install v26 over v25, keep app data, then verify Continue, saved difficulty and unlocks, touch comfort, performance, audio, pause and suspension. Avoid starting a new story over an existing save.
2. **Complete manual coverage.** The earlier streamed review covered the opening and 01 office sections, completed 02, 09 and 10 including credits, and sampled 03, 04 and 08. Finish those three and review 05, 06 and 07 from scratch. Recheck the fixes on v26.
3. **Open observations.** Use the [full findings and qualifications](PLAYTEST_FOLLOWUP.md) for the next pass. Prioritize hidden-character overlap, contact during doors, climbs and crawling, family step cycles and floor alignment, then encounter and infected variety. Audio, flicker and motion smoothness need local review. Preserve intended stealth, timing and positive story beats.

## Earlier milestones

The sections below describe their named versions. Current v26 details above supersede old build, reading-time and onboarding instructions.

### v25 · Letter controls

The Chapter 10 letter now has no time limit. Skip (S) dismisses it from any earlier page and Continue is immediately available on page five. Either choice starts the unchanged ending score. This supersedes the v24 reading minimum.

### v25 · Separate downstairs halls

The TV lounge is the only connection between the two downstairs halls. Its left exit serves the drawing room and kitchen. Its right exit serves the bathroom, guest bedroom and stairs. Inspect the broken cup in the kitchen. The dining table and decorative wall separators have been removed from play. [Route and controls](THE_BROKEN_PROMISE.md) · [Play Mode checks](TEST_REPORT.md).

### v25 · Chapter 10 door navigation

Enter the TV lounge from outside and use **Exit Room** on either side. Each lounge door leads to its own ground-floor hall. The photo and key drawer remain in the lounge. All six other searchable rooms now have a physical return door on the left. [Comparison and control captures](References/HouseDoors/README.md) · [route](THE_BROKEN_PROMISE.md) · [test results](TEST_REPORT.md).

### v25 · Chapter 10 camera

The house camera now follows the active room bounds. Hall props and the stairs leave the render path inside enclosed rooms. The living room has finished runner ends and thresholds, and the stair camera uses the original two-storey plate. See the [comparison gallery](References/HouseCoverage/README.md) and [test report](TEST_REPORT.md).

### Changes in v24

The Chapter 09 vault puts Ayaan behind the gate bars and leaves the infected on the street. The neighbourhood now joins at the gateposts beyond the partial car. Chapter 10 uses separate floor, wall, trim and doorway sections. The v24 APK includes these fixes. See the [review captures](References/HomeContinuity).

### Changes in v23

- In slot 23, enter manually and search all five ground-floor areas. The stairs lead to 24. Search both upstairs rooms, read the note outside the master bedroom and choose Continue. The v23 and v24 packages used a 20-second reading minimum, since removed in local source. Continue starts the 157.701-second song. Six optional Open accents follow its timing on all modes. Slot 25 follows the credits.
- **CLOCK OUT → Record The Broken Promise** records the house run. The local review movie is `Builds/Chapter10-c20baed-Review.mp4`. The clip and APKs stay out of Git. Use **Record Sang Banay Jahan** for the new song-driven ending. Real-device performance remains open. There are no dedicated sob, paper or door-creak recordings.

- Start at slot 19 to review the continuous conference room exit. Slot 20 is outside. Slot 21 starts with both survivors crouched. Wait for the walker to pass before crossing to the first lever. Slot 22 includes the rescue and a manual sprint to the stairwell. The pack can catch a stationary survivor before the fire shutter closes.

- Runtime `aee76d6` adds a locked playthrough mode to ShiftProfile. Legacy saves use Medium. New Game and Restart Story use the picker. Continue and Load Game restore the saved mode.
- Editor review `6d30827` adds **CLOCK OUT → Check difficulty**. Start it in a fresh OvertimePrototype Play session and wait for `ClockOut.Editor.DifficultyReview.Status`. It runs all three campaigns with simulated controls and a separate test preference.
- The next device pass should check timing on slower phones, safe areas, simultaneous input and cold-start saves. No APK or release change accompanies this work.

| Item | Handoff baseline |
| --- | --- |
| Team | DEADBOLT · Rizwan Naveed |
| Project | Offline single-player survival horror, cinematic 2D side-scroller and first-person driving, Android landscape, ARM64 |
| Source | [RIZWANNAVEED/CLOCK-OUT-Public](https://github.com/RIZWANNAVEED/CLOCK-OUT-Public) · branch `main` · v26 gameplay `8a739f8` · local build `823b76e` |
| Last APK | `Builds/CLOCK-OUT-Overtime-v26.apk` · 1.0.26 (26) · `com.deadbolt.clockout` · local only |
| Editor | Unity `6000.3.29f1` · Universal 2D URP 17.3.0 · Input System 1.20.1 |
| Open this scene | `Assets/Scenes/OvertimePrototype.unity` · the enabled Android scene. GraphicsPrototype is a static comparison scene. |

## Android v24 phone test

Unity job `build-9cd4525e60` succeeded with zero errors and warnings. The ARM64 APK is 342,150,284 bytes. SHA-256 is `C97CDBEF81E5D8B244BAD73F5E2247633744977112CEBB66D4124A8840BAC452`. The signature verified with the v23 signer and both packaged ending song files matched staging. Physical phone test pending.

## Android v23 phone test

Unity job `build-deb5ca2307` completed with zero errors and warnings. The local ARM64 APK is 342,149,764 bytes. SHA-256 is `797286782246CD88ED6203D46D60FE569206E560AB92E71012BDEFE463FB89C8`. APK signature verification passed with the same signer as v22. The packed Sang Banay Jahan asset and audio resource matched Unity's staging files. Phone testing is pending.

## Android build and source handoff for v22 (historical)

- **04 The Rescue** — Test by crossing the gate from Power Failure. The outgoing fade must stay hidden. Hold Right during the pursuit to reach Sana’s grab, move back to help her and press PUSH five times.
- **09 The Run Home** — A 15-bone 3D Ayaan uses the existing character artwork during the street run and grab. The gate and walk home use the 2D rig. Keep the sprite fallback for unsupported shaders. Sprint samples from the [CC0 Quaternius motion via KinemIQ](https://github.com/Kinemiq/free-game-animations) are embedded in RearStride.cs. No external download is needed to play.
- **Sound** — OfficeSound.cs filters the rain and sets its gain to 0.075. Other cues retain their previous levels.

Keep Builds local. See the [test report](TEST_REPORT.md). Verify HEAD and Git LFS before switching checkouts.

### Fresh checkout of the published baseline

For a fresh checkout with repository access and Git LFS installed, run

```sh
git lfs install
git clone https://github.com/RIZWANNAVEED/CLOCK-OUT-Public.git
cd CLOCK-OUT-Public
git lfs pull
git lfs fsck
git merge-base --is-ancestor 7808d2a HEAD
```

Rizwan confirmed testing v15 on mobile. Device details, coverage and outcomes were not reported.

**Next priority** is a physical v21-to-v22 upgrade test on ARM64. Check Continue, the Chapter 3 handoff, Sana’s grab, swipe response, 3D runner performance, the gate transition and the quieter rain.

## Historical lobby verification

### Earlier lobby work

In `a47739e` the [left lobby door](References/V14_Stairs.png) leads to a central lift. Walkers approach from the right after the chime. [HINT](References/V14_Hint.png) is optional and resets on panel reopen. Run LobbyReview for the full route.

Commit `8678921` supersedes the earlier sofa ordering. Ayaan stays visible on the camera side of the backrest. Walkers patrol beyond the seats even after the crash. DOWN blocks sight within the sofa span. Standing restores visibility, but a Walker needs a clear gap to grab him. Keep the original sofa artwork.

- Start Play Mode in OvertimePrototype. Run **CLOCK OUT → Check lobby escape** once and wait for completion. Monitor `ClockOut.Editor.LobbyReview.Status`. The expected result starts with `PASS` and covers the lobby, lift, struggle, basement and checkpoint recovery. Stop Play Mode and check the Console again.
- Inspect the local captures under `Library/ArtReview/Lobby*.png`. Compare [crouch walking](References/Front_Crouch.png), [standing at overlap](References/Front_SofaOverlap.png) and [lowering again](References/Front_SofaShelter.png). Check movement in both directions, toggling STAND mid-stride, crossing a gap and grabbing the trolley.
- The [v13 route and 22 screenshots](ELEVATOR_ESCAPE.md) predate the sofa correction. The saved v13 APK cannot verify that fix. The original machine passed the updated lobby check with no final Console warnings or errors. A teammate's checkout still needs its own run.

## Playable route and saves

All sections run inside the same scene. Runtime code builds the sets and changes objectives. 24 playable checkpoints span the campaign. The house entrance uses 23, upstairs uses 24 and slot 25 records completion.

| Slots | Section | Current behavior |
| --- | --- | --- |
| 1–2 | Overtime · Software and Networks | Morning story, boss office to the left, outbreak, hide under desk, delayed CALL, four Engineering crossings, timed three-wire door |
| 3 | Blind Spot | Neutral INSPECT, four records desks, randomized access slip and four-digit keypad |
| 4 | Power Failure | Discover the physical lock first, backtrack for the randomized key, manually collect it, cancel or finish the three-second unlock and walk through |
| 19 | The Rescue | Approach the movable cabinet, push in bursts, climb and cross the weak grille carefully. |
| 20 | Conference | Escort Sana beside the furniture. |
| 21 | Dual switch | Wait at the first lever, signal at the second and operate both controls. |
| 22 | Pursuit | Rescue Sana, reach the stairs and walk right into reception. |
| 5 | Lobby Escape | Powered lobby, damaged fingerprint reader, five Walkers, sofas, trolley, fixed reception key, falling keys, mechanical alarm and manual override |
| 6 | Lift Landing | Blocked stairs, powered lift, external call fault. Solve the 3×3 relay grid. Closing preserves partial progress in the attempt. Reloading the landing resets the board. |
| 7 | Lift Ready | Manually call the repaired lift, enter, tap B four times, defend with ten spaced presses. Failure resumes here. Success stops on Floor 02. |
| 8 | The Detour | Reach security, select storage, open A, activate PA, wait for four infected, close A, open B. |
| 9 | Shutters | Storage sealed. Follow the corridor right, crouch across glass and use the terminal. |
| 10 | Terminal | Restart, run left, enter the car and select B. No second defense encounter. |
| 11 | Parking | Exit the lift, use vehicles and pillars as cover and find B-12. Reduce accessory load and start the car. |
| 12 | Ignition | Ayaan is back on foot. Go right to security. Slide the release bolt to the stop. |
| 13 | Exit gate | Barrier open. Return left, enter B-12 and start the car for the ramp escape. |
| 14 | Road Home | Drive out of Gulberg at 45 km/h. Steer with left/right, accelerate with up and brake with down. |
| 15 | Midtown | Restore the captured road near 30 seconds. Survive to the final front strike, green belt and tree crash. |
| 16 | Wreck | Wake from the dream, use the 1% phone alarm, then force the jammed door with four presses. |
| 17 | Run Home | Swipe horizontally, tap a side button or use Left and Right to dodge. Tap Space or BREAK FREE five times to escape a grip. |
| 18 | Society gate | Tap Up ten times, then hold Right to walk to the doorstep. |

Keyboard controls on CCTV use 1–4 for cameras, A and B for shutters, P for the speaker and Q to close. Enter restarts the terminal. Touch controls use the onscreen labels. Implementation lives in Detour.cs and DetourStage.cs.

**Controls** — A/D or left/right to move, Shift to run, E or Space to interact, C to call, I to inspect, Escape to pause, R or Enter to retry. In the lobby tap DOWN to crouch, tap STAND or the down arrow again to rise and tap UP once to grab, then 15 times to push. In the lift tap B, then Space or mobile PUSH. Hold inputs must not generate repeated pushes.

## Where to edit

All gameplay files below are in `Assets/Scripts/`. Review code is in `Assets/Editor/`.

| Concern | Entry points |
| --- | --- |
| Section transitions, saves and controls | Overtime.cs, ShiftMenu.cs, ShiftProfile.cs, OfficeHud.cs |
| Encounter, sight, noise and cover | OfficeEncounter.cs, LobbyStealth.cs, LobbyEncounter.cs |
| Sofa ordering, trolley and alarm presentation | LobbyStage.cs → DepthSort, LobbyPanel.cs, CharacterMotion.cs |
| First three puzzles and gates | AccessCircuit.cs, AccessDisplay.cs, PowerGate.cs, GateDisplay.cs |
| Garage and vehicle presentation | Garage.cs, GarageStage.cs, GaragePanel.cs, ParkingLock.cs, GarageLight.shader |
| Perspective driving and controls | RoadRun.cs, RoadSequence.cs, RoadCity.cs, RoadCockpit.cs, RoadLight.shader |
| The Rescue | RescueRun.cs, RescueDialogue.cs, RescueStage.cs, RescueSana.cs, RescueCompanion.cs, RescuePanel.cs, RescueSequence.cs and RescueReview.cs |
| The Run Home | RunningMan.cs, RunnerClothes.cs, Runner.shader, RearStride.cs, ChaseRoad.cs, HomeRun.cs, HomeSequence.cs, CharacterStreet.cs, HomePanel.cs, HomeStage.cs, Street.shader and HomeReview.cs |
| Driving checks | RoadReview.cs, LobbyReview.cs, ShiftReview.cs |
| Garage verification | GarageReview.cs, LobbyReview.cs, ShiftReview.cs |
| Elevator and defense | LiftEncounter.cs, LiftStage.cs, CharacterMotion.cs |
| Opening, office lighting and audio | Workday.cs, DayMotion.cs, Outbreak.cs, OfficeAtmosphere.cs, OfficeSound.cs |

The historical enum names `PrintRoom` and `MeetingSuite` map to Blind Spot and Power Failure. Preserve section ordering and save compatibility. ShiftProfile uses local PlayerPrefs. Review code has separate test storage. Keep solver logic in Editor tests only.

## Validation and next work

- **Regression suite.** Run CLOCK OUT → Check office rules. In separate fresh Play sessions use Check security doors, Check Walker attacks, Check lobby escape and Check and record opening. Wait for each to finish. Record Scene 02 touch review covers the morning and outbreak. The [test report](TEST_REPORT.md) identifies which checks ran on each revision.
- **Recommended next review.** Check the drive at different phone aspect ratios, then review patrol fairness, subtitle timing, trolley hand placement and elevator defense contact. Physical Android FPS, heat, audio balance and touch comfort remain unverified. The bell and lift arrival still use substitute sounds. See [known issues](KNOWN_ISSUES.md).
- **Scope.** Preserve the ten chapters and the completed tragic ending. Sana’s fate remains open.

- **Keep this file current.** After each completed change, update the source baseline, last packaged version, verification evidence, outstanding issues and next task. Record the gameplay commit even if a later documentation commit becomes HEAD.

## Further reading

[Game design](GAME_DESIGN.md) · [Visual direction](VISUAL_DESIGN.md) · [Opening](OPENING_SEQUENCE.md) · [Door puzzles](SECURITY_DOORS.md) · [Roadmap](DEVELOPMENT_ROADMAP.md) · [Archived development history](PROJECT_HISTORY.md)

Older entries describe earlier builds. Resolve conflicts against the latest approved request, current source and verified test results.
