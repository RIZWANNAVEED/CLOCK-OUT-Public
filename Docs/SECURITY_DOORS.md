# CLOCK OUT • Security doors

**[v29](PROJECT_STATUS.md)**

Check office puzzles under the steady rainy light. The two later parking inspections use separate photographs for the wire and the security ID.

## v27 Batch 03 · office route

- **Overtime** opens onto the records corridor. In Hardware the Walker starts a westward inspection six seconds into an uninterrupted visit on patrol. Hide and wait for it to pass, or use the usual call. A noise investigation or chase takes precedence. Crossing the aisle exposed remains dangerous.
- **Blind Spot** opens onto maintenance shelving. The supervisor’s register identifies who holds the night slip. The inspect button names the desk owner or indicates nearby storage. The register is a clue, never a prerequisite. Easy points directly to the item, Medium guides after the register, and Hard requires following the named assignment. Keep the active patrol and randomized slip.
- **Power Failure** opens onto the office beyond the gate. Hidden poses use the same recessed floor plane as the earlier desks. Patrols pass on the nearer aisle. Entry witnessed by an infected can still lead to capture. The close-up key rotates in the moving lock’s local coordinates. The key search, cancellation, difficulty timing and crossing rules are unchanged.

Use **Check office rules** for the timed and phone routes. Run **Check security doors** in fresh Play for the door views, register, hidden crossing, insert, turn and drop captures. Older linked images below are historical.

## Current third section • Power Failure

The old Meeting Suite slot is now [the service aisle](References/Power_Service.png). Press GATE to reveal the [padlock](References/Power_Gate.png). Closing the panel leaves the patrol investigating. Use the east desk to let the pair pass. The key changes desks with each new game and remains there after a retry. The inventory [key](References/Power_Carrying.png) is consumed after [turning the lock](References/Power_Turning.png). Move right to cross the [open gate](References/Power_GateOpen.png).

The Editor test selects Administration to exercise the longest return route. See [Administration](References/Power_Search0.png), [Technical Support](References/Power_Search1.png), [Maintenance](References/Power_Search2.png) and [Supervisor](References/Power_Search3.png). The fixed test placement is confined to the review profile.

## Player route

New Game follows the existing morning story and starts Overtime under the Software desk. The four Engineering crossings and Networks midpoint remain. The final East Wing door blocks travel. The red electrical cabinet is immediately left of the door. PANEL starts the countdown. Drag between like terminals, turning at cell centers. Starting at either end replaces that color. Backtracking one cell undoes a segment. Lifting before the second terminal cancels that incomplete path. Close preserves completed routes and leaves the clock running. Pause holds gameplay. When power returns, walk to the open door and use EXIT.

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
