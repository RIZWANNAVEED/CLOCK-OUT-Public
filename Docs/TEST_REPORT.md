# CLOCK OUT • Phase 0F test report

## Post-v24 · Untimed letter

Check The Broken Promise passed in Unity Play Mode. Tested the first-page Skip input mapping with virtual touch, immediate skip in the simulated route, immediate final-page Continue, pause, 32 seconds of idle reading without automatic dismissal, score cues and credits. Visually checked first and last pages. No physical Android test.

## Post-v24 · Independent downstairs wings

Unity 6000.3.29f1, OvertimePrototype. **Check house coverage** passed 52,724 simulated steps at 1280×720, 1920×1080, 2160×1080, 2340×1080, 2400×1080, 2520×1080 and 2048×1536. The test drives toward the other wing for 6.88 seconds in each hall, verifies a stationary stop at the original lounge entrance and checks that the camera stays on that side. The route searches the kitchen at the broken cup, visits the drawing room and crosses the lounge before proceeding to the bathroom, guest room and stairs.

**Check The Broken Promise** passed in a fresh Play session with simulated touch, the five ground-floor searches, upstairs, letter, song cues, credits and replay. Final Console reads during and after Play returned no errors or warnings. Editor only, no physical Android test or APK.

[Left exit](References/HouseWings/Left.jpg) · [Left hall](References/HouseWings/LeftEnd.jpg) · [Kitchen](References/HouseWings/KitchenCup.jpg) · [Right exit](References/HouseWings/Right.jpg) · [Right hall](References/HouseWings/RightEnd.jpg) · [Right wing](References/HouseWings/RightWing.jpg) · [Stairs](References/HouseWings/Approach.jpg) · [Upstairs](References/HouseWings/Upper.jpg)

## Post-v24 · Chapter 10 door navigation

Unity 6000.3.29f1, OvertimePrototype, separate Play sessions via Unity MCP. **Check house coverage** passed 53,809 simulated steps over 1280×720, 1920×1080, 2160×1080, 2340×1080, 2400×1080, 2520×1080 and 2048×1536 camera targets. On each side of the TV lounge, the review held direction for 66 additional 80 ms steps after reaching the limit. It checked idle speed, distinct hall arrivals, held action without re-entry, manual re-entry and photo progress. It crossed the hall, visited both limits in each of the six keyed rooms, inspected, exited and re-entered each, then completed the upstairs and ending route. Slot 24 restored independently.

**Check The Broken Promise** passed, including virtual touch on both lounge exits, key drawer, keyboard input checks, search gates, stairs, letter, score cues, credits and replay. Final Console queries during and after both runs reported zero errors or warnings. Editor refresh previously logged a Unity MCP websocket reconnect warning.

[Comparison gallery](References/HouseDoors/README.md). Reviewed room and control captures and sampled crossing sequences at 80 ms intervals. The camera cuts at the open door. The motion captures under Library/HouseDoors/1280 omit the HUD. No physical Android test, APK or publication.

## Post-v24 · Chapter 10 room coverage

Unity 6000.3.29f1, OvertimePrototype, separate fresh Play sessions using Unity MCP. **Check house coverage** passed 41,825 simulated steps across camera render targets 1280×720, 1920×1080, 2160×1080, 2340×1080, 2400×1080, 2520×1080 and 2048×1536. The route starts at 23, checks manual entry, the living room and both halls, climbs the stairs, reaches the master bedroom through the scored sequence, completes the ending and separately restores 24. For kitchen, drawing room, bathroom, guest bedroom, children’s room and study it holds each movement limit for 3.2 seconds after walking, samples the middle, inspects, leaves and re-enters with progress intact. The master bedroom is cinematic only.

**Check The Broken Promise** passed the muted route, simulated controls, checkpoint checks, letter, score cues, six accents, credits, replay and menu choices. No warnings or errors in the final Console reads during or after either run. Earlier refreshes logged MCP reconnect and Visual Studio UDP port warnings. No changes to those tools.

[Before and after, room limits and staircase](References/HouseCoverage/README.md). Visually inspected captures at 16:9, 21:9 and 4:3 and sampled consecutive entrance, guest doorway and stair sequences. Check house coverage writes camera captures under Library/HouseCoverage with Motion frames at 80 ms intervals under 1280. The seven sizes exercise camera projection in the Editor. They do not establish device performance or validate Android safe areas. No APK built.

## Post-v23 gate, street and house continuity

Unity 6000.3.29f1, OvertimePrototype, separate Editor Play sessions. Check The Run Home, Check The Rescue, Check The Broken Promise and Check and record opening passed. The campaign check initially advanced simulated input against the live audio clock and stopped at Grief. HouseStep now uses simulated time in the Editor unless recording the live score. The rerun passed 73 touch checks including the Chapter 09 to 10 transition and saved completion. No phone or new package test.

[Gate](References/HomeContinuity/HomeLanding.png) · [Street](References/HomeContinuity/HomeStreetJoin.png) · [Living room](References/HomeContinuity/FinaleLivingJoin.png) · [Hall](References/HomeContinuity/FinaleGallery.png) · [Stairs](References/HomeContinuity/FinaleStairJoin.png) · [Upstairs](References/HomeContinuity/FinaleUpper.png) · [Lever](References/HomeContinuity/FinaleHandle.png)

## Chapter 10 · Sang Banay Jahan · 3c6aef1

Unity 6000.3.29f1, OvertimePrototype, Android target in the Windows Editor. [31 Game view captures](References/EndingScore/README.md) · [music and action cues](THE_BROKEN_PROMISE.md#sang-banay-jahan--music-and-picture-cues).

- **Check The Broken Promise** passed in fresh Play sessions. The route covered the entrance, keys, required searches, stairs, physical pickup, page navigation by simulated touch, repeated early dismissal attempts, paused reading, waiting beyond the minimum and manual dismissal. The test checks that the source stays silent before dismissal. The half-second paper entrance precedes the 20 seconds of reading.
- **Timing** passed virtual sample positions at 24, 30, 60 and 120 Hz. The lower rates omitted Open, the higher rates sent a press every frame. The door stayed shut until the first chorus. The second chorus reached Collapse. Credits waited for the end. These are state tests, not device frame-rate measurements.
- **Record Sang Banay Jahan** ran the real AudioSource clock, checked a pause and resume near seven seconds and reached credits and completion with no Open input. The MP4 has 2,366 frames at 15 fps with the clean music track. It excludes ambient effects, pause time and credits. The Editor continued through credits. Both live runs passed through the last sample. The revised recording is `Builds/Chapter10-3c6aef1-SangBanayJahan.mp4` outside version control. The final check and live run returned no Console errors or warnings.
- **Review** covered the full audio and sampled images from the recorded performance. The first recording showed a premature kneeling insert with a second letter and an eye-line crop. The revision stays with the standing rig until the collapse, moves the pause control clear of the family and returns to the dropped letter between the embrace and photograph.
- **Checkpoints** passed the closed slot 24 reset and completion menu paths. An isolated ShiftProfile complete/save-data JSON round trip returned current 25, completed true and Available(25) true. The runtime calls CompleteStory only after credits. No live save was overwritten.
- **Limits** include no physical phone, Android app suspension or device-speaker test. Existing reaction plates and silhouettes remain illustrated. There is no new recorded crying, paper or creaking effect. The MP3 uses Unity's default decompressed load in this project, so budget about 53 MiB for decoded stereo samples during the finale. Inspect device memory before packaging.


## Chapter 10 house continuity · c20baed

Windows Unity 6000.3.29f1 via Unity MCP, OvertimePrototype. The baseline used the earlier house traversal. The revised checks used separate Play sessions and the review profile. [12 baseline and 39 updated captures](References/HouseContinuity/README.md).

| Check | Result |
| --- | --- |
| Check The Broken Promise | Passed manual entrance, locked door, drawer timing, required searches, 22-step climb, slot 24, early access denial, letter, grief pause, six distinct inputs, reveal, completion, replay, load list and restart selection. |
| Input and timing | Simulated touch, Space, Up and E passed. Continuing to hold E produced no second edge. The letter remained open after 321 idle steps of 0.08 s. Early repeat and held Open inputs did not advance attempts. A guard checked displacement and forbidden early opening on each test step. |
| Check The Run Home | Passed full muted route, swipes, touch, keyboard, retries and movement checks at 24, 30, 60, 90 and 120 Hz. Repeated after guarding teardown. |
| Check The Rescue | Passed the muted companion, switch, capture, retry, farewell and lobby checks after the shared rig change. |
| Check difficulty | Hard, Easy and Medium campaign traversals passed, including migration, checkpoints, Continue, retry and ending. This run preceded the final porch, bear and teardown cleanup. The door interaction has no difficulty branches. |
| Check and record opening | Final run passed 73 touch checks, all ten chapters including the 09 → 10 handoff, checkpoint restoration, completion, settings and escape. Recording of the opening in Builds/Opening-20261226-003519.mp4. |
| Console | Final MCP read returned zero errors and warnings. The final recording, Home and Shift log segment was clean. An earlier duplicate declaration, interrupted recorder and destroyed HomeStage root were corrected before the final checks. |

### Visual and motion review

The entrance used a position reset and black fade. Room transitions faded a complete room over the hall, and the stairs used continuous diagonal travel with no near rail. The old pressure puzzle led to the family before the note. The old grief motion shifted the whole actor sideways. The revision uses shared thresholds, a cutaway mask, foreground furniture and rail, foot targets, separate arm and torso animation, a physical note and a gated final reveal. The letter string was compared with the previous revision and matched exactly.

The first recording exposed a family layer outside the bedroom opening, duplicate note on the reveal plate, hand below the lever, and a gap at the landing. Further captures exposed hall posts outside and an extra bear. Corrected these and inspected the revised frames. The local silent movie **Builds/Chapter10-c20baed-Review.mp4** contains 6,940 frames at 25 fps, 1920 × 840. It replays the test route and shortens only idle reading time. The simulation rate is not a performance measurement. Selected frames and dense motion samples were reviewed from the videos.

| Movie time | Check |
| --- | --- |
| 00:08–00:11 | Porch and entrance |
| 00:16–01:44 | Photo, locks, keys, rooms and returns |
| 01:44–01:54 | Stair contacts and landing |
| 01:54–02:43 | Upper hall, master restriction, toy and study |
| 02:43–03:03 | Pickup, reading, lowered hands and grief |
| 03:03–03:25 | Handle, knocking, Open actions and obstruction |
| 03:25–04:38 | Family, memories, silhouettes, photograph, titles, credits and completion |

### Limits

The walkthrough uses programmed inputs. The visual check used captured gameplay rather than a separate human-controlled run. Safe-area calculations passed for 4:3, 16:9, 18:9, 19.5:9, 20:9 and 21:9 at a nominal 900-pixel height with inset margins. No physical Android run, frame-time profile or device listening test. Existing painted room details and cinematic stills remain. The approach uses a cutaway, not a fully modelled house. Arm and shoe alignment is approximate at sprite edges. No new facial animation assets, individual tears, voiced sobs, paper rustle or hinge creak. Rain, breathing, steps, latch, knock and impacts use the existing audio system. No APK or publication.

## Chapter 04 continuity · b367f9c

Unity 6000.3.29f1 Windows Editor, Assets/Scenes/OvertimePrototype.unity, Unity MCP. Fresh Play sessions with the isolated review profile. No phone or APK test.

- **Check The Rescue** passed. Muted traversal through the vent, full conversation and staged exit. Position continuity checked every 0.1 s during exit. The briefing and 5.5 seconds of idle play after it kept both survivors crouched in cover. Slot 21 direct entry and death retry also survived 5.5 seconds each. A simulated touch deliberately stood Ayaan up. Moving into the gap produced a real patrol capture. Crouch-walking with the patrol clear allowed the dual controls to open the shutter.
- The first exposure probe stopped inside the sofa. The corrected probe walks into the gap. Crossing immediately after the idle wait also demonstrated that the patrol can catch the player. The traversal now observes patrol position and waits for Sana to catch up before crossing.
- The grab timeout, intentional Push presses, recoil and retry passed. Stopping after release triggered a Sana capture within 0.53 m of the recorded attacker. Retrying and holding Right reached the junction. The test requires the lead infected in the rear portion of the camera for over 80% of sampled sprint frames. The fire shutter held during the farewell. Manual movement entered reception and released the Rescue stage.
- Independent fixed-step pursuit simulations reached the junction in all 18 combinations of Easy, Medium and Hard, 24/60/144 Hz and immediate or 0.9 s delayed movement. These are logic checks, not device frame rate measurements.
- **Check and record opening** passed 73 touch checks and the ten-chapter route including Power Failure, The Rescue and Lobby Escape. Local recording in `Builds/Opening-20261225-172232.mp4`. **Check The Broken Promise** passed through credits, replay, selection, restart and touch.
- **Check difficulty** exercised all three campaign routes, checkpoint loading and Continue. The review runs the same Rescue traversal on each difficulty. The standalone Rescue review adds input, failure and retry scenarios.

### Reviewed Play Mode captures

| Moment | Frames |
| --- | --- |
| Conference room | [Behind glass](References/RescueContinuity/Conference.png) · [Ayaan crossing](References/RescueContinuity/Doorway.png) · [Sana following](References/RescueContinuity/Following.png) |
| Controls | [Briefing](References/RescueContinuity/Briefing.png) · [Hands off, Stand available](References/RescueContinuity/Hidden.png) |
| Struggle | [Grab](References/RescueContinuity/Grab.png) · [Release](References/RescueContinuity/Released.png) · [Stopped run, contact](References/RescueContinuity/Contact.png) |
| Escape | [Pursuit](References/RescueContinuity/Lead.png) · [Landing approach](References/RescueContinuity/Approach.png) · [Shutter closed](References/RescueContinuity/Secured.png) |
| Transition | [Stairs](References/RescueContinuity/Stairs.png) · [Reception](References/RescueContinuity/Reception.png) · [Lobby](References/RescueContinuity/Lobby.png) |

## Local campaign difficulty after v22

Unity 6000.3.29f1, OvertimePrototype, Windows Editor. The runtime is `aee76d6`. Review code is `6d30827`. The [configuration guide](DIFFICULTY_SYSTEM.md) explains the balance adjustments.

| Fresh Play session | Result |
| --- | --- |
| Check office rules | Passed at 24, 30, 60 and 120 Hz |
| Check security doors | Passed wiring, touch inspection, keypad, pursuit, retry, gate and cancellation |
| Check Walker attacks | Passed 20 attacks and 619 jaw checks, maximum offset 0.000001 |
| Check The Rescue | Passed commands, missed sync, capture, retries, shutter and farewell |
| Check lobby escape | Passed lobby, elevator, Detour, garage, driving, running and checkpoint recovery |
| Check The Road Home | Passed grips, escape, stall, collisions, retries, four routes, front strike and tree |
| Check The Run Home | Passed muted chase, touch, swipes, keyboard, captures and retries at five simulated rates |
| Check The Broken Promise | Passed both floors, pressure, letter, credits, replay and restart selection |
| Check and record opening | Passed 73 touch checks and all chapters. Unity mix peak 0.364 in the first recording |
| Check difficulty | Passed Hard, Easy and Medium from the title through completion. Loaded 24 playable slots per mode and verified completion slot 25 |

The new review runs muted. It checks legacy and malformed difficulty fields, cancellation, deferred replacement, touch selection, keyboard selection, Continue, gate timeout and retry, press requirements and the campaign. Text bounds were checked in the Game view. Safe-area geometry was checked mathematically at 4:3, 16:9, 18:9, 19.5:9, 20:9 and 21:9. The dodge simulation delays the first decision by 650 ms and follow-up presses by 280 ms at 24, 30, 60, 90 and 120 Hz. Relay checks independently solve 100 generated boards per mode. The garage search confirms shortest paths of 4, 7 and 8 moves.

Additional Unity MCP simulations passed all 48 combinations of four key desks, three modes and four frame rates. The first Easy run failed at desk one at 24 Hz before extending phone distractions. Both alternate driving modes reached tick 3,600 with zero impacts at targets of 42, 65, 84 and 110 km/h. Hard needs a pause at cover where Medium can keep walking. The review waits for the patrol before crossing. Attempts that missed an Easy lift push and failed the Hard cabinet prompted the fixes documented in the tuning guide.

The passing Play sessions reported no Console errors or warnings. The Editor log included a Visual Studio integration UDP port warning during assembly reload. This was separate from gameplay. Device performance, true Android touch ergonomics and cold app restarts remain unverified. No APK was generated.

### Unity screenshots

| Mode | Selection | Same street distance | Gate target |
| --- | --- | --- | --- |
| Easy | [Picker](References/Difficulty/Easy.png) | [Dodge](References/Difficulty/DodgeEasy.png) | [7 presses](References/Difficulty/GateEasy.png) |
| Medium | [Picker](References/Difficulty/Medium.png) | [Dodge](References/Difficulty/DodgeMedium.png) | [10 presses](References/Difficulty/GateMedium.png) |
| Hard | [Picker](References/Difficulty/Hard.png) | [Dodge](References/Difficulty/DodgeHard.png) | [14 presses](References/Difficulty/GateHard.png) |

The selected mode also appears in [Continue](References/Difficulty/ContinueEasy.png) and [Pause](References/Difficulty/PauseEasy.png).

## v22 · Rescue handoff, road chase and rain

- Unity Play Mode passed 71 campaign checks after the 3D runner change. The Rescue grab was reachable at eight simulated rates from 24 to 144 Hz. The muted road test covered 24, 30, 60, 90 and 120 Hz, swipes, buttons, grabs, retries and removal of the 3D rig at the gate. The 2D fallback was checked separately.
- After the campaign run, the rain change passed a separate Unity audio check. Loop RMS dropped by 14.9 dB. Effects levels 0, 5 and 10 scaled correctly and the morning mute still worked.
- Android 1.0.22 (22) succeeded with zero errors and two Unity MCP WebSocket disconnect warnings. ARM64 landscape, same package and signing certificate as v21, APK v2 signature verified. No internet permission. Hardware performance and in-place upgrade remain unverified.
- Local APK size is 339,319,313 bytes. SHA-256 `0FBEAAD24BAF58833E791257C3406F97D68D1FD9664A47FC6FB44A5C4988F274`.

## v21 · The Broken Promise

Gameplay 915b850 and pursuit caac2e5. The final Unity Play Mode traversal passed 71 checks across ten chapters, checkpoint reloads, menu navigation, completion and settings. No new console errors were observed. The Rescue review checked a delayed restart, separation before the farewell and capture when lingering. The muted house review exercised synthetic touch and keyboard, physical searches, excessive pressure, three controlled intervals, manual letter dismissal after 25 seconds, credits and completion choices. The campaign rerun also rejected an early second drawer tap. See [32 captures](THE_BROKEN_PROMISE.md).

Unity Android build succeeded with zero errors and warnings. CLOCK-OUT-Overtime-v21.apk contains com.deadbolt.clockout 1.0.21 (21), ARM64 landscape, no INTERNET permission, 339226663 bytes. APK v2 signature verified with the same certificate as v20. SHA-256 `859042FBABC4C167826AC21FC8D3C5B8BF06D150CB189D6955056D1522A9B7A2`. No ADB device was attached. Upgrade, actual touch, performance and cutouts need device testing.

## Android v20 • The Rescue and the revised run

Gameplay commits `258bc1f` and `a30e626`. Unity 6000.3.29f1, OvertimePrototype, Android target. See [controls, implementation and 26 inspected Play Mode frames](THE_RESCUE.md). The Editor tests use scripted inputs, simulated Input System devices and a test profile.

| Check | Observed result |
| --- | --- |
| HomeReview | Passed muted route, three pre-phone dream images, wake, distraction, door, uninterrupted rear run, grab, gate, retries, walk and doorstep. Rules passed at 30, 60 and 90 simulation steps per second. |
| RescueReview | Passed muted introduction, moving and climbing the cabinet, weak grille pause and recovery, meeting, follow, wait, hide, cover and both switches. A missed window reset both controls. |
| Chase and recovery | Passed chair trigger, approach requirement, held-input guard, failed rescue and retry, five separate pushes, junction, farewell, manual walk and lobby entry. |
| Touch input | Simulated taps covered movement, crouch, companion controls, cabinet push, climb, signal, both switches and rescue push. No physical touch measurements. |
| ShiftReview | Passed 65 touch checks, including all four interlude menu entries, completion flag, old saves, story and settings. Campaign traversal reached the doorstep through the lobby, lift, Detour, garage and driving checks. |
| Existing mechanics | Office rules passed at 24, 30, 60 and 120 Hz. AccessReview passed wiring, timer, touch, four desks, code, capture, retry, key search, cancelled unlock and exit. BiteReview passed 20 attacks and 619 jaw checks. |
| Console | The initial review stopped on a narrow gap before the second lever. Adjusted the cover spans and reran. Final Play Mode and post-stop Console queries returned no warnings or errors. The Editor had separately reported a VS messaging port 56970 warning during earlier script refreshes. |
| Visual review | Corrected the rear rig texture binding, crawl knee contact, overlapping prompts, mirrored sign, stair alignment and furniture placement. The review covers selected frames and leaves continuous motion quality for further playtesting. |

**Build** Unity reported success in 3 min 31 s with zero errors and zero warnings. The APK at `Builds/CLOCK-OUT-Overtime-v20.apk` is 295,653,081 bytes. Package `com.deadbolt.clockout` uses 1.0.20 (20), ARM64, min SDK 25, target SDK 36, landscape and no Internet permission. Android apksigner verified v2 and matching v19/v20 signer certificates. File SHA-256 is `F88F647551A5A9296232194D0AB145D2ACC87A09689245B22477D717DB889C36`.

**Outstanding** ADB listed no phone. Installation over a real v19 profile, saves on a phone, touch feel, aspect ratios, memory, battery, thermal behaviour and device FPS remain unverified. Simulation frequencies are not device performance measurements.

## Android v19 • The Run Home

Gameplay `0dd5a45` on Unity 6000.3.29f1. The stage continues directly from the v18 tree crash. The [Play Mode gallery](RUN_HOME.md#play-mode-captures) has 19 captures. A previous Level 08 was absent from the baseline.

| Check | Result |
| --- | --- |
| HomeReview | Passed the muted wreck, 1% distraction, jammed door, 30 hazards, three memories, successful struggle, gate, two-way walk and arrival. A failed struggle and a failed climb both reached the capture sequence and retried from their respective checkpoints. |
| Input | Unity Input System virtual keyboard and touchscreen passed left, right, jump, slide, Space, repeated press suppression, phone, climb, pause and held walking with release. No physical touchscreen was attached. |
| Balance | The test driver cleared the route at 30, 60 and 90 simulation steps per second without a forced stumble. Stamina recovered during clear intervals and finished positive with fatigue active. These are test step rates, not device FPS. |
| RoadReview | Passed the 40 km/h threshold, release and stall cases, two retries, four driving routes and tree crash handoff. |
| ShiftReview | Passed 53 touch checks, settings and checkpoint traversal across 18 save indices. The campaign route included the office puzzles, lobby, lift, Detour, parking, drive and final walk. It restored the gate via Continue and replayed earlier chapters with later unlocks intact. |
| Play Mode diagnostics | The final HomeReview and campaign sessions showed no Console errors or warnings. Earlier checks exposed a shared camera transform, missing obstacle supports, framing gaps and a simulated tap before the first input update. Fixed and retested. A separate Visual Studio UDP listener warning occurred on script reload. |

**APK verification.** Unity built `Builds/CLOCK-OUT-Overtime-v19.apk` in 2m 40s with zero errors and two MCP WebSocket warnings during the long build. The Editor reconnected. The actual file is 269,277,985 bytes. Android build tools confirmed `com.deadbolt.clockout`, version 1.0.19 (19), ARM64, landscape, minimum SDK 25, target SDK 36 and no INTERNET permission. The v2 signature verified and the signing certificate matched v18. The v18 checksum remained unchanged.

SHA-256 for v19 is `67277C877ABB6D942E4F97C58ADAF59CAF0DAA6E3837862638A4DEA7E94CBD29`.

**Pending.** ADB listed no attached device. Installation, retained device saves, sustained FPS, thermal behaviour, audio balance, touch comfort and different phone aspect ratios still need device evidence.

## Android v18

Unity built gameplay `d096c7a` with zero errors and warnings. Verified 235,227,153 bytes, version 1.0.18, ARM64, landscape, no INTERNET permission and matching v17 signer. Physical testing pending.

## Editor revision after v17 • Gameplay commit `d096c7a`

The [16 Play Mode frames](ROAD_HOME.md) were recorded at 1920 × 840 in OvertimePrototype. No new APK was requested or built. The v17 APK SHA-256 is unchanged.

| Check | Result |
| --- | --- |
| RoadReview | Passed the 40 km/h boundary, runner leaving the sidewalk, no attackers without nearby actors, single-grip acceleration and release, one through four physical contacts with increasing drag, windshield damage, stall and retry. |
| Checkpoints | Start and midpoint retries passed. The first test expected a save during the longer release animation. The revised check confirms that saving is deferred through release and occurs once clear. |
| Driving and ending | Arrow keys, simultaneous simulated touchscreen inputs, pause, collision and recovery passed. Clean routes at 42, 65, 84 and 110 km/h completed 3,600 steps. A mandatory runner strike produced stage five glass and the car stopped at the tree before the truck. A four-grip last-tick check returned Overrun with zero speed. |
| LobbyReview | Muted route from lobby through garage, drive, story ending and checkpoint recovery passed. Both lift descents faced the doors with no crouch. All nine cover sprites passed the height and floor checks. |
| ShiftReview | Passed the opening and route, 53 simulated touch checks, 15 saves, settings and campaign replay. |
| OfficeChecks and BiteReview | Passed office rules and 20 Walker attacks with 619 jaw checks. Maximum reported offset 0.000001. |
| Console | No errors or warnings on final Play sessions or after stopping. Visual Studio UDP port 56906 warned during script reload. |

Simulated inputs and automated route checks do not establish physical Android performance or human play balance.

## v17 • The Road Home

Gameplay commit `d8aaba6` · Unity 6000.3.29f1 · UniversalRP · Android target · `Assets/Scenes/OvertimePrototype.unity`. The [15 in-game frames](ROAD_HOME.md) are Unity Play Mode captures at 1920 × 840.

| Check | Result |
| --- | --- |
| RoadReview · input | Passed the four arrow keys, two simulated simultaneous held touches for left and gas, and pause with zero progression. |
| RoadReview · timing | A scripted driver using the normal commands completed the drive muted. Deterministic checks at 42, 65, 84 and 110 km/h avoided all ordinary hazards. Each ran 3,600 simulation ticks before the roadblock. These checks do not measure wall-clock FPS. |
| RoadReview · contact | Passed low speed with no infected present, nearby pursuit, acceleration to escape, side glass damage, overrun and retry. Checked the effect of an 82 km/h Walker impact, stopping at a solid car at 54 km/h, steering out and a fatal truck impact at 110 km/h. |
| RoadReview · checkpoint | Both retries passed. The 30-second snapshot matched the serialized state on restore and after a second overrun. An additional test deferred a save during an attack and enabled it after acceleration. |
| RoadReview · story | Late debris damaged the windshield on each clean run. The blockade, braking, left skid, divider impact and aftermath reached END OF LEVEL 07 with a success result. Corrected floating gauges and the skyline edge exposed on the hard turn. |
| LobbyReview and GarageReview | Passed the muted route through the lobby, lift, Detour, garage, ignition, lock, gate and escape to the drive and ending, then lobby checkpoint recovery. |
| ShiftReview | Passed the campaign replay with 53 simulated touch checks, 15-save progression, settings, midpoint reload, pause and earlier checkpoint replay. The test now taps the driver's pause control at slot 15. |
| OfficeChecks and BiteReview | Office checks passed at 24, 30, 60 and 120 Hz. Passed 20 attacks and 619 jaw samples with maximum reported offset 0.000001. |
| Console | Zero errors or warnings on final Play runs, after stopping and after packaging. A Visual Studio UDP port 56906 warning occurred on script refresh. |

### Android package

Unity completed the Android build in 153 seconds with zero errors and zero warnings. The initial MCP command did not wait through the entire build. The completed Unity BuildReport confirmed success. The actual `Builds/CLOCK-OUT-Overtime-v17.apk` contains **229,648,163 bytes**. AAPT confirmed `com.deadbolt.clockout`, version 1.0.17 (17), ARM64, landscape, minimum API 25, target 36 and no INTERNET permission. Android apksigner verified v2 and the same signing certificate as v16. The previous APK hash is unchanged.

SHA-256 `FF3332038D2A860AFAECAAEC69F97060190549D1BC18873D7B809F2BCDD054BF`.

ADB showed no device. Physical installation, prior-save migration on hardware, touch ergonomics, frame rate, memory, thermals, audio balance and independent muted player comprehension remain pending.

## v16 • The Last Exit

Gameplay commit `b349b99` · Unity 6000.3.29f1 · UniversalRP · Android target · `Assets/Scenes/OvertimePrototype.unity`. The [15 Play Mode captures](LAST_EXIT.md) were taken at 1920 × 840. Recorded tests inject Unity Input System events for touch targets and advance the game directly for walking and timing.

| Check | Result |
| --- | --- |
| GarageReview | Passed with the listener muted. Tested the crouch toggle, B-12, the first failed start with 25 units available, accessory switching, the 70-unit threshold, lock drag, close and resume, undo, reset, opening, physical backtrack, manual second ignition, window pursuit and title. |
| GarageReview.Rules | Breadth-first search found a shortest solution of seven slides. Boundary, fixed pin, occupied rail and stopped-under-cover checks passed. Run exposure sampled at 30, 60 and 120 simulation steps per second. |
| GarageReview.Retries | Forced a real exposed capture from each of saves 11–13 and retried through the gameplay loop. Checked player spawn, gate and ignition state. |
| LobbyReview | Passed muted through the lobby, lift, Detour, basement transition, garage and Level 07 title, followed by the lobby capture and retry. |
| ShiftReview | Passed 53 simulated touch checks, the campaign route, settings, 13-slot progression, resume at 13 and earlier checkpoint replay. Uses an isolated review profile. |
| OfficeChecks and BiteReview | Prior office rules passed. Twenty attacks and 619 jaw checks passed with a maximum measured offset of 0.000001 Unity units. |
| Console | Final Play sessions showed no errors or warnings. A Visual Studio UDP port warning occurred during script reload. The two Android build warnings were MCP WebSocket disconnects. MCP subsequently returned the successful BuildReport. |

### Android package

`Builds/CLOCK-OUT-Overtime-v16.apk` contains **193,161,111 bytes**. Unity reported success with 0 errors and 2 warnings. AAPT verified `com.deadbolt.clockout`, version 1.0.16 (16), ARM64 and landscape. The package has no INTERNET permission. APK Signature Scheme v2 passed. The signer matches v15 and the previous APK hash is unchanged.

SHA-256 `15FD9AAEFD67E0EA0B7BF9EB797A8A5ACFF0A2A1AA9A2C49B4C324BFA4A52B91`.

ADB listed no connected devices. Physical install, old-save migration, hardware inputs, memory, sustained FPS, thermals and independent muted comprehension remain open. The Editor runs establish progression and interface behaviour only.

## v15 • The Detour

Android build succeeded with zero errors and warnings. Verified ARM64, com.deadbolt.clockout 1.0.15 (15), APK signature v2, 170,618,689 bytes. SHA-256 `9920A3FCBECDAED2235A44FC69E7B3D7B59365D9E19D0BC631BB978547E7CF67`.

Unity MCP ran LobbyReview on OvertimePrototype with AudioListener volume zero during the route. The run passed the lobby, lift failure and retry, descent fault, floor entry, live surveillance, early shutter closure and recovery, storage seal, glass crossing, terminal restart, chase failure, checkpoint retry, successful return and existing basement arrival. The chase test checks 15–20 seconds of simulated time at 60 steps per second. The final Play Mode Console showed no errors or warnings.

Simulated touches exercised camera selection, shutter A, PA, RESTART and B. The route also used direct simulation commands. A separate noisy sprint triggered investigation without immediate capture. The three checkpoint models restored expected floor state. OfficeChecks and BiteReview passed, including 20 attacks and 619 jaw checks. Rizwan confirmed a mobile test of v15. Device, results and performance measurements were not supplied. A full cold-start save migration, independent muted comprehension session and complete opening-to-ending regression remain unverified.

[Malfunction](References/V15_Descent.png) · [Arrival](References/V15_Floor02.png) · [Live CCTV](References/V15_CCTV.png) · [Storage](References/V15_Storage.png) · [Sealed](References/V15_Trapped.png) · [Glass](References/V15_Noise.png) · [Terminal](References/V15_Terminal.png) · [Chase](References/V15_DetourChase.png) · [Basement](References/V15_Basement.png)

## v14 • Lift landing and lobby controls

Android build succeeded with zero errors and warnings. Verified package `com.deadbolt.clockout`, ARM64, 1.0.14 (14), 170,601,109 bytes and APK v2 signature. SHA-256 `99FC37D05BFFDA49466E7809E991C9B16C7AA0CC2E056F283A09423FA1BF33FE`.

LobbyReview passed in Unity Play Mode. Simulated touch toggled DOWN, kept Ayaan crouched through 40 movement steps and toggled STAND. Relay hints started hidden. Tapping HINT preserved the puzzle state. The lead Walker was still beyond x = 3 about 0.93 seconds after the arrival chime. Failed defense restored the solved checkpoint. Ten defensive inputs led to basement arrival. The lobby retry restored the original patrols. The final Play Mode Console was clear. Physical Android testing remains pending.

[Left entry and stairs](References/V14_Stairs.png) · [Hint](References/V14_Hint.png) · [Arrival](References/V14_Arrival.png) · [Defense](References/V14_Defense1.png)

## Camera-side sofa cover • 8678921

Unity Editor Play Mode passed LobbyReview through the trolley, drawer, alarm, lift, basement and retry. Standing drew attention at under 0.05 world units of horizontal separation without a grab across the backrest. Lowering restored cover. An exposed capture kept Ayaan grounded for 180 simulation steps. OfficeChecks and BiteReview passed with 20 attacks and 619 jaw checks. Final Console had no warnings or errors. Android remains untested for this change.

[Approach](References/Front_SofaLow.png) · [Release](References/Front_SofaRelease.png) · [Crouch](References/Front_Crouch.png) · [Overlap](References/Front_SofaOverlap.png) · [Cover](References/Front_SofaShelter.png)

The earlier lobby screenshots below show superseded layering.

## Lobby cover after v13

LobbyReview checked the player sorting group during walking, lowering and rising. The floor position remained fixed and standing removed concealment. The crouched approach passed the first patrol, and the exposed running test triggered capture. The full lobby, elevator, basement and checkpoint recovery route passed in Play Mode. [Walking](References/Lobby_SofaWalk.png) · [Crouched](References/Lobby_SofaLow.png) · [Standing again](References/Lobby_SofaRelease.png).

## Android v13 build

Unity MCP job build-e2ac89f33f succeeded with zero errors. All four build warnings were transient Unity MCP WebSocket closures. The connection recovered. The APK is Builds/CLOCK-OUT-Overtime-v13.apk, 170,600,069 bytes. Android build tools confirmed com.deadbolt.clockout, 1.0.13 (13), landscape, arm64-v8a, a valid APK Signature Scheme v2 signature and no INTERNET permission. SHA-256 is 1FCF23C2691759A9068A9D8CE0AA790392164F225BFAA303E5F452CC01368101. No device was attached.

## v13 • Unity 6000.3.29f1

[Play Mode frames and route](ELEVATOR_ESCAPE.md). The automated route used time steps of 1/60 s, scripted movement and virtual touch for the trolley, drawer, alarm, relays, B and PUSH. It covered a failed defense, capture, retry with a repaired circuit, successful defense, closing doors, descent, basement and lobby reset. RelayReview checked all 81 switch/target relationships and cross-checked 100 layouts against exhaustive press masks. Exposed running triggered capture. Crouched traversal depended on timing at sofa gaps.

ShiftReview passed 53 virtual touch checks, seven saves, settings and escape. OfficeChecks, AccessReview and BiteReview passed, including 20 attack cases and 619 jaw samples. The full morning film was not re-recorded. Individual physical keyboard presses, every phone aspect ratio, audio fidelity and Android hardware performance were not measured. Visual Studio reported a UDP messaging warning on Editor reload.

## Lobby Escape • Unity Editor

LobbyReview passed a 60-step-per-second scripted route using virtual touchscreen input for the scanner close, trolley, drawer, key and dial. Movement and context actions used the existing command interface. Holding grab added no pushes. Fifteen distinct pushes broke the pane. Five Walkers investigated. Tested a missed dial press, cancellation and retained progress, four-second delay, 18-second ringing, three-second unlock, physical crossing, exposed capture and retry to the initial lobby patrols. The automated walk crossed with about 2.3 seconds of ringing left.

[Scanner](References/Lobby_Scanner.png) · [Cart](References/Lobby_Trolley.png) · [Push](References/Lobby_Push.png) · [Impact](References/Lobby_Glass.png) · [Cover](References/Lobby_Passing.png) · [Key](References/Lobby_Key.png) · [Tray](References/Lobby_Spill.png) · [Dial](References/Lobby_Dial.png) · [Bell](References/Lobby_Ringing.png) · [Override](References/Lobby_Override.png) · [Exit](References/Lobby_Escape.png)

ShiftReview passed 53 touch checks, five saves, settings and escape. OfficeChecks passed. BiteReview passed 20 attacks and 619 jaw samples. AccessReview passed the wiring, keypad and Power Failure routes. Fixed the first cover timing and missing dial graphics. Visual Studio messaging reported a UDP warning on reload. No console warnings or errors remained after stopping. No physical Android test or APK.

## Power Failure • Editor Play Mode at 1920 × 840

- OfficeChecks passed all four key positions at 24, 30, 60 and 120 simulation steps per second. Checked the locked boundary, unattended capture, stable key placement on retry, manual pickup, distraction from cover, unlock and walk-through.
- AccessReview passed wiring including timeout and retry, ordinary storage and empty inspection, keypad, four service desks, gate patrol, manual collection, cancellation and escape. See [screenshots](SECURITY_DOORS.md).
- The INSPECT button stayed active with the same tint for 60 frames approaching the first records desk. ShiftReview passed 53 virtual touch checks, four saves, settings and escape. BiteReview passed 20 attacks and 619 jaw samples.
- Unity reported a Visual Studio UDP messaging warning on reload. No errors or warnings remained after Play Mode. No device, APK or full cinematic recording in this pass.

## Post-v12 opening review • Editor Play Mode

WorkdayReview passed 3,973 recorded frames across 16 stages, with 39 cinematic stills. The first test incorrectly treated inactive controls as visible. The updated test checks activeInHierarchy, rejects premature calls, follows the reveal, touches CALL, verifies the lure and leaves cover. See [1 s](References/Polish_Thought1.png), [4 s](References/Polish_Thought4.png), [7 s](References/Polish_Thought7.png) and [9 s](References/Polish_Thought9.png).

ShiftReview passed 53 touch checks, four saves, settings and escape. OfficeChecks completed. BiteReview passed 20 attacks and 620 jaw checks. AccessReview passed touch wiring, four desks, keypad, pursuit, capture, retry and suite. No warnings or errors after stopping. OvertimePrototype clean. No new Android package or physical device run.

## V12 Android package

MCP job `build-7fe1235ee9` succeeded in 203 seconds with zero Unity build errors or warnings. Build worker settings were restored. The scene was clean and the Console empty. AAPT confirmed `com.deadbolt.clockout` version 1.0.12 (12), ARM64, landscape, minimum API 25, target 36, no INTERNET permission. Apksigner verified APK Signature Scheme v2 and the same signing certificate as v11. The v11 SHA-256 still matches the original. V12 measured 146,032,703 bytes. SHA-256 `716C92D065BB7F830211AEE38D1B8CB358948B25B07FAF100E2ABFC1AAABE505`.

## Security doors · v12 · Editor review

Source baseline was the clean local commit `012855f` on main. Unity 6000.3.29f1 ran `OvertimePrototype` through the local MCP connection. The [capture gallery](SECURITY_DOORS.md) contains nine unmodified Play Mode views. The circuit initially obscured the approaching Walker. The final view puts it on the opposite side, with the cabinet behind the player.

| Test | Result and scope |
| --- | --- |
| Circuit | PASS. The Editor test connected the specified terminals with a virtual touchscreen, also drew a complete route with a virtual mouse and redrew it. Damage, diagonal, foreign endpoint and overlap attempts were rejected. The captured board opened at 35 s. |
| Simulation | PASS. AccessReview drove the real encounter in 1/60 s steps. The original East Wing Walker advanced. Close, wait and reopen retained a connection and consumed time. Pause retained the remaining time. Capture interrupted the panel near the deadline and retry returned to the locked cabinet. Successful wiring opened the exit and movement continued into Blind Spot. |
| Blind Spot | PASS. The review walked both ends, visited all four desks, hid and used CALL. It checked patrol motion during inspection, the revealed note, continued keypad access after errors and movement through the unlocked exit. The controls and close-ups were inspected in one landscape Game view. Travel limits are enforced by simulation rather than independent physics colliders. |
| Codes | PASS. A sample of 100 new assignments covered all three employee desks and multiple four-digit numbers. Register and code captures matched the selected desk. The retry retained the same assignment. Three wrong submissions cleared the display and caused investigation. Correct virtual touch input opened the passage into the Meeting Suite. App termination and relaunch remain device checks. |
| Existing gameplay | OfficeChecks passed at 24, 30, 60 and 120 Hz. BiteReview passed 20 attacks and 620 jaw checks with reported maximum offset 0.000001. ShiftReview passed 53 virtual touch checks including four saves, settings and escape. It uses scripted answers for the new locks. The dedicated door review exercises actual panel input. |
| Story | WorkdayReview passed 3,973 frames, 16 stages and 39 stills, audio peak 0.462. Local recording `Builds/The-Overtime-20261224-193506.mp4`. This run covered Scene 02 through the hidden start and leaving cover. Scene 01 was skipped in the menu regression. |
| Diagnostics | Zero errors and warnings on the final door and workday Play runs. The Editor reported a Visual Studio UDP messaging port conflict during recompilation. A temporary script syntax error was corrected before the final runs. No Android device was available via ADB. |

The tests used driven input and simulation steps. They do not measure human puzzle difficulty, thermal behavior, frame rate, cold-start load time, audio latency or phone usability. The legacy long-form video replay and full performance audit were not rerun.

## Overtime v11 · 24 December 2026

Unity MCP, Unity 6000.3.29f1, URP 2D, `Assets/Scenes/OvertimePrototype.unity`. Local checkpoint `e8edc2a` preserved the pre-existing Scene 02 work on main. The following results are from fresh Play sessions in the Editor. Video cadence is a recording setting.

| Check | Observed result |
| --- | --- |
| The Promise | PASS. 1,008 frames, 42 seconds, 15 beats. Unity mix peak 0.523, notification interval peak 0.364. The playhead reached 41.98 s. Scene 02 started with the encounter clock stopped. |
| Morning and outbreak | PASS. 3,973 frames at 24 fps, 16 stages, 39 scripted stills plus a live HUD capture at 1920 × 840. Mix peak 0.462. The review used virtual touch for the boss, the return and the chair. It checked the locked outside camera, presentation mode at stage boundaries, message widths, early alert suppression, the real alert, frozen gameplay clock and HUD. |
| Handoff | PASS. The player was hidden at the first Software desk without a captor. Five seconds later no Walker had acquired him. Virtual touch on the real USE button cleared cover. The user’s real checkpoint and furthest unlock were unchanged. |
| Title and saves | PASS. 53 touch checks on a separate review profile, including pause, resume, skips, load, new game, cancellation, confirmed restart, leaving cover, reversed sides, toggle run, four saves and the scripted escape. Mix peak 0.348. |
| Survival regressions | PASS. OfficeChecks at 24, 30, 60 and 120 Hz. BiteReview passed 20 attacks and 620 jaw checks with maximum reported offset 0.000001. |
| Console | No errors or warnings after the final Play runs or after stopping. Earlier portrait geometry and cleanup diagnostics were resolved. |

Review recordings are local to Builds. `The-Promise-20261224-185450.mp4` and `The-Overtime-20261224-185325.mp4` are separate captures with a tested Scene 01 to Scene 02 boundary. `Opening-20261224-185525.mp4` covers the menu review. [Selected frames and cues](OPENING_SEQUENCE.md) document the results.

The visual inspection covered the chair and typing pose, gait, manager door, wife’s messages, light changes, farewell, sleep, alarm, both failed calls, empty passage, emergency text, under-desk pose and live HUD. This is a visual assessment. The captured views cannot certify zero foot slip, exact anatomical contact or every notch and aspect ratio. ADB listed no physical device. Frame time, load latency, peak memory, thermal behavior, phone speaker playback, real touch, background/resume and an uninterrupted phone run remain pending.

### V11 package and follow-up

MCP build `build-be407ed451` succeeded in 214.4 seconds. Unity reported 0 errors and 2 warnings. Both were MCP WebSocket messages during the Gradle step. The connection recovered. Build tooling also printed a Clang argument warning and an SDK XML version warning. The original Editor worker target and temporary environment variables were restored. OvertimePrototype remained clean.

- `Builds/CLOCK-OUT-Overtime-v11.apk` measures 143,101,631 bytes on disk. The BuildReport total includes other build products. SHA-256 `304541F7D3C669BFBB6C9687A4D2B49A094CEC9CA25E99092E614FC545B8345E`.
- Android SDK apksigner verified v2 signing and the same certificate digest as v10. AAPT confirmed CLOCK OUT, `com.deadbolt.clockout`, 1.0.11, code 11, ARM64, minimum API 25, target 36, landscape and no INTERNET permission. Previous v9 and v10 hashes matched their recorded values.
- Follow-up MCP Play Mode inspection saw one active Ayaan, one Overtime and one camera. The advisory paused at 74.605 s with patrol time zero. Jumping to the handoff preview entered cover. At 6.91 seconds into live play Ayaan was still hidden with no chase. Restarting the morning preview returned to Rise, cleared cover and removed the alert. No Console errors or warnings in that Play session. The temporary background-running preference was restored.

## Earlier The Promise review · Editor only · 24 December 2026

Source following v10 commit `350cc64`. Unity 6000.3.29f1, OvertimePrototype. No new Android package was requested. The existing APKs retain their recorded hashes.

| Check | Evidence |
| --- | --- |
| Opening and navigation | 48 virtual touchscreen checks passed. The review exercised both New Game paths, pause, resume, skip, old-save protection, first save, settings, four checkpoints, Continue, Load Game and the scripted escape. It used a separate profile. |
| Uninterrupted story | All 1,008 frames passed the timeline and frozen gameplay clock checks at 24 fps. All 15 beats appeared. Window rain was muted and returned at the transition. The Software HUD appeared at bay zero. |
| Reading and focus | At 1920 × 840 the message bounds check passed. Visual inspection covered the opening, portrait, delivery state and final focus on Ayaan. The exact exchange is in [game design](GAME_DESIGN.md). |
| Audio and recording | The final recording used the live Unity mix. The playhead reached 41.98 s. The peak before encoding was 0.523 and the alert interval peaked at 0.364. At normal playback speed the game clock stayed at zero and the audio and scene both reached 33.408 s during the reply and 40.064 s on the close-up. |
| Regression | OfficeChecks passed at 24, 30, 60 and 120 Hz. BiteReview passed 20 attacks and 620 jaw alignment checks with maximum reported offset 0.000001. Unity MCP reported zero console errors or warnings after leaving Play mode. |
| Editor reload | After correcting array restoration in EngineeringFloor, a forced assembly reload in Play mode retained all four Walker references and returned to the poster. The full story ran after reload. The final opening frame and the close-up use the same portrait. |

The local file `Builds/The-Promise-20261224-151057.mp4` contains 42.000 s of H.264 video and 41.984 s of 48 kHz AAC audio, a difference of less than one video frame. SHA-256 `304DB108D6368D3B75456EADF1C1A8FCB7FA61360FE61DB11FB114B802A68DCC`. A warm-up frame initially advanced the capture harness and the muted preview path omitted the final partial DSP block. The recorder now initializes the test after warm-up and samples the WAV fallback by frame. The final passing recording exercised the live mix. The revised muted fallback is unverified.

This is a frame-controlled Editor recording. Device performance, audio focus after a phone interruption, compressed texture quality, cutouts and small-screen legibility remain open.

## V10 opening and navigation • 24 December 2026

The [main menu](References/Overtime_Menu_v10.png) runs in the Overtime scene. The checkpoint picker is shown [with all four entries reached](References/Overtime_Load_v10.png). The local Editor recording `Builds/Opening-20261224-141530.mp4` contains 180 H.264 frames at 1920 × 840, 30 Hz, 6.0 seconds and a 48 kHz stereo AAC track. Peak sample magnitude before encoding was 0.406. The output shows the title, lightning, crowd and transition into a new profile.

- **Editor pass.** CLOCK OUT → Check and record opening exercised 42 virtual-touch checks with separate test preferences. The launch held the encounter at zero elapsed time. The empty Continue and unreached checkpoint ignored taps. The test opened Quit and cancelled, adjusted both volumes, the Android frame target, reduced lightning, objective hints, button side and toggle Run. It read settings back, moved with the swapped controls and checked that Pause and Settings stopped the encounter until Resume.
- **Save and gameplay pass.** New Game wrote Software. The test drove the live encounter with scripted commands across four desks, Networks, printer unlock, Meeting Suite and escape. It read back each restart, used the end card to return to Main Menu, recreated the profile from local preferences, skipped the intro, continued at the final pair and loaded Networks and the locked Print Room. Cancel preserved progress. Start Over restored Software and kept all four locations unlocked.
- **Regression pass.** The rule suite completed at 24, 30, 60 and 120 Hz. All 20 attack cases and 620 jaw checks passed with a maximum displacement of 0.000001 units. The earlier v9 performance profile and full touch movie below belong to that build only.
- **Limits.** The isolated test uses the real PlayerPrefs serializer within one Editor process. Android process restarts, true app exit, safe area, actual frame rate, music playback, mobile speaker mix and hardware acceptance remain unverified. No soundtrack is included. Existing rain and thunder accompany the poster.

### V10 package and persistence follow-up

The Quit Game confirmation handler exited Play mode. A separate test profile set to Networks with movement buttons on the right survived the transition to Edit mode. The temporary key was then removed. The regular Editor profile was left at Software with its default options. Android maintains independent local preferences.

The initial Android build ran out of memory during IL2CPP conversion. After releasing idle Unity import workers and temporarily limiting build concurrency, MCP job `build-ca869e35f4` succeeded with 0 errors and 0 warnings. The Editor's original worker target and process environment were restored. The package is `Builds/CLOCK-OUT-Overtime-v10.apk`, 87,258,334 bytes. SHA-256 `A5F37C667F56E8C8F6510EAC425556FD4974D84F47449C6D78B5D79D5520EF72`.

Signature v2 verified and the certificate matched v9. The manifest shows `com.deadbolt.clockout`, Android version 1.0.10 (10), ARM64, landscape, API 25 minimum, target 36 and no INTERNET permission. Package data includes OvertimePrototype, Lockdown, StormGlass, ShiftInk, ShiftMenu and ShiftProfile. The v9 checksum remained unchanged. ADB still listed no devices.

## Original v9 evaluation

**24 December 2026 · Overtime v9 · Windows Unity Editor and APK inspection**
Runtime under test `b98814b0e890f85d5fbf5e2264bd7f639ffc475b` on `main`. No later application changes were present. [Readiness decision](PROTOTYPE_VALIDATION.md) · [Issue register](KNOWN_ISSUES.md)

## Test environment

- Unity MCP identified one connected project, `CLOCK OUT@2ddf4ee0d6bf3c61` at `D:/GAME DESIGN/CLOCK OUT`, Unity 6000.3.29f1, Android target. `Assets/Scenes/OvertimePrototype.unity` was clean with 25 roots and zero missing scripts. Only Overtime is enabled for builds.
- The source inventory before the audit included 20 runtime C# files, four Editor verification tools, five scenes including the graphics study and template, 38 PNGs, 11 materials and six shaders. Overtime has 88 serialized GameObjects and one authored particle system. Scene references and runtime creation supply the extra work areas, actors and controls. No project prefab files, scene prefab instances or dedicated test assemblies were found. Tests below use the project's Editor harness and additional MCP probes.
- Universal RP 17.3.0 with Renderer2D, SRP Batcher, render scale 1, MSAA 1 and HDR support. Input System 1.20.1. Physical Android results are **pending throughout**.
- Initially one WebSocket warning and zero errors. MCP briefly missed a ping around the profiling run, reconnected to the same project and returned the completed sample count. After leaving Play mode the console query returned zero errors and zero warnings.

## Gameplay

| Coverage | Action and result in the Editor |
| --- | --- |
| Rule checks | `OfficeChecks.Verify` passed at 24, 30, 60 and 120 simulated Hz. Tested quiet walking, running within hearing range, line of sight, search and return, witnessed hiding, ignored input during capture and safe concealment. |
| Engineering Software, Hardware, Networks, East Wing | Four contiguous desk crossings. Each local call singled out its Walker. Other patrols stayed independent. Each skipped crossing could cause the corresponding Walker to catch Ayaan. The east exit worked after desk four. Four calls × four lamp checks found the correct desk responding. |
| Telephone | Repeat input did not bypass the eight-second cooldown. The call lasted five seconds. Search lasted three seconds. The player could hide, call, wait for passage and leave. |
| Networks retry | Captured at x ≈ 28.58 after the checkpoint. Retry placed Ayaan at x = 23.36, camera centre 25.06, bay index 2, out of chase. The remaining two crossings and east exit still worked. In-memory checkpoint only. |
| Print Room | A fifth Walker investigated the call. A locked exit refused passage. The printer security release unlocked it and entry to the next room worked. Capture and Retry restored Print Room at x = −6.96 with the door locked. |
| Meeting Suite | Walkers six and seven passed the hidden player. Leaving early allowed the second to capture him. Retry at x = −6.96 restored both. Waiting for the pair allowed exit and final escape. |
| Virtual touch | `OfficePlaythrough` exercised all five control meshes and the real HUD. The recording finished with PASS through Engineering, printer release, the pair, escape, replay, capture and Retry. No human reaction time or phone hardware was involved. |

The touch route took **3,116** simulated frames through Engineering (51.93 s at 60 Hz). The complete recording spans 5,562 frames including the extra result and retry sequences. Separate deterministic four-rate Engineering routes took 58.17–58.88 s walking and 43.54–44.00 s with planned sprints. These times do not estimate a first playthrough.

### Leaving cover under different timings

The additional `OfficeEncounter.Tick` sweep used 24/30/60/120 Hz, waits of 0, 0.45, 1.2, 2.3, 3.8, 5.5 or 8.8 s at section entry, with or without repeating the wait before calls, and desk offsets of −0.69, 0 or +0.69 units. Each route required successful departure in each of three independently initialized sections. Exit cover at the first `SafeToLeave` indication, allow 0.55 s to stand, then vary movement. The continuous replay separately covers actual room transitions.

| Strategy | Complete routes | Reading |
| --- | ---: | --- |
| Walk | 168/168, also repeated in the comparison sweep | Reliable for these timings |
| Sprint for about 3.8 units immediately after standing | 0/168 | Capture on approach to the next desk. The cue can mislead a player into running. |
| Walk about 1.9 units first, then sprint for about 3.8 | 168/168 | The same controls work outside hearing range |

In the focused 60 Hz run the first sprint started about 2.07 units away, inside the 3.9-unit hearing radius. Ayaan was caught at x ≈ 4.16. With the walking lead the sprint began about 5.88 units away. This reproduces the sound rule. The walking distance is an example for that patrol timing, never a universal safe distance. See issue U1.

## Motion and framing

| Measured check | Result and limit |
| --- | --- |
| `RigReview` and replay | 468 turn checks including interrupted reversals, 610 Ayaan and 651 lead Walker knee samples. Planted shoes showed 0.00000 world units maximum horizontal drift at printed precision across 1,039 Ayaan and 2,691 lead Walker checks. Maximum near-floor stop shifts were 0.0056 and 0.0040 units respectively. Coverage is limited to sampled contacts and rigs. |
| Extra idle and gait probe | The breathing parameter cycled from near zero to near one over 120 idle ticks. A 100-tick walk-to-run sample at 60 Hz found no excessive yaw step, face/chest separation over one view, non-finite vertical position or degenerate scale among sampled Ayaan parts. Swing movement is excluded from the planted-foot conclusion. |
| `BiteReview.Verify` | 20/20 cases across four rates. Front, rear pursuit, opposite side, witnessed entry under the desk and the second Walker all reached capture. 620 jaw-to-shoulder anchor comparisons passed, maximum error about 0.000001 world units. Retry remained protected during the struggle. Anchor tests cannot measure visible finger contact. |
| Camera | 4:3, 16:9, 2:1, 19.5:9, 20:9 and 22:9. Six desk/room positions × standing and cover × six ratios, 72/72 checks within bounds for the phone side, route or exit, feet and sign height. Lowest sampled foot line was 16.4% above the bottom. Both head sprite bounds remained visible in 2,112 sampled projections through the five attacks, minimum edge margin 10.4%. These tests changed camera aspect. Physical cutouts, gestures, thumb coverage and touch latency remain open. |

### Visual review of live Unity frames

- **Ayaan Malik.** Nervous breathing, shoulder motion, a short frightened glance, storm flinch, bracing, walk, run and reversals are legible. He crouches into cover, brings up the phone, rises and reaches the door bar before turning into the corridor. Crouching is part of hiding. No independent free-crouch control was tested. Head and chest turn together more convincingly than a backwards profile would. Expression swaps and the cut edges at the neck and elbows can still read as separate pieces.
- **Walkers.** Patrol, incline and listening during investigation, desk reach, head scan during search, pursuit, faster closing motion, grab, shoulder bite, struggle, release and Ayaan's knee drop are distinct. Chase speed varies from 3.02 to 4.24 units/s near the player against a 3.6 sprint. Forearms overlap in the close shot. The hidden player's face can disappear briefly behind the passing patrol. No persistent camera blockage or gross inversion was observed in the reviewed poses. Fine clipping and snapping between samples remain possible.
- **Setting.** Software and East Wing share rainy city views. Glass, workbenches, test gear and racks distinguish Hardware and Networks. The printer and meeting table change the background silhouette. Detailed furniture, blue desk screens, amber calls, green exits and red emergency light create a consistent route. Repeated plants, lamps and workstations make successive crossings look alike. The skyline reads at full size and its small lights need a phone check.
- **Integration.** Rain against the windows, the gradual lightning swell, delayed reaction, wet tile, shoe ripples and animated shadow/reflection layers give the floor depth. Shadow and reflection copies follow joint motion. They approximate contact and cannot guarantee correct occlusion by every prop. Dark trousers and shoes lose contrast against the reflected floor. Fine texture edges and small signage need inspection after Android compression.

[Motion samples](References/Phase0F_Motion.png) · [Hardware pass](References/Phase0F_Hardware.png) · [Printer](References/Phase0F_Printer.png) · [Meeting Suite](References/Phase0F_Meeting.png) · [Second Walker bite](References/Phase0F_Bite.png)

These five files are unmodified Unity review outputs. The motion sheet uses review framing. The full-scene frames document what the Editor rendered. No concept art was used as evidence.

## Audio

`OfficeSound` creates 11 mono clips at 22,050 Hz. Runtime clip memory totalled **1,373,956 B**. The separate Editor mix capture used `AudioRenderer` at 48 kHz stereo with 30 intervals/s. We inspected levels, the source state and selected listening excerpts. A value of 1.0 is digital full scale.

| Sequence | Intervals | Seconds | Peak absolute sample | Median interval RMS |
| --- | ---: | ---: | ---: | ---: |
| Idle ambience | 120 | 4.0 | 0.319767 | 0.025993 |
| Print Room through departure | 447 | 14.9 | 0.503295 | 0.029959 |
| Rush through capture | 87 | 2.9 | 0.444509 | 0.028269 |

- No sample reached full scale in 21.8 s. The ring source was active for 151 intervals (about 5.03 s including boundary sampling). Double ring, steady rain, distant rumble, soft foot taps and scuffs, latch, rush, contact, jaw impact and knee thump were distinguishable to varying degrees. The first thunder follows the 1.14 s flash onset by 1.36 s. The attack movie also contains AAC audio.
- **Missing.** Ayaan has a visual breathing cycle and a pulse layer. No breathing clip or dedicated printer-release confirmation was found. There is a departure latch. Rain carries most of the ambience.
- **Listening judgment.** The taps, Walker scuff and latch are quiet against rain. The rush and impacts sound synthetic and reuse one effect per event. Balance still needs speaker and headphone review. Clip peaks cannot establish perceived loudness.
- **Possible transitions.** The six-second rain loop ends about 0.175 sample amplitude away from its start. The ring stops directly at timeout or capture, the pulse gain drops to zero at the result and the ring pan is fixed at −0.55. These are reasons to test transitions and stereo placement. An audible click or device imbalance has not been established.

## Performance • Editor only

Windows, Core i7-10750H, 16 GB RAM, GTX 1660 Ti, Direct3D 12, Ultra, VSync 1, 1920 × 840 Game view. An uninterrupted run of `PrototypeAudit.Profile` reloaded the single scene in Play mode, prepared each scenario, excluded 36 warm-up frames and retained 156 end-of-frame intervals per scenario. No video or mix recording ran during sampling. Each update simulated 1/60 s independently of elapsed wall time. A pilot overlapping MCP activity had a large stall and was excluded from steady-state measurements. The last run completed all 1,092 samples.

Times below are milliseconds, median / nearest-rank p95. Draw counts show median / maximum. SetPass, lights and particles are maxima. GPU parentheses give usable sample counts.

| Scenario | Wall | Advance | Draws | SetPass | Lights | Particles | GPU |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Software | 33.31 / 34.53 | 0.225 / 0.360 | 124 / 125 | 31 | 16 | 541 | 4.46 / 12.01 (143) |
| Hardware | 33.34 / 34.45 | 0.294 / 0.564 | 114 / 115 | 25 | 16 | 536 | 10.14 / 10.22 (139) |
| Print | 33.32 / 34.97 | 0.245 / 0.465 | 105 / 106 | 30 | 7 | 0 | 9.76 / 9.83 (142) |
| Pair | 33.33 / 34.51 | 0.296 / 0.461 | 149 / 150 | 30 | 7 | 0 | 10.41 / 10.51 (142) |
| Cooldown | 33.34 / 34.54 | 0.206 / 0.319 | 122 / 124 | 31 | 15 | 562 | 4.45 / 12.05 (141) |
| Scroll | 33.28 / 34.28 | 0.197 / 0.311 | 134 / 137 | 29 | 15 | 563 | 4.40 / 12.07 (147) |
| Capture | 33.28 / 34.54 | 0.212 / 0.469 | 107 / 139 | 30 | 15 | 564 | 4.31 / 11.89 (145) |
| ALL | 33.32 / 34.51 | 0.260 / 0.435 | 123 / 150 | 31 | 16 | 564 | 9.70 / 11.99 (999) |

- **CPU.** Median / p95 `ProfilerRecorder` Main Thread 33.31 / 34.68 ms and CPU Total Frame Time 33.32 / 34.71 ms include Editor work and synchronization. Wall time peaked at 44.48 ms. The stopwatch around `Overtime.Advance` peaked at 6.615 ms once during Capture, with a 0.435 ms p95 overall. This covers the manually advanced gameplay path. Input collection, rendering, frame waits and other engine work sit outside it. These data do not establish a persistent script bottleneck.
- **GPU and submissions.** 93 zero GPU readings were excluded as unavailable. Counters can lag the displayed frame. UnityStats peaked at 150 draws, 150 batches, 31 SetPass calls and 48,701 triangles. The Meeting Suite pair drove the highest submission count. Each active 12-part rig also updates shadow and reflection copies. Extra distant rigs can sleep while AI continues. The Engineering effects reached 16 enabled 2D lights and 564 particles. Counts include components outside the camera. Their individual GPU costs and transparent overdraw remain unisolated. A device frame capture should guide batching and lighting changes.
- **Memory.** Editor Texture Memory held at 436,898,740 B (416.7 MiB). A separate dependency query found 26 unique scene PNGs, summing to 299,837,856 B (285.9 MiB) via `Profiler.GetRuntimeMemorySizeLong`. These scopes overlap. The four Ayaan, Walker, turn and departure sheets cost about 17.23 MB each here, three environment sheets about 16.84 MB each and the 1954 × 805 exit sign about 12.85 MB. Automatic Android formats include ETC2 and ASTC. Check actual residency and quality on hardware before reducing source detail. Editor Audio Used Memory peaked at 3,023,398 B including engine overhead.
- **Allocations.** Whole-Editor GC allocation was 9,837 B median, 9,985 B p95 and 35,483 B peak per frame including measurement overhead. Mono's per-thread byte API failed a positive control. The replacement `GC.Alloc` recorder detected a known allocation and counted main-thread events strictly around `Advance`. The cooldown window returned exactly two events on every one of 156 updates, consistent with the timer string in `OfficeHud`. The steady-state median was zero for every other scenario. Event counts do not measure bytes or prove a specific call stack.
- **Loading.** A single warm scene reload reached the callback at 593.7 ms and the end of the first frame at 606.5 ms. The APK cold launch, sustained frame pacing, memory pressure and thermal behavior remain unknown. The 60 Hz simulation and movie timebase are independent of device throughput.

## Android artifact and device status

| Check | Evidence |
| --- | --- |
| Preserved artifact | `Builds/CLOCK-OUT-Overtime-v9.apk`, 84,278,644 B (84.3 MB), SHA-256 `7AE33111E21E8DCD10FF114636E861BF5B4F4FD6E0DF81205B1641AA74E67A73` |
| Build evidence | Unity's latest BuildReport matched the v9 output path, Android, Succeeded, 0 errors and 0 warnings. The historical MCP job was no longer cached. The report and package were checked directly. Runtime, scene and build settings remain at the tested revision. |
| Identity | DEADBOLT / CLOCK OUT, `com.deadbolt.clockout`, versionName 1.0, versionCode 1. The filename identifies prototype iteration v9. IL2CPP, ARM64, minimum API 25, target API 36, landscape. |
| Integrity and contents | `apksigner verify` passed v2 signing with a debug certificate. Manifest and archive checks confirmed the launch activity, landscape orientation, ARM64, a single built level and the v9 actor/attack content. This is a local test APK. |
| Offline and controls | Manifest lacks INTERNET permission. Static inspection found a local prototype route. HUD fits anchors to `Screen.safeArea` and the replay exercised touch input. Cold start in airplane mode, cutout fit, simultaneous physical touches and end-to-end offline play still require Android. |
| Device | `adb devices -l` listed no devices and ADB mDNS discovery found no service. No installation or device sampling was possible. No prior v6 observations have been counted towards v9. [Remaining device work](PROTOTYPE_VALIDATION.md) |

## Reproduction and local evidence

Use the Overtime scene. Run **CLOCK OUT → Check office rules**. For the other menu actions use separate fresh Play sessions, wait for completion and inspect the console before and after stopping. Never overlap a replay, audio capture or profiling run. The audit actions temporarily drive the live encounter and reset the Play session to Engineering. They write only disposable local output under `Library/OvertimeAudit`. Repeating them replaces those local measurements.

| Menu under CLOCK OUT | Recorded output on this workstation |
| --- | --- |
| Record touch playthrough | `Builds/Overtime-20261224-132300.mp4`, 1920 × 840 H.264, 5,562 frames at 60 Hz, 92.70 s, silent. Additional stills in `Library/ArtReview`. |
| Check Walker attacks, then separately Record Walker attacks | `Builds/Bite-20261224-132751.mp4`, 1920 × 840 H.264, 626 frames, 10.43 s, 48 kHz AAC. |
| Audit → Capture audio | `mix.wav` and `mix.csv`. Requires stereo output. |
| Audit → Profile prototype | `profile.csv`. Leave the Editor uninterrupted until `ClockOut.Editor.PrototypeAudit.Result` indicates completion. |

The timing, midpoint, lamp, gait and aspect probes supplement these menu runs. Their sampled conditions and results are recorded above. The videos, APK, CSV and WAV remain local. The five linked Unity stills are under version control.
