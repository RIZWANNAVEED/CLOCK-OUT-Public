# CLOCK OUT • Prototype validation and production decision

**[v29](PROJECT_STATUS.md)**

On device, listen through both phone events and the full lift cycle. Check that the lobby lure remains audible while doors and reset stay free of alarm tones.

## v17 • Driving validation

The [Road Home review](ROAD_HOME.md) covers the live campaign transition, perspective rendering, chase, damage, scripted ending and retries in the Editor. Hardware performance and first-player readability remain open. This milestone does not close the earlier physical testing requirements.

## V12 security doors

The [two-door review](SECURITY_DOORS.md) adds a timed electrical panel and an untimed records search. The prior printer instructions are historical. Phase 0F remains open. Phone checks must include real touch drags, the final five seconds, pause and restore, wrong attempts under patrol pressure, audio balance, cold-start code persistence, performance and both camera limits. No physical device was listed by ADB during this update.

## V11 opening validation

**Phase 0F remains open. Hold Phase 1.** Scenes 01–10 have passed the [Editor checks](TEST_REPORT.md), including entry to unwitnessed cover, touch exit from hiding, checkpoint protection and restart. Review the [recorded frames](OPENING_SEQUENCE.md) and [known presentation limitations](KNOWN_ISSUES.md). The Editor tests cover an individual Game view and scripted inputs. They cannot establish device performance or player comprehension.

ADB reported no device. Pending phone checks include a cold offline launch, first save through a complete opening, legibility of both chats and the long advisory, audio through speakers, pause, background/resume during calls, safe areas and touches on both sides. Check the original save after a mid-story close, Continue and Load Game, hidden start, the first escape and capture/retry. Record device model, loading time, FPS, memory, frame pacing and heat after an extended session.

Version 10 introduced the storm opening, menu, saved checkpoints, settings and pause. The v9 profile below remains historical. New phone results and visual acceptance are still outstanding.

## V9 baseline

**DEADBOLT · Rizwan Naveed · 24 December 2026**
Verified on `main` at runtime commit `b98814b0e890f85d5fbf5e2264bd7f639ffc475b`. The working tree was clean when inspected. The audit adds Editor-only measurements, evidence and documentation. The playable content matches that commit. No newer development work was found, no reset was used and no APK was replaced.

[Measurements and evidence](TEST_REPORT.md) · [Prioritized issues](KNOWN_ISSUES.md) · [Roadmap](DEVELOPMENT_ROADMAP.md) · [Current status](PROJECT_STATUS.md)

## Decision by area

| Area | State | Basis |
| --- | --- | --- |
| Repository and Unity | Verified | Unity MCP identified CLOCK OUT, Unity 6000.3.29f1, Android and Universal 2D URP. Clean Overtime scene, no missing scripts. |
| Overtime progression | Editor pass | Software → Hardware → Networks → East Wing, Print Room and Meeting Suite. All seven Walkers, four Engineering desk crossings, calls, locks, printer release, checkpoint, final escape, capture and retry exercised. |
| Controls and camera | Editor pass within coverage | Virtual touchscreen and six landscape camera ratios. Immediate sprinting after the clear cue risks a new chase. Real touch, safe areas and uncoached play pending. |
| Animation | Sampled technical checks pass, presentation review open | Turns, feet, attacks and head framing measured. Forearm layering, discrete expressions, dark shoes and cover readability need a small-screen review. |
| Graphics | Reviewed in Editor | Rainy skyline, lighting, emergency illumination, reflected motion, furnished labs and distinct later rooms are present. Foreground repetition remains visible. Keep the realistic art direction. |
| Sound | Partial | Stereo capture includes footsteps, scuffs, telephone, weather, latch, pursuit and attack. Breathing has no dedicated audio. Speaker balance remains unknown. |
| Performance | Editor baseline only | 1,092 samples, median / p95 wall 33.32 / 34.51 ms, gameplay update 0.260 / 0.435 ms, maximum 150 draws. Device frame times, launch, residency and thermals pending. |
| Android package | Artifact pass | Preserved `Builds/CLOCK-OUT-Overtime-v9.apk`, 84,278,644 bytes, signed test APK, ARM64, landscape, no INTERNET permission. BuildReport succeeded with zero errors and warnings. |
| Production | **Blocked on evidence** | No P0 or P1 reproduced in the Editor. ADB found no accessible device. No v9 installation, phone performance result or final approval is recorded. |

## Remaining physical validation

Use the v10 APK on an ARM64 phone supporting API 25 or newer. USB ADB permits an offline test without Wi-Fi. Verify the file hash, record device model, OS, display and refresh rate, check for an existing installation and preserve app data when installing. If a conflicting signature prevents an update, stop before uninstalling or clearing data.

| Pending test | Evidence to collect |
| --- | --- |
| V10 opening | Check the dark poster, rain, no thunder, exposed crowd and title transition. Test skip, disabled Continue on a fresh profile, Load Game locks and both quit options. |
| V10 persistence | Change settings, reach Networks, quit and relaunch offline. Verify Continue and the previous settings, then reach Print Room and Meeting Suite. Replay an earlier checkpoint without losing later unlocks. Check Pause, Android Back, background and resume. |
| Cold and warm launch, offline operation | Launch times to a controllable frame, failure logs and a complete route with network connectivity disabled. Check resume and whether the in-memory checkpoint behaves consistently within the run. |
| Touch and framing | Check simultaneous movement and Run, direction swaps, Call, Hide/Leave, release, door, Retry and Play Again. Record missed actions, any measured input delay, navigation bar and cutout interference. |
| First-player clarity | With sound muted and no coaching, observe first moves, misunderstood cues, captures, completion time and whether the printer and final pair are understood. Record feedback separately from scripted success. |
| Sound and visuals | Repeat with sound. Check steps, rain, no thunder, call, latch and capture on the phone. Inspect face swaps, shoes, bite contact, layering, lighting, reflections, rain and legibility at native scale. |
| Sustained performance | Capture gameplay frame presentation timestamps where supported, load and retry times, process memory, thermal status and frame pacing early and late in a repeated session. Include Engineering scrolling, simultaneous patrols and contact. Record duration and method. The project targets 60 fps. Report unavailable counters explicitly. |
| Capture and completion | Deliberately fail before and after Networks, in Print Room and against the second Walker. Verify correct retry location, puzzle and patrol reset, escape and restart. |

## What you have to do :

1. On a trusted Android test phone, enable Developer options if necessary by tapping **Build number** seven times in the phone information screen, then enable **USB debugging** in Developer options.
2. Connect the unlocked phone to this PC with a data cable. Allow USB debugging for this computer and leave it connected for the device pass.
3. For final acceptance, have a new player try Overtime once muted without hints. Record where they hesitate. Judge the visuals, difficulty and speaker mix on a second run with sound.

## Recommendation after the gate

Keep Phase 0F open until the device results and player feedback are recorded, any blocking issues are resolved and Rizwan accepts the experience. The proposed Phase 1 starting point is a production-quality **Overtime** level. First use device evidence to set rendering and audio budgets, improve route clarity and refine actor contact. Expand only after that slice is accepted. No Phase 1 work was started here.

The approved campaign remains **Overtime** (software office), **Blind Spot** (records corridor), **Power Failure** (electrical room), **Behind Glass** (security lobby) and **Clock Out** (basement parking). Keep Ayaan Malik and Sana Iqbal, the Walker, Runner and Blind Listener, and the Together and Alone endings. This report covers the Overtime prototype only. Later levels, the remaining enemies, Sana's rescue, endings, progression and offline records are outside the verified implementation.
