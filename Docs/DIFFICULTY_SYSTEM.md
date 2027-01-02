# Campaign difficulty

**[v31](PROJECT_STATUS.md)**

For chapter 04 see [No Way Down tuning](NO_WAY_DOWN.md#tuning). Its six settings cover PA starts, latch time, downpours, gust warning, grip time and breach lead. All three modes share the speaker order and four-second solution.

The parking booth scale is visual on every difficulty. Detection, interaction ranges, search order and checkpoint rules are unchanged.

New Game keeps the existing overwrite confirmation. Choose a card with touch or the arrow keys and Enter, then Confirm. Back returns to the title. Medium is preselected on every visit. The same picker follows Restart Story in the credits. Continue, Load Game and retries never ask for another choice.

## Pause changes · Batch 13

Pause → Difficulty opens the existing picker on the saved selection. Use the same cards, arrows, Enter, touch and Confirm as New Game. Escape or Back discards the selection and returns to Pause. Confirm stays paused and writes only the mode preference into the existing profile. It does not start a new story, reroll the access slip or clear the road snapshot. Continue and Load use that saved preference.

The pause label shows the active mode and any pending choice. Confirming the active mode cancels a pending change. Overtime checks safety at confirmation and before resumed gameplay updates. It applies the preference before constructing a new encounter on retry or transition.

- Ordinary unoccupied office play can change immediately. Open panels, active wire timers, chases, lures, trolley pushes and lift defence retain their current rules. Unseen wiring and relay layouts can use the new difficulty. Accessed relay boards keep their state.
- The Rescue uses quiet scenes and protected escort positions. Detour and garage changes wait for cover outside interactions or a fresh encounter.
- Driving retains its live obstacle layout until retry, reload or transition. A saved road snapshot keeps already placed obstacles. Sprint rows and ongoing struggles remain stable. The pre-climb gate scene and residential run are safe points. The ending has no difficulty-dependent timing.

## Tuning

Edit `Assets/Scripts/Difficulty.cs`. Columns below follow the argument order of `Pick`. Use the existing authored value as the middle argument. Keep live switching rules in Overtime.CanRetune. Never scale frame time, controller input or the cinematic clock.

| Encounter | Easy | Medium (v22) | Hard |
| --- | --- | --- | --- |
| Ordinary patrol and pursuit | 0.80× | 1× | 1.15× |
| Sight range / noise sensitivity | 0.75× / 0.70× | 1× / 1× | 1.25× / 1.30× |
| Search memory | 0.65× | 1× | 1.50× |
| Scripted pursuit reaction | 1.50× | 1× | 0.65× |
| Attack preparation | 1.40× | 1× | 0.75× |
| Overtime | 52.5 s, three straight rows | 35 s, original paths | Two randomized boards, 5 × 5 then 6 × 6, 26.25 s each |
| Blind Spot | Named desk and retry help | Original register and code | Read the current night slip in A then B order, ignore expired day records |
| Power Failure | Named box and key desks, 2.25 s turn | Supervisor clue and manual box key search, 3 s | Search for both the box and its key, 3.6 s turn |
| Rescue cabinet travel per stroke | 1.33× | 1× | 0.83× |
| Grille tolerance / switch sync | 1.4× / 4.2 s | 1× / 3 s | 0.75× / 2.25 s |
| Sana presses / deadline | 3 / 10 s | 5 / 7.3 s | 7 / 6.8 s |
| Trolley / B / defend presses | 10 / 3 / 7 | 15 / 4 / 10 | 20 / 5 / 14 |
| Alarm half-angle | 41° | 29° | 22° |
| Relay minimum moves | 1–2, highlight one switch | 3–5, outline the affected pattern and count red/green changes | 6–7, adjacency rule only |
| Detour PA / restart after alignment | 21 s / 2.625 s | 16 s / 3.5 s | 12 s / 4.2 s |
| Floor 02 left and right sensors | −2, −2 · 2 steps | −3, +1 · 3 steps | +5, −1 · 5 steps |
| Battery reserve / bolt minimum moves | 50 / 4 | 70 / 7 | 86 / 8 |
| Ignition blocks / minimum taps | 2 / 1 | 3 / 3 | 4 / 4 |
| Driving row interval / collision damage | 1.18× / 0.65× | 1× / 1× | 0.94× / 1.23× |
| Driving collision half-width / rider delay | 0.70 m / 1.40× | 0.88 m / 1× | 0.96 m / 0.88× |
| Run spacing / infected approach | 1.25× / 0.85× | 1× / 1× | 0.85× / 1.15× |
| Base dodge prompt / collision radius | 21.6 m / 0.39 lane | 16 m / 0.50 lane | 12.8 m / 0.59 lane |
| Wreck / break free / climb presses | 3 / 3 / 7 | 4 / 5 / 10 | 6 / 7 / 14 |
| Break free / climb deadline | 6.3 s / 12 s | 4.5 s / 9 s | 4.1 s / 8 s |
| Chapter 11 bedroom | 6 separate Open actions | 6 separate Open actions | 6 separate Open actions |

## Storage

`ShiftProfile.difficulty` is an optional string inside the existing JSON. Only exact Easy and Hard values opt into alternate tuning. A missing or invalid value selects Medium. The selected card stays in the menu until confirmation. The active setting is ready before the opening creates gameplay. The profile commits at the existing hidden-desk handoff with the new access slip and key, preserving unlocked checkpoints. When changing mode, a new story invalidates the old road snapshot because it contains obstacles from a different layout. Original slot numbers 1–24 and completion 25 stay intact. Editor automation uses `ClockOut.Overtime.1.test`.

## v27 Batch 04 · shared stealth

- A sound gives an investigation point. Direct vision or close physical contact permits pursuit. On losing sight, a Walker checks the last known location. Patrol.Sweep controls local movement around a fixed point. Phone searches retain their authored duration. A witnessed office desk entry remains dangerous.
- In Rescue, the cabinet screens direct sight in all modes. Loud pushes and running still draw attention. Patrol searches stay within the assigned lane. The scripted chase has its own rules.
- LobbyStage places the sofa art using LobbyStealth's SeatSize and SeatOffset. Re-measure ServiceKit cell 8 if the art changes. A crouched actor is screened behind a backrest. Standing exposes the head. Grabs require a clear interval between actors throughout the windup. Ordinary sight takes at least 0.17 s times Reaction and open contact takes 0.23 s times Attack. Adjacent reception sofa centres are 3.04 units apart, leaving about 0.45 units between opaque backs. The lobby uses 1.08 times base patrol pace and 0.78 times base pace when patrolling a diversion. A trolley crash, key spill or bell assigns separate search positions. After searching, Walkers patrol near the diversion until the next event or release. A witnessed crouch cannot pin a Walker to a sofa through the bell.
- On the Detour, ordinary footsteps or running near sealed storage raise agitation. Crouch-walking stays below threshold. The four contained actors strike in staggered phases. Their response fades after 2.1 s times Search plus recovery. A separate sentinel follows the last heard glass disturbance.
- Set `LandingDrive` and `LandingTrim` in Difficulty. The left reading is their sum and the right reading is drive minus trim. Keep the absolute values of the two readings within six ticks. Every step is reversible. Easy suggests the next adjustment, Medium explains the two controls and Hard gives the technical rule. Closing the panel holds the current pair. Retry rebuilds it from the selected mode.
- In the garage a last sighting persists for 1.9 s times Search. The HUD can report both cover and a nearby search. Physical contact requires an exposed gap. Engine and escape staging remain scripted.

## Fairness and exceptions

- Office vision keeps the original occlusion predicates, cover entry witnesses and reach tests. Easy adds 240 ms of continuous exposure before ordinary office or garage sight acquisition. Hard retains immediate v22 detection, extends sensory range, searches the last target longer and returns cautiously. Deliberate telephone, bell, scanner, alarm and story investigations retain authored routes. Office phone lures hold attention for 3.75 / 3 / 4.5 seconds. Shortening the Easy lure to 1.95 s let a returning Walker catch Ayaan after collecting the first desk key at 24 Hz. Neither speed nor difficulty expands physical reach.
- On Hard the extra cabinet pushes demand short bursts with time to dissipate noise. The lift keeps the 0.22 s recoil displacement in all modes. Scaling it made successive Easy presses miss. Attack preparation and post-escape recovery are separate.
- Chapter 04 uses Pack only before the grab. After the last Push, the attacker staggers for 0.84 s. StairPace sets the lead pursuit speed to 3.85 / 3.98 / 4.06 m/s against a sprint of 4.1 m/s. StairGap sets the recoil target to 3.30 / 2.90 / 2.55 m behind Sana. StairRecovery limits the initial approach for 1.15 / 0.95 / 0.81 s. Keep the lead pursuer in frame and check both stopping and running after tuning. Door depth, protected sofa positions and checkpoint posture are identical across modes.
- The wire cutaway and security ID search are the same across modes. The starter circuit uses `IgnitionGates` when the garage starts. Each block cycles straight, upper swap, lower swap. The signature is a permutation of A/B/C. GarageReview enumerates the 9, 27 or 81 configurations and checks minimum taps before confirming the link through gameplay. Keep the three signatures and control layout in sync if tuning gate count.
- A thrown wheel trim travels up to 5.8 units on the near lane. The initial reach of the noise is 10 units times Hearing. A nearby Walker investigates for up to 5.6 seconds times PhoneSearch. Seeing Ayaan or hearing a louder sprint takes priority. The first engine response uses Reaction and Chase. The second waits for physical arrival before the vehicle moves.
- The relay generator uses the existing 512-state distance table. The Editor independently enumerates switch masks. The garage starts use prevalidated slider positions. Recheck shortest paths in the Editor after editing pins or rails. No new runtime solver is needed.
- Letting the PA expire with storage open on Hard lets the infected leave. Use the speaker again to recover. A closing shutter still waits for clearance. Maintenance pursuit uses 3.02 / 3.55 / 3.57 m/s against a 3.6 m/s sprint. Garage memory pursuit caps at 3.79 m/s against 3.86 m/s.
- Chapter 08 retains the 3,600 gameplay ticks and final tree collision. Chapter 09 keeps the 620 m trip and builds from 4.65 to 6.55 m/s before fatigue. Double-tap or swipe for each lane. HomeRun.Warning uses the larger of the base distance and 2.05 seconds of travel for paired rows or 1.42 seconds for singles. The opening eight metres teach the inputs. Only the next hazard is signalled. Run HomeReview.Lanes at each difficulty before changing pace, spacing or the 0.72 second tap window. Scaled courses are cached once. The prompt, closing speed, lane tolerance and spacing work together. Keep the warning distance coupled to the actual speed. The climb and struggle deadlines give extra margin over a simple 0.75× timer on Hard.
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
