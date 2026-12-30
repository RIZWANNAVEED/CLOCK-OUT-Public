# CLOCK OUT • Chapter 05 • The Lobby and elevator

**[v29](PROJECT_STATUS.md)**

The lobby distraction stops at the lift. Door entry uses a low roller, closing uses a latch and reset uses a click. The deliberate PA distraction still uses the siren.

## Route and Editor frames

For current comparison frames open `Builds/v27-Lobby-07/Review.html` on the development PC. The V13 captures below document the earlier staging.

The lobby is powered. Approach the damaged entry scanner. Toggle DOWN to crouch and move behind sofas. Standing exposes Ayaan, but a Walker still needs an unobstructed route through a gap to grab him. Watch patrols before crossing a gap. Running in the open causes pursuit. Return to the delivery cart, grab with UP and make 10, 15 or 20 more distinct presses on Easy, Medium or Hard. Get behind the nearby sofa and let all five Walkers pass.

[Quiet approach](References/V13_Crouch.png) · [Scanner and override](References/V13_Damage.png) · [Trolley](References/V13_Push.png) · [Glass impact](References/V13_Glass.png) · [Cover](References/V13_Passing.png)

Open the drawer at reception after the last Walker clears the counter. Tap the key or press E to set the tray beside the brass desk bell. TAKE KEY is a separate action at the counter. It spills the other keys, calls the Walkers back and cues Ayaan's plan to use the red wall alarm. Retreat to the sofa on the left. The mechanical alarm still needs three correct presses. Reach cover during the four-second delay and let the Walkers pass. Unlock the main entrance and walk through. The opening reveals the same marble wall and reflected floor seen on the landing. The scanner door is already open, so Ayaan keeps his hands free during the crossing.

[Drawer](References/V13_Key.png) · [Key spill](References/V13_Spill.png) · [Dial](References/V13_Dial.png) · [Alarm](References/V13_Ringing.png) · [Manual lock](References/V13_Override.png)

The powered lift has a faulty external call circuit. Use CALL, move left to PANEL and toggle the switches to ON. Each press flips its switch and all orthogonal neighbours. RESET restores the original state. Closing the panel retains progress in this attempt. Return to the call button after repair and call manually.

[Stairwell](References/V13_Stairs.png) · [Fault](References/V13_Fault.png) · [Relays](References/V13_Relays.png) · [Restored](References/V13_Restored.png) · [Arrival](References/V13_Arrival.png)

Wait for the doors, then move right into the lift. Tap the brass B control beside Ayaan, use the HUD or press B on the keyboard. After 3/4/5 inputs the doors start to close. Use 7/10/14 distinct SPACE or PUSH presses. The nearest Walker takes the shove. A retreat into another Walker can transfer a weaker, delayed recoil through the queue. Recovery prevents double hits. Failure restores checkpoint 7 with the relay solved. The malfunction leads to Chapter 06, The Detour.

[B panel](References/V13_BasementButton.png) · [Shove](References/V13_Defense0.png) · [Kick](References/V13_Defense1.png) · [Strike](References/V13_Defense2.png) · [Brace](References/V13_Defense3.png) · [Descent](References/V13_Descent.png) · [Basement](References/V13_Basement.png)

## Chapter 06 · The Detour

1. **Floor 02, slot 8.** Use CCTV at the blue monitor and select 02. Open shutter A, trigger the PA, wait for 4/4 and close A once the threshold is clear. Open B to secure the route. Closing early can be corrected by opening A and calling the group again.
2. **Storage, slot 9.** Crouch-walk to pass quietly. Normal footsteps and running draw the trapped group to the grille. The fifth infected can hear loud steps on glass in the workshop. The fragments are fixed in both directions. Watch the noise indicator.
3. **Lift service, slot 10.** Use PANEL. The two signed gauges show the left and right offsets from floor 02. Use DRIVE −/+ (A/D or left/right) to lower or raise both. TRIM + (W or up) raises left and lowers right. TRIM − (S or down) reverses that. Press one step per tap. The green central ticks mark zero. A step beyond either rail is refused. All four adjustments have touch buttons.
4. **Restart.** Both readings must show 0. Tap RESTART or press Enter. During alignment, CLOSE or Q preserves the readings for this visit. Retry and Load Game restore the starting pair for the selected difficulty. Once the interlock engages, adjustments and close are disabled until power returns.
5. **Escape.** Sprint left, use ENTER at the lift, then B. The exterior shot holds until the doors cover the opening, then cuts inside. The original descent to slot 11 follows.

## Implementation

- LobbyStealth and LobbyEncounter handle visibility, movement, narrative lines and distraction states.
- OfficeEncounter, OfficeSound and CharacterMotion integrate pursuit, quiet movement, reactions and defense.
- LiftEncounter contains the elevator states and relay board. Breadth-first distances from all ON define the shortest solution length. The generator uses 1–2 moves on Easy, 3–5 on Medium and 6–7 on Hard. Optional hints identify the next switch on Easy, outline a shortest-path pattern and explain its colours on Medium, and give only the adjacency rule on Hard.
- LiftStage, LobbyStage, LobbyPanel, AccessCircuit, AccessDisplay and GateDisplay present the environments, interaction panels and sound cues.
- OfficeHud, Overtime, ShiftMenu and ShiftProfile connect mobile and keyboard input with the three Chapter 05 saves. Slot 5 begins the lobby, 6 resets the landing and 7 restores the lift ready to call. A landing restart generates a new board. Continuous puzzle edits are held in memory only.
- Editor tests live in RelayReview, LobbyReview and ShiftReview. The exhaustive subset check is Editor-only. Gameplay uses a 512-entry distance table and compares up to nine neighbours for a changed board.
