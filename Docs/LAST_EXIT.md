# Chapter 07 · The Last Exit

**[v29](PROJECT_STATUS.md)**

The booth approach blends actor scale from 1 to 1.47 over world X 88–95, keeping the foot pivot fixed. Ayaan recedes behind the counter on entry. Check both ID states, the mechanical bolt and the return trip.

Ayaan leaves the lift in the basement, finds his car without its key and must get power to the ignition. He then discovers that the parking gate has jammed. The getaway leads into Chapter 08, The Road Home, in `OvertimePrototype`.

The embedded frames below are v16 references. The Batch 09 Play Mode comparison is in `Builds/v27-Garage-09/Review.html` on the development PC. Android display and performance measurements are still pending.

![Ayaan crouches on the near side of a vehicle as a Walker passes in the rear lane](References/V16_Aisle.png)

## Playing the chapter

| Save | Route | Controls |
| --- | --- | --- |
| 11 · Parking | Check B-12, inspect the open bag at B-10 and select the wire, then solve the door lock at B-12. Clear the battery and signal puzzles. | Tap DOWN to crouch, STAND to rise. Keyboard uses the down arrow. RUN or Shift is loud. Use E, Space or the contextual button at the driver's door. |
| 12 · Ignition | The initial engine start is complete. Check the booth, look for the security ID by B-14, then return to the reader. | Tap CHECK, INSPECT and SWIPE ID at their respective locations. Drag the sliders along their rails. CLOSE or Q retains progress during this attempt. Undo uses Z and reset uses R. |
| 13 · Exit gate | The barrier is open. Retreat left to B-12, watching which way Walkers face. | Enter the car and press START ENGINE + LIGHTS or Enter. The remaining escape is cinematic. |

Retry restores the checkpoint's starting conditions. At 11 all access steps are pending. At 12 the car lock, ignition and battery are complete, and the booth search is pending. At 13 both doors and the parking gate are already unlocked. There are no new save keys or checkpoint numbers.

## Movement and distractions

Seven Walkers patrol the far lane. Crouch on the camera side of a vehicle or stay behind a pillar. Gaps still expose Ayaan. IN COVER can appear alongside SEARCHING or INVESTIGATING while nearby Walkers check a location. They remember where Ayaan was seen or heard. A cover label does not clear their search.

Optional wheel trims are at B-01, B-07, B-13 and B-15. Use PICK UP, then AIM, with the action button or E / Space. Choose THROW LEFT or THROW RIGHT with a fresh tap, A / D or an arrow. KEEP or Q cancels aim without spending the trim. Only one can be carried at a time. Aiming leaves the patrol live. A throw makes noise on landing, and the trim stays on the floor. Nearby Walkers can turn to investigate, but active pursuit or fresh exposure can override it.

## Car lock, battery and gate

At B-12 choose USE WIRE. Steer the tip with the on-screen directions, adjacent channel taps, arrow keys or WASD. Brass catches turn green in any order. Backtracking retracts the wire without resetting catches. OUT only releases the door after all three are raised. Patrols hold during this untimed close-up. BACK or Q returns to the garage and retains the path for this attempt.

After the first start, the booth must be checked before the pass becomes available. Patrols remain active while exploring. Use INSPECT beside the pile at B-14 and select the ID. Both searches show six items. Tap an item or use 1–3 for the upper row and 4–6 for the lower row. Wrong choices give a short observation. CLOSE or Q exits without collecting anything. Like the wire puzzle, these close-ups hold patrols until closed. The reader grants entry to the booth and the gate bolt is still a separate puzzle.

![Dashboard with a weak battery and four active accessory loads](References/V16_Power.png)

The battery display shows fictional units. Toggle a switch by tapping its row or pressing 1–4. The white line on the meter is the ignition reserve. Pressing IGNITION LINK too early leaves the power available for another attempt.

Once there is sufficient reserve, press IGNITION LINK or Enter. Follow each of the three lettered tracks from left to right. Each block cycles straight, exchange the upper pair, exchange the lower pair. Tap its column or press its number. Q or BATTERY returns to the accessory page and keeps the selectors. Match A, B and C to the labelled sockets and confirm START ENGINE or Enter. A mismatch can be corrected without losing the wiring. See [difficulty tuning](DIFFICULTY_SYSTEM.md) for the three layouts.

![Active patrol outside the booth during the five-by-five mechanical lock](References/V16_Outside.png)

The amber bolt must reach the stop on the right. The two round pins cannot move. Each drag is one move, regardless of distance. The Editor solver verifies minimums of four, seven and eight moves on Easy, Medium and Hard. The runtime includes no automatic solution.

## Escape

![Ayaan drives past abandoned vehicles as three infected chase the sedan](References/V16_Drive.png)

Three Walkers respond at staggered times to the first start. The beam follows the accessory switch and goes dark with the motor. The gate motor then pulls the Walkers towards the exit, giving Ayaan an opening to double back. On return the lock caption follows seating and door closure. The second start intentionally turns on the lights and waits for the responding Walker to reach the window. The sedan passes in front of the booth. The car climbs the ramp and the scene changes to a view through the windscreen.

| Sequence | Play Mode frames |
| --- | --- |
| Arrival and car entry | [Lift](References/V16_Arrival.png) · [B-12](References/V16_B12.png) · [Door](References/V16_Door.png) · [Cabin](References/V16_Cabin.png) |
| Security booth | [Exterior](References/V16_Booth.png) · [Bolt released](References/V16_Released.png) · [Barrier up](References/V16_Gate.png) |
| Escape | [Surrounded](References/V16_Surrounded.png) · [Ramp](References/V16_Ramp.png) · [City street](References/V16_City.png) · [The Road Home](References/V16_Next.png) |

## Repeating the checks

Open the OvertimePrototype scene in Unity 6000.3.29f1. Use a fresh Play session for each Editor menu command. The reviews use test progress or disable normal saving.

- **CLOCK OUT → Check The Last Exit** exercises both throws, the bag, wire lock, booth ID, two dashboard panels, shutter bolt, engine responses, lock timing and booth crossing muted. It uses virtual touchscreen and keyboard events, enumerates signal routings, solves the bolt by breadth-first search and tests exposed captures and retries at all three garage checkpoints. Read `ClockOut.Editor.GarageReview.Status`.
- **CLOCK OUT → Check difficulty** exercises all three modes, including the route without throwing a trim.
- **CLOCK OUT → Check lobby escape** starts earlier and reaches the basement through the real elevator route. Read `ClockOut.Editor.LobbyReview.Status`.
- **CLOCK OUT → Check and record opening** exercises the opening, settings, campaign progression and reload with a separate review profile. Read `ClockOut.Editor.ShiftReview.Status`.

The routes advance simulation directly for locomotion and waiting. Their timing cannot be used to estimate device frame rate or first-time completion time. See [test report](TEST_REPORT.md) and [open issues](KNOWN_ISSUES.md).
