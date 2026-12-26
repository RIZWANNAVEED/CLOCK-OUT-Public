# Campaign difficulty

New Game keeps the existing overwrite confirmation. Choose a card with touch or the arrow keys and Enter, then Confirm. Back returns to the title. Medium is preselected on every visit. The same picker follows Restart Story in the credits. Continue, Load Game and retries never ask for another choice.

## Tuning

Edit `Assets/Scripts/Difficulty.cs`. Columns below follow the argument order of `Pick`. Use the existing authored value as the middle argument. The mode changes only before a new opening or when loading a profile. Never scale frame time, controller input or the cinematic clock.

| Encounter | Easy | Medium (v22) | Hard |
| --- | --- | --- | --- |
| Ordinary patrol and pursuit | 0.80× | 1× | 1.15× |
| Sight range / noise sensitivity | 0.75× / 0.70× | 1× / 1× | 1.25× / 1.30× |
| Search memory | 0.65× | 1× | 1.50× |
| Scripted pursuit reaction | 1.50× | 1× | 0.65× |
| Attack preparation | 1.40× | 1× | 0.75× |
| Overtime | 52.5 s, three straight rows | 35 s, original paths | 26.25 s, nested routes |
| Blind Spot | Named desk and retry help | Original register and code | Read the current night slip in A then B order, ignore expired day records |
| Power Failure | Named desk after gate, 2.25 s turn | Manual search, 3 s | Neutral drawer text, 3.6 s turn |
| Rescue cabinet travel per stroke | 1.33× | 1× | 0.83× |
| Grille tolerance / switch sync | 1.4× / 4.2 s | 1× / 3 s | 0.75× / 2.25 s |
| Sana presses / deadline | 3 / 10 s | 5 / 7.3 s | 7 / 6.8 s |
| Trolley / B / defend presses | 10 / 3 / 7 | 15 / 4 / 10 | 20 / 5 / 14 |
| Alarm half-angle | 41° | 29° | 22° |
| Relay minimum moves | 1–2, optional next press | 3–5, v22 hint | 6–7, rule hint |
| Detour speaker / terminal | 21 s / 2.625 s | 16 s / 3.5 s | 12 s / 4.2 s |
| Battery reserve / bolt minimum moves | 50 / 4 | 70 / 7 | 86 / 8 |
| Driving row interval / collision damage | 1.18× / 0.65× | 1× / 1× | 0.94× / 1.23× |
| Driving collision half-width / rider delay | 0.70 m / 1.40× | 0.88 m / 1× | 0.96 m / 0.88× |
| Run spacing / infected approach | 1.25× / 0.85× | 1× / 1× | 0.85× / 1.15× |
| Dodge prompt / collision radius | 21.6 m / 0.39 lane | 16 m / 0.50 lane | 12.8 m / 0.59 lane |
| Wreck / break free / climb presses | 3 / 3 / 7 | 4 / 5 / 10 | 6 / 7 / 14 |
| Break free / climb deadline | 6.3 s / 12 s | 4.5 s / 9 s | 4.1 s / 8 s |
| Chapter 10 bedroom | 6 separate Open actions | 6 separate Open actions | 6 separate Open actions |

## Storage

`ShiftProfile.difficulty` is an optional string inside the existing JSON. Only exact Easy and Hard values opt into alternate tuning. A missing or invalid value selects Medium. The selected card stays in the menu until confirmation. The active setting is ready before the opening creates gameplay. The profile commits at the existing hidden-desk handoff with the new access slip and key, preserving unlocked checkpoints. When changing mode, a new story invalidates the old road snapshot because it contains obstacles from a different layout. Original slot numbers 1–24 and completion 25 stay intact. Editor automation uses `ClockOut.Overtime.1.test`.

## Fairness and exceptions

- Office vision keeps the original occlusion predicates, cover entry witnesses and reach tests. Easy adds 240 ms of continuous exposure before ordinary office or garage sight acquisition. Hard retains immediate v22 detection, extends sensory range, searches the last target longer and returns cautiously. Deliberate telephone, bell, scanner, alarm and story investigations retain authored routes. Office phone lures hold attention for 3.75 / 3 / 4.5 seconds. Shortening the Easy lure to 1.95 s let a returning Walker catch Ayaan after collecting the first desk key at 24 Hz. Neither speed nor difficulty expands physical reach.
- The portable cabinet screens direct vision on Easy and Hard. On Hard the extra pushes demand short bursts with time to dissipate noise. The lift keeps the 0.22 s recoil displacement in all modes. Scaling it made successive Easy presses miss. Attack preparation and post-escape recovery are separate.
- Chapter 04 uses Pack only before the grab. After the last Push, the attacker staggers for 0.84 s. StairPace sets the lead pursuit speed to 3.85 / 3.98 / 4.06 m/s against a sprint of 4.1 m/s. StairGap sets the recoil target to 3.30 / 2.90 / 2.55 m behind Sana. StairRecovery limits the initial approach for 1.15 / 0.95 / 0.81 s. Keep the lead pursuer in frame and check both stopping and running after tuning. Door depth, protected sofa positions and checkpoint posture are identical across modes.
- The relay generator uses the existing 512-state distance table. The Editor independently enumerates switch masks. The garage starts use prevalidated slider positions. Recheck shortest paths in the Editor after editing pins or rails. No new runtime solver is needed.
- Letting the PA expire with storage open on Hard lets the infected leave. Use the speaker again to recover. A closing shutter still waits for clearance. Maintenance pursuit uses 3.02 / 3.55 / 3.57 m/s against a 3.6 m/s sprint. Garage memory pursuit caps at 3.79 m/s against 3.86 m/s.
- Chapter 08 retains the 3,600 gameplay ticks and final tree collision. Chapter 09 keeps the same 620 m trip. Scaled courses are cached once. The prompt, closing speed, lane tolerance and spacing work together. Avoid adding another input delay or multiplying the runner speed. The climb and struggle deadlines give extra margin over a simple 0.75× timer on Hard.
- For a balance pass use a fresh OvertimePrototype Play session and **CLOCK OUT → Check difficulty**. The review uses virtual touch and keyboard devices, mutes output, checks the original checkpoint IDs and writes screenshots to `Library/ArtReview/Difficulty*.png`. Keep the original Medium checks in separate sessions. Review phone ergonomics on hardware before packaging.

## Source map

All names below are C# files under `Assets/Scripts`.

| Area | Files |
| --- | --- |
| Configuration and lifetime | Difficulty (new), ShiftMenu, ShiftProfile, Overtime |
| Office and gates | OfficeEncounter, OfficeHud, AccessCircuit, AccessDisplay, PowerGate, GateDisplay |
| Rescue | RescueRun, RescueCompanion, RescuePanel |
| Lobby, lift and maintenance | LobbyEncounter, LobbyPanel, LiftEncounter, LiftStage, Detour |
| Garage and driving | Garage, GaragePanel, ParkingLock, RoadRun |
| Street | HomeRun, HomeStage, HomePanel, ChaseRoad |

The current house chapter uses the same letter, reaction and door timing in every mode. The former bedroom pressure bands were removed.

Editor coverage lives in `Assets/Editor/DifficultyReview.cs` and the existing Access, Finale, Garage, Home, Lobby, Relay, Rescue and Shift review scripts. The scripted Hard route waits for the last sofa gap, retreats quietly to the bell and spaces out cabinet pushes to control noise. The Medium route retains its original press targets and puzzle assertions.
