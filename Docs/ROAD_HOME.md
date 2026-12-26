# Level 07 • The Road Home

Ayaan has driven the silver sedan out of the basement. The existing ramp escape and title lead straight into the driver's seat. The chapter ends with Ayaan alive in the wreck. The family's fate is unresolved.

The Editor revision after v17 changes the pursuit and final crash. The v18 APK includes these changes.

![An infected runner leaves the sidewalk in Gulberg](References/Greenbelt_RoadCockpit.png)

## Driving the route

Hold left or right to steer and up to accelerate. Down applies the brake. A/D and W/S also work. On a landscape phone use the left pair for steering and hold ACCEL or BRAKE with the other thumb. The steering returns when released. The number on the centre console is speed in km/h. The top left shows body health and glass damage. The district bar tracks active driving time.

| Active time | District | What to watch |
| --- | --- | --- |
| 0–15 s | Gulberg | Start at 45 km/h. Ease around the first wreck and leave space to move back. |
| 15–30 s | Mall Road | Watch for pedestrians alongside the damaged vehicles. |
| 30–45 s | Hospital District | More pairs of obstacles narrow the route. A clear lane remains. |
| 45–60 s | Canal Road | Smoke, traffic and glass damage make it harder to read the next gap. |

At **40 km/h or below**, a nearby runner can reach the front of the car. A first grip needs at least 2.5 seconds. Further grips need at least 2.05 seconds each and an attacker in reach. Every grip increases drag. Accelerate **above 40 km/h** before the fourth grip to throw them off. At four the engine cannot overcome the drag and eventually stalls. A stall ends the attempt. If a wreck stops the car, steer during rollback and accelerate into the gap.

| Save | Restore behavior |
| --- | --- |
| 14 • Road Home | Start at the garage exit with a clear windshield and undamaged car. |
| 15 • Midtown | The game serializes the road, vehicle, actors and remaining time at 30 seconds. It defers an unsafe save until clear. A failure restores the captured state. |

After 3,600 active steps a surviving driver encounters a runner who hits the windshield even on a clean route. The driver sees the truck too late, swerves left across the planted verge and hits a tree. This crash counts as story success. PLAY AGAIN starts at slot 14. The tree impact and the overrun failure have separate outcomes.

## Play Mode evidence

These are 1920 × 840 Editor captures from the current automated tests. The opening image shows the new pavement approach. The accelerator recovery and four-grip failure are separate attempts. Device validation is pending.

### Grips and acceleration

![First attacker on the windshield](References/Greenbelt_RoadHood1.png)

![Accelerating above 40 km/h dislodges the attacker](References/Greenbelt_RoadShed.png)

![A second attacker grabs on as speed drops](References/Greenbelt_RoadHood2.png)

![A third contact reduces the view further](References/Greenbelt_RoadHood3.png)

![Four attackers stall the engine](References/Greenbelt_RoadHood4.png)

### Canal Road and the ending

![The planted verge along Canal Road](References/Greenbelt_RoadCanal.png)

![A runner crosses ahead at the end of the drive](References/Greenbelt_RoadRunner.png)

![The last runner hits the front windshield](References/Greenbelt_RoadStrike.png)

![The truck comes into view as Ayaan brakes](References/Greenbelt_RoadBlockade.png)

![Ayaan crosses onto the green belt](References/Greenbelt_RoadBelt.png)

![The car stops at the tree before the truck](References/Greenbelt_RoadCrash.png)

### Lift and maintenance corrections

Ayaan faces the doors while resting against the rear wall during both descents. Nine sofas use their original proportions with the feet aligned to the floor. The crouching route and patrol lanes are unchanged.

![Ayaan rests facing the doors on the first descent](References/Greenbelt_LobbyRest.png)

![Ayaan remains upright on the return trip](References/Greenbelt_LobbyReturnRest.png)

![The first grounded sofa beside the lift](References/Greenbelt_LobbyFloor02.png)

![Maintenance cover near the glass](References/Greenbelt_LobbyNoise.png)

## Reproducing the checks

1. Open `Assets/Scenes/OvertimePrototype.unity`. In a fresh Play session use **CLOCK OUT → Check The Road Home**. Check `ClockOut.Editor.RoadReview.Status` for PASS. Local captures go to `Library/ArtReview/Road*.png`.
2. In another fresh session use **Check lobby escape** for the muted route from Level 04 to the Level 07 ending. Use **Check and record opening** separately for the campaign and save replay. Wait for each run to complete before exiting Play Mode.
3. For a device pass, compare the garage handoff, two-thumb turns, safe-area layout, readability with audio muted, emergency braking, warm and cold checkpoint reloads and terminal story screen. Record model, Android version, frame times, peak memory and heat over repeated runs. Keep the previous APK.

## Implementation map

- `RoadRun.cs` handles the fixed-step simulation, contact tests, pursuit and cinematic phases. `RoadSequence.cs` connects the runtime camera, existing effects, menus and saves.
- `RoadCity.cs` builds and reuses perspective mesh batches. `RoadLight.shader` handles lighting and wet road effects. The cabin, steering, dashboard, cracks and inputs are in `RoadCockpit.cs`.
- `Overtime.cs`, `OfficeHud.cs`, `ShiftMenu.cs` and `ShiftProfile.cs` connect the garage, retries and load slots. `Assets/Editor/RoadReview.cs` contains the automated driver and fixtures. `GarageReview.cs`, `LobbyReview.cs` and `ShiftReview.cs` cover sequence integration.
