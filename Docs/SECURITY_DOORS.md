# CLOCK OUT • Security doors

## v33 office puzzles

**Hard wiring** has two boards. Connect the three pairs on a 5 × 5 board, then the four pairs on a 6 × 6 board. Match the letters or colors. Each stage has 26.25 seconds with the current scene settings. The Walker keeps his position when the next board starts. Retry returns to board one. Each stage picks a different pattern from its previous attempt in this session, with a random rotation. Closing the panel preserves completed wires on the current board and leaves the clock running. Easy and Medium remain single boards.

**Power Failure** requires two separate keys on every difficulty. Inspect the locked gate. Once both Walkers pass, inspect the supervisor’s desk and move the papers. Tap the plain metal box. The panel says “Box is locked. You need to find the key.” Ayaan’s thought follows after 1.25 seconds of play. The search starts on the tap, so you can close the panel immediately. Search Administration, Technical Support and Maintenance for a small key with a red tag. Return to the supervisor, move the papers, tap the box and then take the longer gate key. E or Space also works inside the desk panel. The small key cannot open the gate. The unlocked box stays open if you close the panel. Patrols stay active during the search.

Retry restarts the search with the same small key location. The first three saved desk values keep their original desks. For saves pointing to the supervisor, the existing slip number chooses one of the other three desks. Save fields and checkpoint IDs are unchanged. Earlier desk pictures below predate the box.

## v31 service gate

The physical key and turn still open the MeetingSuite gate. Its completion now loads **26 · Blocked stairs**. Progress through [No Way Down](NO_WAY_DOWN.md) to enter The Rescue. Direct loads at 19 continue to open the original glass-room encounter.

## Engineering after v30

Approach the closed steel cabinet to the left of the fire door. Tap **INSPECT** to identify the power failure. Tap **OPEN** to swing the lid aside and start the timed wiring puzzle. These are two presses of the same contextual control. Inspecting alone never starts the timer. Closing the puzzle keeps the wiring and countdown active. Retrying after timeout resets the cabinet to its closed, uninspected state. The corridor only becomes visible after power is restored.

**[v29](PROJECT_STATUS.md)**

Check office puzzles under the steady rainy light. The two later parking inspections use separate photographs for the wire and the security ID.

## v27 Batch 03 · office route

- **Overtime** opens onto the records corridor. In Hardware the Walker starts a westward inspection six seconds into an uninterrupted visit on patrol. Hide and wait for it to pass, or use the usual call. A noise investigation or chase takes precedence. Crossing the aisle exposed remains dangerous.
- **Blind Spot** opens onto maintenance shelving. The supervisor’s register identifies who holds the night slip. The inspect button names the desk owner or indicates nearby storage. The register is a clue, never a prerequisite. Easy points directly to the item, Medium guides after the register, and Hard requires following the named assignment. Keep the active patrol and randomized slip.
- **Power Failure** opens onto the office beyond the gate. Hidden poses use the same recessed floor plane as the earlier desks. Patrols pass on the nearer aisle. Entry witnessed by an infected can still lead to capture. The close-up key rotates in the moving lock’s local coordinates. The key search, cancellation, difficulty timing and crossing rules are unchanged.

Use **Check office rules** for the timed and phone routes. Run **Check security doors** in fresh Play for the door views, register, hidden crossing, insert, turn and drop captures. Older linked images below are historical.

## Current third section • Power Failure

The old Meeting Suite slot is now [the service aisle](References/Power_Service.png). Press GATE to reveal the [padlock](References/Power_Gate.png). Closing the panel leaves the patrol investigating. Use the east desk to let the pair pass. The small key’s desk is chosen at New Game and stays the same after a retry. The inventory [key](References/Power_Carrying.png) is consumed after [turning the lock](References/Power_Turning.png). Move right to cross the [open gate](References/Power_GateOpen.png).

The Editor test selects Administration to exercise the longest return route. See [Administration](References/Power_Search0.png), [Technical Support](References/Power_Search1.png), [Maintenance](References/Power_Search2.png) and [Supervisor](References/Power_Search3.png). The fixed test placement is confined to the review profile.

## Player route

New Game follows the existing morning story and starts Overtime under the Software desk. The four Engineering crossings and Networks midpoint remain. The final East Wing door blocks travel. The red electrical cabinet is immediately left of the door. OPEN starts the countdown. Drag between like terminals, turning at cell centers. Starting at either end replaces that color. Backtracking one cell undoes a segment. Lifting before the second terminal cancels that incomplete path. Close preserves completed routes and leaves the clock running. Pause holds gameplay. When power returns, walk to the open door and use EXIT.

The East Wing Walker approaches during wiring. An unattended panel can still get Ayaan caught. Retry after a panel failure places him beside the cabinet with a fresh board. This nearby retry lasts for the current attempt. Persistent Continue still uses the earlier campaign checkpoints.

Blind Spot replaces the former Print Room interaction in checkpoint slot 3. The Meeting Suite still follows it. The supervisor's register points to one of three employees. INSPECT or I opens a desk. The main object can be lifted or opened to read the paper. HIDE and CALL remain independent. Exploration can begin at any desk. The keypad accepts manual entries, clears incorrect entries and attracts the existing patrol every third mistake. There is no countdown here. The game does not require a flag before accepting a correct code entered from memory.

## Editor evidence

| Observed state | Play Mode frame |
| --- | --- |
| Electronic interlock | [Locked door](References/Access_Locked.png) |
| Unrouted board | [Circuit](References/Access_Board.png) |
| Walker near the panel | [Final seconds](References/Access_Danger.png) |
| Blind Spot camera limits | [Supervisor side](References/Access_Supervisor.png) and [east side](References/Access_Records.png) |
| Inspection | [Duty register](References/Access_Register.png) |
| Slip from the same recorded run | [Discovered code](References/Access_Code.png) |
| Door controls | [Keypad](References/Access_Keypad.png) |
| Live patrol and open passage | [Unlocked exit](References/Access_Unlocked.png) |

The captured number is an example from a review profile. The code and location are issued together when a new story hands off to gameplay. Earlier profiles receive an initial assignment. Replaying a checkpoint preserves the assignment. The save format adds access, slip and found to ShiftProfile.

## Implementation

- AccessCircuit stores endpoint pairs and blocked cell in zero-based row-major coordinates. The interactive board uses the specified five rows, five columns and three colors. The route is supplied only in Editor tests. Alternate sizes would also need UI layout work.
- OfficeEncounter owns door state, panel timer, capture, keypad errors and desk inspection. Overtime exposes Circuit Seconds, default 35. Patrol motion uses the existing final Walker. The live simulation advances outside Pause. Successful wiring gives a short escape window while the door swings.
- The horizontal travel limit grew from 14.78 to 19.38 world units, about 31%. EngineeringFloor extends the shell and duplicates full-scale workstations. OfficeFraming tracks the extra distance. OfficeEncounter clamps the one-dimensional lane at locked exits. This project uses movement bounds instead of Rigidbody2D door collisions.
- AccessDisplay routes safe-area mouse and primary touch input to the same hit regions, draws the close-ups and drives local effects. OfficeHud owns the regular controls. ShiftMenu retains the prior checkpoint mapping.
- AccessKit is an original ImageGen prop sheet. Pulse and Relay use Sound effects. Existing Steps, Growl, Breath and Disconnect clips supply threat and denial feedback. The door interactions run offline.
- CLOCK OUT/Check security doors runs AccessReview in a fresh Play session. Wait for the Status result before another review. The test uses a temporary input device, review profile and driven simulation clock. Its renders are Editor captures. It does not establish phone latency or performance.
