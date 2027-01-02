# 04 · No Way Down

Ayaan is alone on the twelfth floor in Lahore. After the service gate, he must get two infected out of a corridor and cross to the far wing. Sana first appears in the conference room in **05 · The Rescue**.

## Playing the route

1. Check the blocked fire stairs. Read the route at your own pace and press **Resume**. Return to the crash bar to check it again. **Notes** shows the current objective and lets you page back through earlier messages. Reading freezes the simulation, including the latch and wind. Retry keeps this history. A fresh load starts with the current checkpoint guidance.
2. Use the security desk. Read the speaker guide or reopen **Help**. Switch among six live views and zoom in on a feed. Tap two destinations in order. Tap a numbered slot to clear it. Pick a 2, 4 or 6 second gap. **Start** spends one charge and releases the bridge latch. The cameras stay live and the latch clock runs. Leave the console to move. Use **Watch CCTV** at the desk during the same release to look again for free. When the latch expires, plan again if charges remain.
3. A reliable route is **Copy Room → Stores** with a **four-second gap**. Watch the near guard on 01 and the far guard on 04. On 01, watch the infected round the right end of the fallen machine and approach the upright copier. Wait for both guards to enter their rooms, then leave the desk. Crouch on the hallway side of the fallen machine to see **In cover**. A guard still in the aisle can catch you on contact. Repeating Junction brings both guards toward your path. At the far end use **Open door** before the latch expires. Ayaan opens it and walks onto the bridge.
4. Crouch on the grates. The first concrete post breaks sight. At the maintenance cabinets, face the end and press **Take Cover**. Watch the Walker on the far side. Wait for heavy rain, then move along the near side through the water. Stop if the Walker hears a splash. A single noise fades if you stay still. Repeated noise brings the Walker around the end into your path. Retreat if needed. Walk off either end to leave cover. Sprinting is audible even in heavy rain.
5. Climb at the handrail. Hold **Brace** during gusts and release to move. Ayaan lowers his weight and keeps both palms on the bar while bracing. One **Grip** press can save a slip. A fall restarts at the support during this visit. Continue still loads the bridge entrance.
6. Look through the maintenance room glass beyond the ledge. Three infected press against it while Ayaan steps onto solid flooring. Run right as the glass gives way. **Vault** the fallen brace and **Duck** under the vent. Press **Pull** quickly at the door. Release and tap **Bolt**, or drag the bolt right. A late pull can leave time for a pursuing Walker to reach you. The sealed door ends the pursuit.
7. Ayaan presses the bar on the second door. The workshop is visible only through the opening as the door swings. He turns away from the camera and steps through the center. The view cuts to the workshop looking back toward the bridge. Ayaan steps clear, turns right and the door closes behind him. The camera follows the approaching infected into the first scene of **05 · The Rescue**. This passage is automatic. Direct loads at slot 19 retain the original opening.

| Action | Keyboard |
| --- | --- |
| Walk, crouch, run | A/D or arrows, Down, Shift |
| Check, take cover, climb, grip, vault, duck, pull and bolt | E or Space |
| Notes, older or newer page, resume | N, right or left arrow, Enter |
| Speaker guide at the console | H |
| Change camera, zoom | 1–6, Tab or arrows, Z |
| Copy Room, Junction, Stores | C, J, S |
| Change delay, remove last choice, start | G, Delete, Enter |
| Back out of zoom or close console | Esc or Backspace. Enter also leaves live monitoring. |
| Brace | Hold E or Space |
| Pause in the world, retry | Esc, R |

## Tuning

Adjust these values in [Difficulty.cs](../Assets/Scripts/Difficulty.cs). Camera selection, planning and pause are free. Timing is in seconds. The breach lead controls initial hesitation if Ayaan stays put. Once he runs the pursuit begins.

| Setting | Easy | Medium | Hard |
| --- | ---: | ---: | ---: |
| PA starts | 4 | 3 | 2 |
| Powered latch | 30 | 26 | 23 |
| Heavy rain | 6 | 4.8 | 3.8 |
| Gust warning | 1.8 | 1.35 | 1.05 |
| Grip window | 3 | 2.2 | 1.7 |
| Initial lead | 6 | 4.5 | 3.5 |

Pause changes use the existing safe-point policy. The uncommitted booth and a still, quiet mat can apply changes. Committed sequences defer them. The bridge retains sight checks in rain.

## Save and campaign contract

[Campaign.cs](../Assets/Scripts/Campaign.cs) is the source of story order. Never sort the IDs numerically to infer chapter order.

| Chapter | Stop IDs |
| --- | --- |
| 01 Overtime | 1–2 |
| 02 Blind Spot | 3 |
| 03 Power Failure | 4 |
| 04 No Way Down | 26 Blocked stairs, 27 Control room, 28 Skybridge, 29 The breach |
| 05 The Rescue | 19–22 |
| 06 The Lobby | 5–7 |
| 07 The Detour | 8–10 |
| 08 The Last Exit | 11–13 |
| 09 The Road Home | 14–15 |
| 10 The Run Home | 16–18 |
| 11 The Broken Promise | 23–24 |

Completion is 25. Load Game has two pages. [ShiftProfile.cs](../Assets/Scripts/ShiftProfile.cs) keeps the old furthest range at 1–18. It stores crossingReached separately at 0–4. On an old save, evidence of Rescue or later progress unlocks just 26 for replay, even if Continue points to an earlier level. The old Continue destination, completion flag, settings and driving snapshot remain in place. Earlier saves follow the gate naturally. The migration marker is included on the next normal save. No live timers, sounds, actor positions or gust states are serialized.

## Implementation and provenance

- [Overtime](../Assets/Scripts/Overtime.cs) dispatches the gate and saves. [CrossingSequence](../Assets/Scripts/CrossingSequence.cs) owns lifecycle, pause and the single handoff at checkpoint 19. [CrossingRun](../Assets/Scripts/CrossingRun.cs) and [CrossingSpan](../Assets/Scripts/CrossingSpan.cs) implement the simulation. A held gesture loses its press edge after the first substep.
- [CrossingPanel](../Assets/Scripts/CrossingPanel.cs) uses the safe area. [CrossingStage](../Assets/Scripts/CrossingStage.cs) builds both environments. Three offscreen cameras share the simulated actors. The display layer is excluded from the feeds. [CrossingMotion](../Assets/Scripts/CrossingMotion.cs) poses existing character rigs. The booth window has a reduced projection of the same patrol positions.
- [Twelfth](../Assets/Art/Cinematics/Resources/Twelfth) contains newly generated environment and prop art made for this chapter with OpenAI image generation. The supplied reference boards are design references. The project reuses the existing garage and actor art. Two project shaders handle monitor phosphor and rain.
- [CrossingAudio](../Assets/Scripts/CrossingAudio.cs) uses existing Workday foley and original synthesized metal, water, chime, tap, wind and scuff sounds on five reusable sources. The ending score is unchanged.

Run **CLOCK OUT → Check No Way Down** in a fresh Play session in OvertimePrototype. Wait for the final three-route PASS. **Check No Way Down logic** runs simulation and migration cases separately. **Check crossing lifecycle** exercises suspension, Continue, retry cleanup and keyboard and touch behavior separately. See [testing](TEST_REPORT.md) and [limitations](KNOWN_ISSUES.md).
