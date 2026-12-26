# CLOCK OUT — v25 project status

This public snapshot starts at v24. Commit IDs in historical notes refer to earlier development revisions.

**Resume from v25 on `main`.** See the [cue sheet](THE_BROKEN_PROMISE.md#sang-banay-jahan--music-and-picture-cues). The latest local phone test build is v25 (`Builds/CLOCK-OUT-Overtime-v25-final.apk`, ARM64, 1.0.25, code 25). Unity reported zero errors and zero warnings after refresh. The signature matches v24. Physical phone testing is pending. Run `git lfs pull` after checkout to retrieve the ending song, artwork and review images before opening Unity. The ten chapters and all save slots are unchanged. See [The Broken Promise](THE_BROKEN_PROMISE.md), [comparison gallery](References/HouseContinuity/README.md), [The Rescue](THE_RESCUE.md), [difficulty tuning](DIFFICULTY_SYSTEM.md) and [test evidence](TEST_REPORT.md).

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

- In slot 23, enter manually and search all five ground-floor areas. The stairs lead to 24. Search both upstairs rooms, read the note outside the master bedroom and choose Continue. The five-page letter requires at least 20 seconds of unpaused reading. Continue starts the 157.701-second song. Six optional Open accents follow its timing on all modes. Slot 25 follows the credits.
- **CLOCK OUT → Record The Broken Promise** records the house run. The local review movie is `Builds/Chapter10-c20baed-Review.mp4`. The clip and APKs stay out of Git. Use **Record Sang Banay Jahan** for the new song-driven ending. Real-device performance remains open. There are no dedicated sob, paper or door-creak recordings.

- Start at slot 19 to review the continuous conference room exit. Slot 20 is outside. Slot 21 starts with both survivors crouched. Wait for the walker to pass before crossing to the first lever. Slot 22 includes the rescue and a manual sprint to the stairwell. The pack can catch a stationary survivor before the fire shutter closes.

- Runtime `aee76d6` adds a locked playthrough mode to ShiftProfile. Legacy saves use Medium. New Game and Restart Story use the picker. Continue and Load Game restore the saved mode.
- Editor review `6d30827` adds **CLOCK OUT → Check difficulty**. Start it in a fresh OvertimePrototype Play session and wait for `ClockOut.Editor.DifficultyReview.Status`. It runs all three campaigns with simulated controls and a separate test preference.
- The next device pass should check timing on slower phones, safe areas, simultaneous input and cold-start saves. No APK or release change accompanies this work.

| Item | Handoff baseline |
| --- | --- |
| Team | DEADBOLT · Rizwan Naveed |
| Project | Offline single-player survival horror, cinematic 2D side-scroller and first-person driving, Android landscape, ARM64 |
| Source | [RIZWANNAVEED/CLOCK-OUT-Public](https://github.com/RIZWANNAVEED/CLOCK-OUT-Public) · v25 · branch `main` |
| Last APK | `Builds/CLOCK-OUT-Overtime-v25-final.apk` · 1.0.25 (25) · `com.deadbolt.clockout` · local only |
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
```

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

## Further reading

[Game design](GAME_DESIGN.md) · [Visual direction](VISUAL_DESIGN.md) · [Opening](OPENING_SEQUENCE.md) · [Door puzzles](SECURITY_DOORS.md) · [Roadmap](DEVELOPMENT_ROADMAP.md) · [Archived development history](PROJECT_HISTORY.md)

Older entries describe earlier builds. Resolve conflicts against the latest approved request, current source and verified test results.
