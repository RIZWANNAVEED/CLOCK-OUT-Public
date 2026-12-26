# Level 06 • The Last Exit

Ayaan leaves the lift in the basement, finds his car and discovers that the parking gate has jammed. This is a playable chapter in `OvertimePrototype`. The next chapter is a title card.

These frames were captured in Unity Play Mode at 1920 × 840 on the automated route. They show the running game, including the illustrated cockpit and street inserts. Android display and performance measurements are still pending.

![Ayaan crouches on the near side of a vehicle as a Walker passes in the rear lane](References/V16_Aisle.png)

## Playing the chapter

| Save | Route | Controls |
| --- | --- | --- |
| 11 · Parking | Leave the lift and read the overhead bay signs. Watch the gaps between cars. | Tap DOWN to crouch, STAND to rise. Keyboard uses the down arrow. RUN or Shift is loud. Use E, Space or the contextual button at the driver's door. |
| 12 · Ignition | The initial engine start is complete. Go right to the booth. A red beacon marks the jammed gate. | Tap BOOTH. Drag the sliders along their rails. CLOSE or Q retains progress during this attempt. Undo uses Z and reset uses R. |
| 13 · Exit gate | The barrier is open. Retreat left to B-12, watching which way Walkers face. | Enter the car and press START ENGINE or Enter. The remaining escape is cinematic. |

## Battery and gate

![Dashboard with a weak battery and four active accessory loads](References/V16_Power.png)

The battery display shows fictional units. Toggle a switch by tapping its row or pressing 1–4. The white line on the meter is the ignition reserve. Pressing START ENGINE too early leaves the power available for another attempt.

![Active patrol outside the booth during the five-by-five mechanical lock](References/V16_Outside.png)

The amber bolt must reach the stop on the right. The two round pins cannot move. Each drag is one move, regardless of distance. The Editor solver verified a minimum of seven moves. The runtime includes no automatic solution.

## Escape

![Ayaan drives past abandoned vehicles as three infected chase the sedan](References/V16_Drive.png)

The first start draws the infected to the sedan. The barrier motor pulls them towards the exit, giving Ayaan an opening to double back. On the second start the window encounter waits for the pursuing Walkers to arrive. The car climbs the ramp and the scene changes to a view through the windscreen.

| Sequence | Play Mode frames |
| --- | --- |
| Arrival and car entry | [Lift](References/V16_Arrival.png) · [B-12](References/V16_B12.png) · [Door](References/V16_Door.png) · [Cabin](References/V16_Cabin.png) |
| Security booth | [Exterior](References/V16_Booth.png) · [Bolt released](References/V16_Released.png) · [Barrier up](References/V16_Gate.png) |
| Escape | [Surrounded](References/V16_Surrounded.png) · [Ramp](References/V16_Ramp.png) · [City street](References/V16_City.png) · [The Road Home](References/V16_Next.png) |

## Repeating the checks

Open the OvertimePrototype scene in Unity 6000.3.29f1. Use a fresh Play session for each Editor menu command. The reviews use test progress or disable normal saving.

- **CLOCK OUT → Check The Last Exit** runs the garage muted, checks the lock with a breadth-first search, injects touchscreen events and forces exposed captures and retries at each garage checkpoint. Read `ClockOut.Editor.GarageReview.Status`.
- **CLOCK OUT → Check lobby escape** starts earlier and reaches the basement through the real elevator route. Read `ClockOut.Editor.LobbyReview.Status`.
- **CLOCK OUT → Check and record opening** exercises the opening, settings, campaign progression and reload with a separate review profile. Read `ClockOut.Editor.ShiftReview.Status`.

The routes advance simulation directly for locomotion and waiting. Their timing cannot be used to estimate device frame rate or first-time completion time. See [test report](TEST_REPORT.md) and [open issues](KNOWN_ISSUES.md).
