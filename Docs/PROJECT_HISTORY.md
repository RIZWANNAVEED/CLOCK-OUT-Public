# CLOCK OUT — archived project history

**[v29](PROJECT_STATUS.md)**

After v28 the opening poses, pursuit, final threshold, car access and booth search changed. v29 also revises booth perspective and the opening, weather and elevator mix.

This file preserves the development notes through the lobby sofa fix. Dates, next steps and build claims below describe earlier snapshots. Start with [the current handoff](PROJECT_STATUS.md).

## Lobby sofa correction after v13

Ayaan stays behind the sofas during normal movement and crouching. The trolley sits farther back. Hold DOWN for quiet movement and concealment behind the backrests. The installed v13 package does not include this Editor change.

## v13 • Level 04 elevator

[Route, script list and 22 Play Mode frames](ELEVATOR_ESCAPE.md). Seven checkpoint slots include lobby entry, staircase landing and restored call circuit. Level 05 remains unimplemented. See TEST_REPORT and KNOWN_ISSUES for evidence and limitations.

## Lobby Escape • Editor only

Power Failure leads to Lobby Escape in checkpoint slot 5. The lobby completes at the main door. No Level 05 changes or APK. See [Play Mode evidence](TEST_REPORT.md).

## Power Failure • Editor only

Level 03 uses checkpoint 4 and extends the old 14.36-unit entrance-to-door route to 20.16 units. See [security doors](SECURITY_DOORS.md). Blind Spot now accepts manual inspections without proximity cues. No APK created. The v12 package remains unchanged.

## Post-v12 opening polish • Unity Editor

Revised Ayaan's scale and upper-body poses, swapped the duplicate departing employee for a farewell shot, corrected work lighting and phone history, and staged the first call from cover. See [seated](References/Polish_Ten.png), [walk](References/Polish_Walk.png), [farewell](References/Polish_Departure.png), [sleep](References/Polish_Sleep.png), [phone](References/Polish_Missed.png) and [first call](References/Polish_Thought9.png). The v12 APK is unchanged.

## V12 · Overtime and Blind Spot

The latest local build is `Builds/CLOCK-OUT-Overtime-v12.apk`, 146,032,703 bytes, version 1.0.12, code 12. Main started at `012855f`. The [door expansion](SECURITY_DOORS.md) now gates the Engineering and records exits. It retains the morning, hidden start, Networks checkpoint and Meeting Suite. [Tests](TEST_REPORT.md) passed in Play Mode. APK signature and manifest checks passed. No device was connected. Hold further APKs until requested. Phase 0F remains open for physical review. Earlier build notes below are historical.

## Latest verified state

The three-section Overtime stage runs in `Assets/Scenes/OvertimePrototype.unity`. The Android scene list enables only this scene. The earlier `GraphicsPrototype` remains available for art reviews. The developer tested v6 on a phone. Phase 0F remains open for device review and acceptance.

### V11 · The Overtime and outbreak · 2026-12-24

- Unity 6000.3.29f1, main, safe pre-implementation checkpoint `e8edc2a`. The local v11 commit contains this update. The [opening notes](OPENING_SEQUENCE.md) describe the implementation and link seven Editor captures.
- New Game now continues from The Promise through a calm playable morning, the visit to the left-hand boss’s office, the promise to Ayaan’s family, 99 seconds of time passage and outbreak, and live play hidden at the Software desk. Continue and Load Game still bypass the opening.
- The [test report](TEST_REPORT.md) covers the 16-stage review, 53 touch checks, office rules, attacks, restart, signature and manifest. The [known issues](KNOWN_ISSUES.md) distinguish remaining animation and continuity work from tested progression.
- The requested package is `Builds/CLOCK-OUT-Overtime-v11.apk` (1.0.11, code 11, 143,101,631 bytes). V9 and v10 remain intact. No physical Android device was connected. Further packaging is on hold until requested. Phase 0F remains open.

### Historical state · The Promise before v11 · 2026-12-24

- Before the outbreak extension the latest APK was v10 (1.0.10, code 10, baseline `350cc64`). The cinematic was then in the working project only.
- New Game opens Scene 01 at 9:30 AM. The [family portrait](References/Promise_Family.png), phone exchange and [smile](References/Promise_Promise.png) play before the existing night stage. Tap to pause and reveal Resume and Skip. Continue and Load Game bypass the story.
- The local recording is `Builds/The-Promise-20261224-151057.mp4`. [Editor checks](TEST_REPORT.md) covered 42 seconds, all 15 beats, the transition into Engineering Software, 48 virtual touch checks, office rules and Walker attacks. Story playback and audio on a phone remain untested.

### V10 opening and menu · 2026-12-24

- [Opening poster](References/Overtime_Poster_v10.png), [lightning](References/Overtime_Lightning_v10.png), [menu](References/Overtime_Menu_v10.png) and [Load Game](References/Overtime_Load_v10.png) are Unity captures. The recording `Builds/Opening-20261224-141530.mp4` shows the transition with game audio.
- New Game, Continue, Load Game, Settings, Quit Game and pause work in the Editor. Continue needs a saved run. Local checkpoints are Software, Networks, Print Room and Meeting Suite. Starting over retains unlocked locations. Settings cover music, effects, the Android frame target, flash reduction, hints, control layout and Run mode. No music track is bundled. The poster uses the existing rain and thunder.
- The [test report](TEST_REPORT.md) covers 42 virtual-touch checks, a scripted escape and regression checks. The physical Android install, settings persistence after process exit, actual touch response, thermal behavior, sound and visual acceptance remain open.
- `Builds/CLOCK-OUT-Overtime-v10.apk` is 87,258,334 bytes, Android 1.0.10 code 10. SHA-256 `A5F37C667F56E8C8F6510EAC425556FD4974D84F47449C6D78B5D79D5520EF72`. Unity MCP build `build-ca869e35f4` succeeded with zero errors and warnings. The v9 APK is preserved with its original hash. No campaign production phase has started.

### Original v9 Phase 0F evaluation · 2026-12-24

**Open. Phase 1 has not started.** The verified playable revision is `b98814b0e890f85d5fbf5e2264bd7f639ffc475b` on `main`. The v9 APK and playable content are unchanged. The follow-up audit adds only Editor measurement tools, documentation and live review stills.

- [Prototype decision](PROTOTYPE_VALIDATION.md) covers acceptance and the device checklist. ADB found no phone. Installation, offline launch, touch latency, sound, sustained performance, memory, heat and an uncoached run are pending.
- [Test report](TEST_REPORT.md) records the new virtual-touch replay, all seven Walkers, four crossings, locks, retries, 20 attack cases, camera tests, 21.8 seconds of stereo mix and 1,092 Editor performance samples. The Editor wall interval was 33.32 ms median and 34.51 ms p95. No Android FPS has been measured.
- [Known issues](KNOWN_ISSUES.md) records the premature sense of safety when sprinting, absent breathing audio, mix balance, repeated furniture, character layering and cooldown allocations. No P0 or P1 was reproduced in the Editor. The next step is v9 phone validation.

### Walker capture in v9 · 2026-12-24

- Both Walker designs rush at 3.02 world units per second on sight and accelerate to 4.24 at close range. Ayaan sprints at 3.6. The primary attacker grabs his arm, bites his shoulder, pulls and releases as he sinks. The camera moves in and the original fade now starts 1.64 seconds after standing contact. A witnessed grab under the desk adds up to 0.37 seconds. Safe hiding and Retry checkpoints remain in place.
- [Front](References/Overtime_BiteFront_v9.png), [rear](References/Overtime_BiteRear_v9.png) and [second Walker](References/Overtime_BitePair_v9.png) are live Unity frames. `Builds/Bite-20261223-163204.mp4` is the short Editor demonstration of all three attacks, 626 frames at 60 fps, 1920 × 840, 10.43 seconds, H.264 and 48 kHz stereo AAC. The corrected recording discards queued setup footsteps and had a peak of 0.467. The game animates the rigs in place. No movie needs to load during play.
- The Play mode attack check passed 20 cases across 24, 30, 60 and 120 simulated Hz. It verified a head-on grab, pursuit, witnessed cover, the opposite side and the second Walker. All 620 comparisons between the jaw and shoulder anchors passed. The camera kept both head sprites visible in 2,112 samples at six landscape ratios. The 72 existing desk and room framing checks also passed.
- The full virtual-touch replay `Builds/Overtime-20261223-163234.mp4` passed the four Engineering distractions, Print Room release, Meeting Suite pair, escape, replay, capture and Retry. This silent video runs 92.70 seconds. It checked 468 turns, 1,039 Ayaan and 2,691 lead Walker planted-foot samples with drift below 0.00001 world units. Separate capture tests confirmed the Networks midpoint and both later room resets. The scene was clean with Renderer2D and no missing scripts.
- Unity MCP job `build-7e24b45a48` built `Builds/CLOCK-OUT-Overtime-v9.apk` with zero errors and warnings. File size 84,278,644 bytes. SHA-256 `7AE33111E21E8DCD10FF114636E861BF5B4F4FD6E0DF81205B1641AA74E67A73`. Signature verification and package inspection passed. The build includes six new expressions, the paired animation, jaw cue and a single Overtime scene. It retains the v8 debug certificate, package ID, Android version 1.0, code 1, landscape, ARM64, minimum API 25, target 36 and no Internet permission. The v8 file kept its checksum. MCP recovered after a connection warning. The final console contained no errors or warnings.
- V9 phone performance, sound balance and chase difficulty still need device review. Sprite expressions change discretely and the bite uses a non-graphic shoulder contact. Physical device testing remains deferred.

### Engineering expansion in v8 · 2026-12-23

- Engineering runs from [Software](References/Overtime_Bay1_v8.png) through [Hardware](References/Overtime_Bay2_v8.png), [Networks](References/Overtime_Bay3_v8.png) and the [East Wing](References/Overtime_Bay4_v8.png) in a single camera move. The exit moved from x = 6.95 to 48.17. The existing Print Room and Meeting Suite follow. The four patrols remain active off screen. The desks use the same hide and call interaction with local phone targets. The Walkers reuse two designs.
- The final Unity input replay `Builds/Overtime-20261223-152604.mp4` reached the end of Engineering in 3,116 frames (51.93 seconds). It passed the printer release, final pair, escape, Play Again, capture and Retry. The recording is silent H.264, 1920 × 840 at 60 fps, 5,576 frames and 92.93 seconds including resets. It checked 468 sprint turns, 1,091 Ayaan and 2,717 lead Walker planted-foot samples with drift below 0.00001 world units.
- Office checks passed at 24, 30, 60 and 120 simulated Hz. Skipping each lure in turn led to capture. Scripted routes through Engineering took 58.17–58.88 seconds walking or 43.54–44.00 seconds with sprints. A first playthrough may take longer. A separate Play mode test forced capture in Networks, retried at x = 23.36, then passed the final two desks. Both later rooms retained their own retries. Quitting clears checkpoints.
- The first framing test clipped the right edge of the exit sign in five cases. After adjusting the camera, all 72 checks passed across six landscape ratios, standing and in cover. All 16 desk light checks passed. Only the called lamp pulsed. The Unity scene used UniversalRP with Renderer2D and had no missing scripts.
- Android job `build-d7f0934634` produced `Builds/CLOCK-OUT-Overtime-v8.apk` with zero errors and warnings. File size 83,640,041 bytes. SHA-256 `3843C14B9FF40EF67C465A1908881E711F14A9867DEFE04B834861CA30C09325`. Package inspection confirmed the single Overtime scene, EngineeringFloor, both new backgrounds, ARM64, landscape, minimum API 25, target 36 and no Internet permission. The debug signature verified. Package `com.deadbolt.clockout` retains v7's signing certificate, Android version 1.0 and version code 1. The local v7 APK from `4712531` kept its checksum. APKs and videos remain local.
- Physical v8 input, frame pacing, readability and difficulty remain unverified. This is still the Overtime prototype. No other campaign level or permanent save was added.

### Overtime visual and gameplay pass 7 · 2026-12-23

- The developer tested v6 on a phone and reported a sparse office, excessive head rotation, too few zombies and a short stage. V7 adds [furnished Engineering](References/Overtime_Engineering_v7.png), [a print-room release](References/Overtime_Print_v7.png) and [two active Walkers in the meeting suite](References/Overtime_Pair_v7.png). The encounter is one stage in one Unity scene. The older GDD's one-active-zombie limit is superseded here. Retry keeps the current section in memory and Play Again returns to Engineering.
- Android build `build-dab410cf30` produced `Builds/CLOCK-OUT-Overtime-v7.apk` with zero errors and warnings. File size 79,720,697 bytes. SHA-256 `003EA12D1EB56A27825680EE17A3790C9B278528C413DDE73CC232C4EBBC982D`. Android tooling verified the debug signature, landscape orientation, ARM64, API 25 minimum, target 36 and no Internet permission. It retains the package ID and version of v6. The v6 file from commit `c06981b` kept the same hash.
- The final virtual-touch replay `Builds/Overtime-20261223-150335.mp4` passed both room transitions, the printer release, the two-Walker lure, escape, Play Again, capture and Retry. It is a silent 1920 × 840 H.264 video, 3,484 frames at 60 fps, 58.07 seconds including retries. The previous v6 replay lasted 22.9 seconds. Neither measurement predicts a first playthrough.
- The replay checked 468 sprint turns and found less than 0.00001 world units of horizontal drift in consecutive planted samples (706 for Ayaan and 1,594 for the first Walker). A separate test of 1,872 idle, walking, running and reversing poses found no fully reversed face or difference greater than one view between face and chest. The checks ran at 24, 30, 60 and 120 simulated Hz.
- Office checks at each rate confirmed that the locked print-room exit blocks passage, both extra sections are solvable and the second Walker catches Ayaan if he leaves too early. Tests in the running scene confirmed both later sections retry locally. All 36 framing checks passed across six ratios. A temporary test command using SendMessage caused six method errors by addressing both components on the same object. The tests were rerun with direct invocation. The final console was clean. The editor scene had no missing scripts.
- V7 device input, readability, perceived motion, difficulty, audio and frame pacing still need review. The three sections reuse the core lane and phone lure. The head still changes between drawn views. No later campaign level, permanent save or online feature was added.

### Overtime visual pass 6 · 2026-12-23

- Android MCP job `build-a2cfd5fabb` built `Builds/CLOCK-OUT-Overtime-v6.apk` with zero errors and warnings. File size 68,819,496 bytes. SHA-256 `11FB6F532704CA94AC80DC462CDF7E5937D0A4B2501418AC3BC977D05E06ABB6`. The v5 build at commit `a7a1311` retains its previous checksum. Both use the same Android package and debug certificate, so they install as versions of the same app. APKs and replay videos remain local.
- Android tools verified the v2 signature, landscape orientation, ARM64, API 25 minimum, target 36 and absence of Internet permission. The only scene is OvertimePrototype. Both new shaders, the glass and floor props and the character motion components were present in the package.
- [Unity gameplay frame](References/Overtime_Brace_v6.png) and [animation studies](VISUAL_DESIGN.md#overtime-visual-pass-6). The final silent Unity touch replay `Builds/Overtime-20261223-143659.mp4` is H.264, 1920 × 840, 1,374 frames over 22.9 seconds at 60 fps. Escape, retry, capture and retry passed, including the Walker's phone response, Ayaan's startle and held breath, both actors' ripples, touch controls and camera resets. The final scene contains two new props. Temporary preview joints were removed before the last replay and build.
- During the replay, maximum horizontal drift in successive planted samples was under 0.00001 world units (236 Ayaan and 606 Walker checks). Near-floor stop shifts were 0.0036 and 0.0039 respectively. In a separate 60 Hz sweep varying the stop frame, Ayaan's maximum near-floor shift was 0.00889, close to 0.00867 in v5.
- At 60 simulated Hz, alternating between walking and running every quarter second reduced the peak frame-to-frame vertical movement of Ayaan's head from 0.137 in v5 to 0.014 world units. The maximum wrist rotation per frame in the Walker's three-second patrol sample fell from 19.6° to 3.3°. Fixing the mid-turn ankle swap reduced Ayaan's peak one-frame shoe travel in a sprint reversal from 0.740 to 0.162 within this pass. These measurements apply to those sequences.
- Rules, both outcomes, 468 sprint reversals including interrupted turns, and 186 stop and restart combinations passed across 24, 30, 60 and 120 simulated Hz. All 12 framing checks passed across six landscape ratios. The Editor uses UniversalRP with Renderer2D. No missing scripts, console warnings or errors remained.
- Phase 0F still requires device assessment of graphics, motion, frame pacing, input, audio and first-time play. The user deferred phone testing. No new level or change in detection, escape or difficulty rules was made.

### Overtime visual pass 5 · 2026-12-23

- Unity MCP job `build-f7c4ef79ba` built `Builds/CLOCK-OUT-Overtime-v5.apk` with zero errors and warnings. File size 67,543,128 bytes. SHA-256 `83FAF6947F4A5CEAF30E97D4242073773A7B4D79609211B279E204CBB2AB9495`. The v4 build from commit `d4bdada` retained its checksum. Git tracks the source, assets and review captures. APKs and replay files remain local in the ignored Builds folder.
- Android tooling verified the same debug certificate and v2 signature scheme as v4. Package `com.deadbolt.clockout` 1.0 (1), ARM64, landscape, minimum API 25, target 36, no Internet permission. The single-scene APK contains the new cloud and cable textures, both storm material variants, stopping logic and fear reactions. The two builds share the same application ID.
- The final Unity touch replay `Builds/Overtime-20261223-140756.mp4` passed both outcomes and retries, including the storm, delayed startle, phone, held breath, recovery and camera checks. The v4 and v5 captures are silent H.264, 1,374 frames at 60 fps, 1920 × 840, 22.9 seconds each. See [storm](References/Overtime_Storm_v5.png), [close pass](References/Overtime_Brace_v5.png) and [crouch study](References/Overtime_Hiding_v5.png).
- The replay measured under 0.00001 world units of horizontal motion in consecutive planted-foot samples (265 Ayaan, 756 Walker). Maximum near-floor horizontal motion during stops was 0.0056 and 0.0010 respectively. A separate stop sweep at 60 simulated Hz reduced Ayaan's worst single-frame horizontal movement near the floor from 0.09800 to 0.00867 world units. This sweep varied the stop frame during walking and running and sampled heels below 0.117 units above the floor. It includes some heel roll.
- Office rules and both outcomes passed at 24, 30, 60 and 120 simulated Hz. The restart sweep tested 186 combinations of input delay and direction across those four rates. No invalid positions, abrupt yaw changes or drift after settling were detected. Framing passed 12 checks in and out of cover at six landscape ratios. An early tile shader compile error was fixed and the replay now checks the active shader. The final Unity console had no errors or warnings.
- Outstanding Phase 0F checks include physical Android performance, texture fallback on devices without ASTC support, touch usability, local sound balance and the player's assessment of motion, mood and challenge. Device testing remains deferred. No full-game levels have started.

### Overtime visual pass 4 · 2026-12-23

- Android build `build-0796f820da` succeeded with zero warnings and errors. Local file `Builds/CLOCK-OUT-Overtime-v4.apk` is 66,922,202 bytes. SHA-256 `C5C090003D46E1729E7F369FDC1AE150509FCED3F0FF9EBA2AFFE2A2EB508B8C`. The v3 hash was unchanged.
- APK verification passed for the v2 signature scheme with the Android debug certificate. Package `com.deadbolt.clockout` 1.0 (1), landscape, ARM64, API 25 through target 36, no Internet permission. Only OvertimePrototype is included. Checked the packaged turn sheets, rear views, corridor, door panel and runtime code. The local filename distinguishes versions.
- The Unity Editor replay `Builds/Overtime-20261223-134910.mp4` passed hiding, the call, escape, retry, capture and retry in 1,374 frames at 60 fps. Both camera resets passed. Measured horizontal shift was below 0.00001 world units across 265 Ayaan and 756 Walker consecutive planted-foot comparisons. The replay also checks yaw steps, torso angles, fear and the threshold crossing. See [turn study](References/Overtime_Turns_v4.png), [departure](References/Overtime_Departure_v4.png) and [recoil](References/Overtime_Recoil_v4.png).
- Office rules passed at 24, 30, 60 and 120 simulated Hz. An earlier replay timed out with the Game view unfocused. The successful replay used temporary background input routing, restored after testing. The scene was left clean. Editor timings and debug signing are for local validation. Device testing and Phase 0F approval remain pending.

### Overtime visual pass 3 · 2026-12-23

Local commit `d6d0951` adds the runtime character rigs, frightened reactions, foot placement, ceiling lights and heartbeat. The Android player requests 60 fps. The Editor keeps static preview sprites until Play mode.

- Unity MCP build `build-ae29ba2d8d` succeeded with zero errors and warnings. `Builds/CLOCK-OUT-Overtime-v3.apk` is 61,893,358 bytes. SHA-256 `36663B945FC43E3188B1702CF027EA8DEC3C9F7DC55B6F759DA6D6E6603E1C33`.
- Android tools confirmed the same debug signing certificate, v2 signature scheme, ARM64, landscape, minimum API 25, target API 36 and no Internet permission. The v3 filename distinguishes the build. The package remains `com.deadbolt.clockout` 1.0 (1). The APK contains both rig atlases, all five head angles, the lighting assets and the runtime rig code. Editor tests are excluded. The v2 file's hash is unchanged.
- The 1920 × 840 virtual touch replay passed hiding, the call, escape, retry, pursuit, capture and retry. The silent file `Builds/Overtime-20261223-023105.mp4` contains 1,304 frames at 60 fps (21.73 seconds). See [pursuit](References/Overtime_Chase_v3.png), [the call](References/Overtime_Ringing_v3.png) and [motion samples](References/Overtime_Motion_v3.png).
- Early tests found 0.0403 world units of foot movement at a speed change and an outstretched hand that crossed the floor. The rig now keeps the contact point until toe-off. The final replay measured less than 0.00001 world units of horizontal shift between frames in 280 Ayaan and 791 Walker planted-foot comparisons. The test excludes heel and toe rolls. These measurements cannot establish subjective smoothness.
- The encounter rules passed at 24, 30, 60 and 120 simulated Hz. Separate Play mode checks at each rate confirmed both outcomes, five head views, stationary planted feet and positive hand clearance during cover using the visible sprite outlines. Framing passed at six simulated ratios both standing and hiding. Unity reported zero console errors after stopping. The pulse source played in Unity. Audio balance remains unreviewed.
- Inspect layer seams at extreme bends and the switch in facing direction during reversals. Actual phone performance, heat, perceived movement, the muted first playthrough and visual approval are pending. Full production remains gated by Phase 0F.

### Overtime visual pass 2 · 2026-12-23

Local commit `ff13a0c` contains the playable graphics and animation changes. Unity MCP job `build-fb49d1a933` built `Builds/CLOCK-OUT-Overtime-v2.apk` in 116.6 seconds with zero build errors and zero warnings. The earlier APK was kept and its hash rechecked.

- APK size 58,746,694 bytes. SHA-256 `DD431EE42C6FD1499D9E5573A4527EFF43957A570F8F97E03B36C5EAF76DAFFC`.
- Android tools verified v2 signing with the same local debug certificate, landscape orientation, ARM64, API 25 minimum, API 36 target and no Internet permission. The v2 suffix identifies the file. Android package identity remains `com.deadbolt.clockout` 1.0 (1).
- The APK contains OvertimePrototype, all 56 pose names, both new prop textures, three custom shaders and the runtime components. Editor checks and recording code are excluded.
- The final 1920 × 840 virtual touch replay exercised the phone lure, escape, retry, pursuit, capture and retry. All 56 unique poses appeared. The silent local video `Builds/Overtime-20261223-020515.mp4` has 656 frames at 30 fps (21.87 seconds). See the [call](References/Overtime_Ringing_v2.png), [pursuit](References/Overtime_Chase_v2.png) and [pose sheet](References/Overtime_Motion_v2.png).
- An earlier replay accepted touches with invisible arrows. Adding a CanvasRenderer fixed this. The replay now checks the five control meshes, and the final Game view shows the arrows and call timer. The camera kept the desk phone, exit sign and character feet visible at six simulated aspect ratios from 4:3 to 22:9 both standing and hiding.
- Encounter checks passed at 24, 30, 60 and 120 Hz. In a separate Play mode test each of four gaits displayed eight frames and produced four contacts over two cycles at each rate. Reflections and cast shadows matched the actors' frames and facing. The Editor returned to a saved scene with zero console errors.
- The eight sprite sequences have discrete transitions. Phone testing is deferred. Android shader appearance, movement smoothness, frame pacing, thumb reach, muted first-time play and subjective quality remain unverified. Keep the prototype gate open until those are reviewed.

## Earlier playable build history

### First playable Android build on 2026-12-23

Local commits `a395557` and `2838ca8` contain the original motion assets and playable scene. The first packaging run included Unity's Internet permission. The project disables player analytics and removes that permission in the Android launcher manifest. Unity MCP job `build-b8838c1343` produced `Builds/CLOCK-OUT-Overtime.apk` with zero errors and zero warnings.

- Size 53,377,856 bytes. SHA-256 `1EBC2733AF0C0D20EF22F6C855F4C0535828C5A18E6D08238462DD3CEF5A0553`.
- The Android tools verified a valid v2 signature using the same local debug certificate as the visual build. The final package identifies itself as CLOCK OUT, `com.deadbolt.clockout` 1.0 (1), landscape, ARM64, minimum API 25 and target API 36. The packaged manifest omits Internet access.
- The APK contains the OvertimePrototype scene and runtime encounter, motion, HUD and sound code. The Editor test classes are excluded. No connected device appeared in ADB. Installation, frame pacing and a first-time muted playthrough remain open.

### Unity validation on 2026-12-23

- The office rules passed at simulated 24, 30, 60 and 120 Hz. Checks covered spawn safety, context actions, ring duration, cooldown, search and return, noise, witnessed entry into cover and a complete escape.
- A virtual touchscreen drove the Unity Game view at 1920 × 840. It walked to the desk, hid, called the phone, waited, left cover, ran to the exit, escaped and retried. A second attempt ran directly at the Walker, got caught and retried. The replay observed 31 distinct poses. The final silent local capture is `Builds/Overtime-20261223-013409.mp4` with 507 frames at 30 fps. Its timing records scripted inputs and does not predict a new player's completion time.
- Fixed the Walker freezing mid-step, removed the forced slide to the desk centre and moved Run to the right for simultaneous two-thumb input. The Editor previously lost the HUD on script reload. A forced reload after the fix left one canvas and three audio sources. The replay passed again and Unity reported zero console errors after stopping.
- Static idle poses, finite frame counts, simplified perception and synthesized sound remain prototype compromises. A fresh player's ability to finish on a muted phone, physical touch response, sound quality and device performance have yet to be measured. Keep full production behind the 0F acceptance gate.

## Foundation and asset history

- Phase 0A completed at local commit `66612b5` on `main`; it cleared SampleScene's dirty flag, created `GraphicsPrototype`, configured project identity, landscape Android orientation and URP, and left the working tree clean.
- Unity 6000.3.29f1 connects through Unity MCP to `D:/GAME DESIGN/CLOCK OUT`.
- Phase 0B has a validated prototype asset set: realistic office plate, open desk, chair, cabinets, Ayaan idle/crouch stills, Walker idle still, skyline and clear window frame. `GraphicsPrototype` holds a saved static art review layout. These are prototype assets, not final visual approval. Both characters remain still poses; no gameplay or animation is implemented.
- The user supplied the original CLOCK OUT office concept image in this conversation. It is preserved at `Docs/References/CLOCK_OUT_Concept_Office.png` as visual direction only. The older three game comparison archive remains unavailable. The GDD workbook and presentation PDF were read locally.
- A second Unity art review capture, `Docs/References/GraphicsPrototype_HidingArtReview_2026-12-22.png`, shows `Office_Workstation_Open_v2.png` with a transparent under-desk opening and `Ayaan_Crouch_Candidate_v1.png` staged behind it. This verifies visibility and sprite layering in the rendered scene. It is static art, not a working hiding interaction. The scene intentionally contains both standing and crouched Ayaan art candidates for comparison.
- Two more transparent office props, `Assets/Art/Props/Office_Chair_v1.png` and `Assets/Art/Props/Filing_Cabinets_v1.png`, were imported and staged in `GraphicsPrototype`. The actual Unity capture `Docs/References/GraphicsPrototype_PropsReview_2026-12-22.png` shows their scale and placement. These are generated candidate assets, not final game props.
- `Assets/Art/Environments/Lahore_Skyline_v1.png` and `Assets/Art/Environments/Rain_Window_Overlay_Candidate_v1.png` were generated and imported. The skyline is a standalone opaque 2172 × 724 plate. The window overlay has transparent panes but visible edge and glass artifacts, so it remains a candidate outside the review scene. Unity reported zero import errors.
- `Assets/Art/Environments/Office_Interior_WindowCutout_Candidate_v1.png` was generated to expose the city as a separate depth layer. A Unity composite with the skyline was tested, but the window panes appeared too pale and obscured the skyline. The test failed visual review; `GraphicsPrototype` was restored to the original stronger opaque office plate and saved clean. The cutout remains an unused candidate.
- `Assets/Art/Environments/Window_Frames_Clear_v2.png` was generated with genuinely transparent pane openings. It was combined with `Lahore_Skyline_v1.png` in the saved `LayerCompositionTest` scene. The actual Unity capture `Docs/References/LayerCompositionTest_2026-12-22.png` shows the city clearly through the frame. This pair passes the asset layering check. The active scene was returned to `GraphicsPrototype`.

## Sources

- `D:/GAME DESIGN/DEADBOLT_CLOCK_OUT_GDD.xlsx` — current detailed GDD.
- `D:/GAME DESIGN/CLOCK_OUT_Presentation_Notes.pdf` — one page presentation and first escape sketch.
- ChatGPT conversation “Game Ideas and Genre Selection” — original brainstorming; later GDD supersedes conflicting drafts.

## Phase 0B outcome and next work

Phase 0B is complete for a **prototype asset set**: all selected assets are imported, transparent cutouts were inspected, and actual Unity captures validated proportions, composition and the skyline/window pair. Rejected frosted-window candidates remain documented but are not staged. Phase 0C must integrate the layered city into a full office scene with believable lighting, rain and a clear exit. Phase 0D must develop animated character source or frame sequences; still cutouts cannot establish movement quality. Phase 0F remains the overall visual and Android performance approval gate.

## Phase 0C progress

`GraphicsPrototype` now contains three live URP 2D lights: blue ambient, warm desk accent and red emergency accent. The first low ambient test was too dark; the adjusted result is captured in `Docs/References/GraphicsPrototype_URP2D_LightingReview_2026-12-22.png` and keeps the player, Walker and exit readable. The background still contains baked rain and city lighting, and real time shadows have not been validated. This is a lighting review, not Phase 0C completion.

`GraphicsPrototype` also has a live ParticleSystem rain pass over the windows with a URP unlit material at `Assets/Art/Materials/Rain_Unlit.mat`. The first default particle material rendered magenta; replacing it fixed shader compatibility. An initial heavy setting obscured the room, so the emission, width, size, lifetime and alpha were reduced. `Docs/References/GraphicsPrototype_RainReview_2026-12-22.png` is the actual Unity camera capture of the restrained result. Motion and Android performance remain untested.

A SpriteMask now exposes the separate `Lahore_Skyline_v1.png` behind `Window_Frames_Clear_v2.png` inside `GraphicsPrototype`, while retaining the original interior ceiling, floor and right door. The mask's source sprite is `Assets/Art/Materials/WindowMaskTexture.asset`. The composition survived a save and scene reload; `Docs/References/GraphicsPrototype_LayeredOfficeReview_2026-12-22.png` is the actual in-engine capture. A horizontal sill transition remains visible and needs visual refinement. Real time shadows, motion and Android performance are still unverified, so Phase 0C remains in progress.

A brief Unity Play mode check captured `Docs/References/GraphicsPrototype_PlayMode_2026-12-22.png`. The scene rendered without console errors; Play mode was exited, and the scene remained clean. This confirms basic runtime rendering in the Editor only. Rain is subtle in the still capture. No Android device or performance validation has occurred.

The installed Unity 6000.3.29f1 editor contains `Editor/Data/PlaybackEngines/AndroidPlayer`, confirming local Android Build Support files are present. A Unity MCP `manage_build` platform/scenes query timed out during an Editor compile and briefly lost the plugin session. The Editor recovered, reported ready, retained a clean `GraphicsPrototype` scene and had zero console errors. Android build and device performance remain untested; the timed-out query did not prove build success.

The same platform query ultimately switched the active Editor build target to Android; live Editor code reported `Android` and a 1920×840 Game view. This exposed blue side bars with the previous orthographic framing. The camera was adjusted to orthographic size 3.75, and a separate realistic green `EXIT` sign was placed above the right door. `Docs/References/GraphicsPrototype_AndroidWide_2026-12-22.png` is the actual Android-target Editor camera capture. The background now fills the wide frame, and the floor, characters and exit remain visible. This is an Editor preview, not an Android device screenshot or APK validation.

A static visual Android debug APK was built successfully at `Builds/GraphicsPrototype-visual.apk` (60,107,747 bytes; SHA-256 `7A0D7B41CD9E029A83BB82BD0A717C9BECE03FD6A4301C071BD5E9E58BFD2A04`). Unity's build job `build-83dc970835` reported success, zero build errors and six warnings. The warnings visible in the Unity console were MCP WebSocket closures during the long build; the bridge recovered afterward. `GraphicsPrototype` is first in Android build scenes, with `SampleScene` retained second. The build is a static visual review with no player controls or gameplay. Android SDK `adb devices` reported no connected device, so installation, visual readability and performance have not been checked on a phone. The APK is ignored by Git and has not been published.

After the APK build, the standing Ayaan art review object was disabled so the scene shows only the crouched character behind the open desk. `Docs/References/GraphicsPrototype_SinglePlayerHiding_2026-12-22.png` is the actual Unity camera capture of this saved composition. The Editor reported zero console errors. The existing APK predates this visual adjustment; it still contains the earlier two-pose review layout. Phone testing can occur later. Phase 0C remains open pending visual refinement and device validation.

A fourth URP 2D point light now adds a restrained green glow at the exit sign. `Docs/References/GraphicsPrototype_ExitGlow_2026-12-22.png` records the actual Unity camera result. The scene was saved and entered Play mode without console errors, then Play mode was exited. The APK predates this adjustment too. The scene remains static; the light review does not validate shadows or Android performance.

## 2026-12-23 · Office review

The current GraphicsPrototype separates the warm phone desk on the left from Ayaan's monitor desk. The camera now keeps both the phone and exit in view. In Play mode, the outer chair and sign bounds remained inside the viewport at six simulated ratios from 4:3 to 2.44:1. The latest Editor capture is [Office_PlayMode](References/Office_PlayMode_2026-12-23.png). The console reported zero errors. A live sample counted 273 falling particles. Physical Android validation for 0C is deferred. Motion and interaction work can continue independently.
