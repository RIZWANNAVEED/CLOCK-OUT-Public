# CLOCK OUT · opening sequence

**[v29](PROJECT_STATUS.md)**

Both vibration slots are silent. The event cursor still consumes them to keep the remaining sound cues in sync. The title uses a gradual reveal without a strike.

## v27 polish · Batch 02

Use **CLOCK OUT → Check workday frames** from a fresh OvertimePrototype Play session. This runs the touch route without starting Unity's native movie encoder. Read `ClockOut.Editor.WorkdayReview.Status` before leaving Play. Check `Library/ArtReview/Day*.png` and the shorter `Desk*.png` sequences for sit, swivel, key contact, sleep, wake and the recent-call screen. The review samples both projected fingertips against the workstation key rows and checks the night phone labels.

The desk roll belongs to WorkdayFloor presentation only. Ayaan's walking targets remain unchanged. DayMotion uses the back, nape, three-quarter and heel views during the swivel. The seated hands target the keyboard in desk space. Workday.shader keeps the wheeled base, adds rear pads and mesh, and animates the meeting attendees independently within the occupied office art. Keep the dark manager doorway and the original wife message. The Engineering set shares the workday keepsake texture so the framed photograph survives the handoff to cover.

## Changes after v12

These changes supersede the earlier departure and handoff notes. At closing, cut to a farewell still, then back to Ayaan. No walking duplicate or extra chair. Keep working light through exhaustion. At 2:37 AM the alarm interrupts sleep. Show the low battery and recent calls. After the chapter title, use three silent thoughts before enabling the distraction call.

## Inspection before the outbreak extension

The local starting point is e8edc2a on main. Unity MCP found 6000.3.29f1 running OvertimePrototype, UniversalRP, Android, version 1.0.10. The Console had a VS messaging port warning and a Curl connection reset. No Animator controller assets are involved. CharacterMotion, OfficeRig, OfficePivot and OfficeFoot position joint sprites from packed atlases. OfficeEncounter is the source of cover state and sight tests. Overtime owns that simulation, the HUD and the sole gameplay camera.

The previous Story page played The Promise and then Workday. WorkdayFloor created a day copy of the player and looped two employees across the desks. The seat, desk and hand had separate origins. Skip or completion loaded checkpoint 1 in the standing position. The menu suppressed the night clock. Rain and the title mix were muted. The morning used a short loop of Daybreak, knock and latch clips. There was no awakening or introduction under cover.

The prototype uses the left extension for the boss and keeps the eastward survival route. Scripted daytime encounters must stay isolated from the patrol clock. Existing saves and the previously built APKs are retained.

## Implementation in OvertimePrototype

New Game starts The Promise. Skipping it still leads to the 9:35 AM tutorial. Scene 02 gives control twice, first to visit the boss on the left, then to return and sit. The camera stays outside the office. Ayaan’s family and his promise to come home remain visible in the messages and recurring photograph. Continue and Load Game retain their checkpoint behavior.

| Scene | Seconds after Scene 02 | Action |
| --- | --- | --- |
| 03 | 0–22 | 10:00 AM, 1:30 PM, 5:30 PM, 6:00 PM, 7:15 PM and 9:30 PM. Ayaan works facing the screen. The meeting group shifts subtly before the farewell insert. The office empties during the cut. |
| 04 | 22–36 | 11:45 PM. Typing slows, Ayaan rubs his eyes, stretches, glances aside, nods and sleeps on his arms. Room tone falls away. |
| 05 | 36–43 | 2:37 AM. The alarm, red light and a short jolt wake him. The seated performance switches into fear. Reduce Flashes limits the beacon and suppresses the camera jolt. |
| 06 | 43–57 | Wife, 17 missed calls, two attempts, two failures. The night phone shows 10% through the emergency broadcast. |
| 07 | 57–69 | Wife / Recent calls interrupted by running, a door strike, a scream, growling, glass and the Engineering door opening onto an empty passage. |
| 08 | 69–84 | A vibration interrupts the scene. The full biological emergency advisory stays available for 15 seconds. Pause holds the text. |
| 09 | 84–94 | Ayaan recoils, turns, moves into cover and waits as a shadow passes. The real survival rig is already under the real desk. |
| 10 | 94–99 | CLOCK OUT, CHAPTER 01, OVERTIME. The camera returns to gameplay and the HUD opens with STAY HIDDEN. |

## Implementation map

- `Workday.cs`, `WorkdayFloor.cs`, `DayMotion.cs` and `OfficeRig.cs` handle the tutorial, chair, neutral profile, grounded steps, arm poses and seated transitions. The root actor is Overtime’s existing player. The foreground colleague uses a separate temporary rig without an encounter or controller. Background people are part of the art.
- `Outbreak.cs` and `OutbreakUI.cs` are parts of the same `PromiseScene`. `Workday/Timeline.json` in the cinematic Resources folder holds section boundaries and ordered cue times. Times are relative to the end of Scene 02. Match the cue order to `OpeningMix.cs`. Gesture timing inside each section remains in code.
- `Workday.shader` blends the two office plates, window light, monitor accents, floor shadows and emergency spill. `Daylight.shader` supports shot opacity. `MessageShape.cs` adds the soft pass across the floor. The family chat and alert share a phone frame. The alert stays inactive until Scene 08.
- `ShiftMenu.cs`, `Overtime.cs`, `OfficeEncounter.cs` and `OfficeHud.cs` stage the same encounter without simulating patrols, then commit cover at the first Software desk and resume control. Normal AI, witness detection, damage, phone distraction and later checkpoints use the existing survival path. Skipping the tutorial or outbreak also enters cover. Starting a new story preserves previous progress until handoff.
- `Assets/Editor/WorkdayReview.cs` supplies individual previews and the touchscreen recording. `ShiftReview.cs` checks the new skip and leave path. Use fresh Play sessions. Recordings remain in Builds and diagnostic frames in Library/ArtReview.

## Sound

The existing Daybreak, Office, Knock, Latch and player step assets remain in use. Seventeen short mono WAV assets were prepared from original Sound plugin effects for this sequence. They are Air, Typing, Roll, Departure, Siren, Breath, Buzz, Calling, Disconnect, Running, Bang, Scream, Growl, Glass, Burst, Impact and Steps. The mix uses an event cursor, separate room and breathing channels, effects volume and pause handling. No phone API, network check or guard conversation runs.

The farewell uses a subtitle. The building bed covers fans and air conditioning together. There is no separate clock tick or individualized colleague voice. The disconnect tone doubles as the alert chime without a buzz. The two calls share an illustrated close-up with different framing. The shot into the corridor and the handoff use the playable office. The colleague walks out of frame toward the east exit. The rest of the journey through Engineering is elided.

## Unity Editor frames

[Morning](References/Workday_Ten.png) · [Closing time](References/Workday_Departure.png) · [Asleep](References/Workday_Sleep.png) · [Alarm](References/Workday_Alarm.png) · [Calls](References/Workday_Missed.png) · [Alert](References/Workday_Alert.png) · [Live control](References/Workday_Safe.png)

The first six images are cinematic frames captured in Play Mode. The last shows the active Overtime HUD and existing Walker. See [the test report](TEST_REPORT.md) for validation scope.
