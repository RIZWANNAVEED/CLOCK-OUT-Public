# CLOCK OUT • The Rescue

## Chapter 05 in v32

[No Way Down](NO_WAY_DOWN.md) hands off at 19 after the fire door is bolted. On a continuous run, the camera looks back through the service door as Ayaan steps into the workshop. He clears the threshold before turning right. A direct load at 19 skips this arrival. The first appearance of Sana stays here. The existing 19–22 stops, followed by lobby stop 5, retain their save IDs. References below to the original chapter number are historical.

## Patrol depth and pursuit after v30

The patrol behind the sofas uses 84% scale at the feet and moves to foreground scale on approach. Each pursuer's distance travelled drives the same stride length for leg reach and animation phase. The blend between walking and running follows measured speed. The step also drives compression, heel lift and delayed forearm motion. Pursuit speeds, sight checks, rescue taps and checkpoints stay unchanged. Check The Rescue saves the lead frame and seven successive stride frames in Library/ArtReview.

**[v29](PROJECT_STATUS.md)**

Check that the reception handoff preserves intentional distractions. The quieter elevator cycle follows the lobby section.

## v27 Batch 06 · Escort, shutter and escape

Sana accelerates and brakes as she follows. She keeps facing Ayaan and steps backwards when he reverses. Her shorter crouch cycle advances with signed travel. At a gap, the trailing companion may wait inside cover for the patrol to clear the route to the next protected span. Stay low and give her time. Ayaan remains responsible for timing his own crossing.

At slot 21, wait for the patrol to pass left. Crouch right until Sana reaches the first amber button and **Wait** lights up. Station her there, move to the second release and signal. During the countdown watch both hands reach the fixed plates. Press both controls within the difficulty window. A missed window resets them. Both survivors remain crouched. The walkers keep moving during briefing, countdown, sync and opening, with new detection and catches restricted to player-controlled movement. Wait for Sana to reach the sofa before crossing the shutter.

The chair falls as Sana passes and the last urgent line plays as control returns. At the grab, approach from the right and use distinct pushes. The attacker stays behind Sana while its near forearm reaches across her shoulder. A single press followed by a long delay results in capture. After a successful release, the chase remains live until both people clear the fire door. Its hinge and exit sign are visible on approach. The door closes before the landing and the lead walker strikes it during the caption. Ayaan gives Sana room to climb and the reception opening shows the Chapter 05 lobby.

## v27 Batch 05 · From the glass to the reunion

On arrival from No Way Down, Ayaan finishes walking through the service door before the first Glass Room cue. The view continues across the workshop toward the infected. A direct load or retry skips the doorway crossing.

Sana raises her hand and mouths her words through the glass. The speaker label identifies the silent exchange. Ayaan answers in kind. The two walkers below the duct use different character rigs. Their opening routes are separated, with a movement limit during investigation that still permits both to hear activity.

Push in bursts, then use Up or Climb. The ascent uses drawer footholds, a cabinet-top plant and a lift of the vent cover. The camera follows the ascent. In the shaft, Left backs out and Right advances. Crawl phase follows signed distance so releasing movement stops the cycle.

**Release movement before the weak grille fills.** The panel lies between world X 9.55 and 11.25. From zero stress, sustained pressure inside the span breaks it after approximately 2.92 seconds on Easy, 2.08 on Medium and 1.56 on Hard. About 0.55 seconds of rest clears almost full stress. Once it breaks, the grille swings down, a leg falls through and the infected pull Ayaan out. Retry returns to X 8.55 with the cabinet in place. This recovery lasts only for the active attempt. Continue from slot 19 still starts at the glass and a normal cabinet catch still skips the introduction on retry.

The reunion uses a common interior floor and holds the pelvis steady during speech. The workstation by the tools remains a service desk, preserving its cover span. The prop bases and floor shadows now share a floor reference.

## Chapter 04 continuity after v22

Play Power Failure through the gate to start slot 19. In the conference room, both rigs land on the inner floor at 0.25 behind the glass. The pane slides aside, Ayaan steps through, then Sana follows through the same opening. Their floor height, scale and stride change with depth. Slot 20 starts outside once both are through.

At the switch briefing both survivors settle behind the sofa. Slot 21 restores them there, crouched. The **Stand** button or Down toggles posture. Watch the patrol and let it clear the gap before crossing. After opening the shutter, wait for Sana to catch up behind cover before moving on. The far-side patrol needs a gap for physical contact even when it can see a standing survivor.

Slot 22 retains the chair incident, grab and separate Push inputs. After the last push the attacker recoils. Hold Right to run once control returns. The two other pursuers close in behind the attacker. Delaying in the open can cost the run. The farewell requires both survivors at the landing. Walk to reception to begin Chapter 05.

Run **CLOCK OUT → Check The Rescue** in a fresh Play session. See the [review log and captures](TEST_REPORT.md). The older gallery below documents earlier builds.

## v21 · The Broken Promise

The Rescue is now 04. The longer pursuit lets both runners gain distance before the farewell. See [current campaign](THE_BROKEN_PROMISE.md). Earlier numbering below is historical.

The last gate in Power Failure now leads to a glass conference suite. Ayaan helps Sana Iqbal escape, they open a shutter together and part at the emergency stairs. Walk Ayaan to reception to resume Level 04. Sana's fate stays open.

## Starting the chapter

Load Game places the four interlude entries on the second row. A v19 profile that reached Lobby Escape can start at **3A The Rescue** without replaying Power Failure. Continue keeps the original destination. Earlier saves unlock the chapter by walking through the Level 03 gate.

| Menu | Stored ID | Restored state |
| --- | --- | --- |
| 3A The Rescue | 19 | Arrival and introduction, cabinet at the start |
| 3B Conference | 20 | Reunited with Sana, vent complete |
| 3C Dual switch | 21 | Both survivors approaching the controls, shutter closed |
| 3D Pursuit | 22 | Both through the open shutter, just before the chair falls |

The four entries track progress separately from the original 18 checkpoints. Retries restart the relevant beat with defined positions, patrols, orders and dialogue. Progress between those checkpoints is transient.

## Controls

| Action | Keyboard | Touch |
| --- | --- | --- |
| Walk, crawl or run | Hold Left or Right, add Left Shift to run during escort | Hold an arrow and optionally Run |
| Toggle crouch | Down | Crouch or Stand |
| Move the cabinet | Separate Space presses | Push |
| Enter the duct | Up | Climb |
| Position Sana | W, H, F | Wait, Hide, Follow |
| Start the count | E beside the second control | Signal |
| Switches within 4.2 / 3 / 2.25 seconds on Easy / Medium / Hard | E for Sana and Space for Ayaan | Activate and Press |
| Chase | Hold Right to sprint | Hold Right |
| Help Sana with 3 / 5 / 7 presses on Easy / Medium / Hard | Move left to approach, then tap Space | Move left, then tap Push |
| Retry or pause | Space or Escape | Retry or II |

Push slowly to keep the cabinet quiet. Release movement briefly on the weak grille. Crouch by furniture and wait for the patrol to move past the gaps.

## Implementation

* `RescueRun.cs` and `RescueDialogue.cs` own the route, captions, timers and checkpoint reconstruction. `RescueSequence.cs` connects the Overtime host and releases the temporary stage when leaving.
* `RescueCompanion.cs` tracks Sana's target, spacing, cover, switch and response to danger. It extends the existing Patrol class with separate survivor visibility checks. The corridors use a fixed movement plane, bounded positions and cover intervals. The closed shutter limits travel on both sides of the interaction.
* `RescueStage.cs`, `RescueSana.cs` and `CharacterStreet.cs` animate the joint rigs, camera and props. `RescueArchitecture.cs` builds the wired stations, fire door and reception from existing artwork. Both switch art and hand targets use `RescueRun.ButtonX` and `ButtonHeight`.
* `RescuePanel.cs` shares safe-area coordinates for button placement and hit testing. Existing Workday clips supply knocks, impacts, growls and footsteps. Speaker names, dialogue, sound captions and status indicators carry the story when muted.
* `ShiftProfile.cs` and `ShiftMenu.cs` keep the v19 identifiers and expose the new entries. `Overtime.cs` routes the completed physical gate to the interlude. Home and road entry points clear interlude state.
* Run **CLOCK OUT → Check The Rescue** in a fresh Play session in OvertimePrototype. Read `ClockOut.Editor.RescueReview.Status`. **Check and record opening** in a separate session includes the full campaign and Load Game. These checks use test state.

## Unity Play Mode gallery

These are Editor frames from the game. The final section shows the revised Level 08. Device rendering and frame pacing still need a handset check.

### Sana inside the barricaded conference room

![Sana inside the barricaded conference room](References/V20_RescueSana.png)

### Pushing the cabinet and watching the noise level

![Pushing the cabinet and watching the noise level](References/V20_RescueCabinet.png)

### Climbing to the duct

![Climbing to the duct](References/V20_RescueClimb.png)

### Crossing the weak grille over the infected

![Crossing the weak grille over the infected](References/V20_RescueDuct.png)

### Checking on Sana

![Checking on Sana](References/V20_RescueConference.png)

### Crouching beside the workstations

![Crouching beside the workstations](References/V20_RescueCover.png)

### Waiting at the first control

![Waiting at the first control](References/V20_RescueStation.png)

### One switch active inside the three second window

![One switch active inside the three second window](References/V20_RescueSwitches.png)

### Both switches active and the shutter rising

![Both switches active and the shutter rising](References/V20_RescueShutter.png)

### The chair tipping over

![The chair tipping over](References/V20_RescueChair.png)

### Running through the service corridor

![Running through the service corridor](References/V20_RescueChase.png)

### Helping Sana break free

![Helping Sana break free](References/V20_RescueGrab.png)

### At the junction

![At the junction](References/V20_RescueFarewell.png)

### Sana looks back

![Sana looks back](References/V20_RescueStairs.png)

### Walking to reception

![Walking to reception](References/V20_RescueReception.png)

### Returning to the existing Level 04

![Returning to the existing Level 04](References/V20_RescueLobby.png)

### The new chapter row in Load Game

![The new chapter row in Load Game](References/V20_OpeningLoad.png)

## Level 08 • The Run Home

### Ayaan after the crash

![Ayaan after the crash](References/V20_HomeUnconscious.png)

### Remembering his promise

![Remembering his promise](References/V20_HomeDream1.png)

### A dream about the family

![A dream about the family](References/V20_HomeDream2.png)

### The photograph

![The photograph](References/V20_HomeDream3.png)

### Waking up in the wreck

![Waking up in the wreck](References/V20_HomeShock.png)

### The revised rear camera

![The revised rear camera](References/V20_HomeBehind.png)

### Changing lanes

![Changing lanes](References/V20_HomeBank.png)

### Breaking a hold

![Breaking a hold](References/V20_HomeGrab.png)

### Dodging two blocked lanes

![Dodging two blocked lanes](References/V20_HomePair.png)
