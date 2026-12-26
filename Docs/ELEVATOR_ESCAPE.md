# CLOCK OUT • Level 04 • Lobby and elevator

## Route and Editor frames

The lobby is powered. Approach the damaged entry scanner. Hold DOWN to crouch and move behind sofas. Watch patrols before crossing a gap. Running in the open causes pursuit. Return to the delivery cart, grab with UP and tap another 15 times. Get behind the nearby sofa and let all five Walkers pass.

[Quiet approach](References/V13_Crouch.png) · [Scanner and override](References/V13_Damage.png) · [Trolley](References/V13_Push.png) · [Glass impact](References/V13_Glass.png) · [Cover](References/V13_Passing.png)

Take the emergency key from reception. Retreat to the sofa on the left as the keys fall. The mechanical alarm still needs three correct presses. Leave the room during the four-second delay and let the Walkers pass. Unlock the main entrance and walk through.

[Drawer](References/V13_Key.png) · [Key spill](References/V13_Spill.png) · [Dial](References/V13_Dial.png) · [Alarm](References/V13_Ringing.png) · [Manual lock](References/V13_Override.png)

The powered lift has a faulty external call circuit. Use CALL, move left to PANEL and toggle the switches to ON. Each press flips its switch and all orthogonal neighbours. RESET restores the original state. Closing the panel retains progress in this attempt. Return to the call button after repair and call manually.

[Stairwell](References/V13_Stairs.png) · [Fault](References/V13_Fault.png) · [Relays](References/V13_Relays.png) · [Restored](References/V13_Restored.png) · [Arrival](References/V13_Arrival.png)

Move right into the lift. Tap B four times, then use ten distinct SPACE or PUSH presses. A short recovery prevents double hits. Failure restores checkpoint 7. The final shot reaches parking level B. Level 05 gameplay is outside this release.

[B panel](References/V13_BasementButton.png) · [Shove](References/V13_Defense0.png) · [Kick](References/V13_Defense1.png) · [Strike](References/V13_Defense2.png) · [Brace](References/V13_Defense3.png) · [Descent](References/V13_Descent.png) · [Basement](References/V13_Basement.png)

## Implementation

- LobbyStealth and LobbyEncounter handle visibility, movement, narrative lines and distraction states.
- OfficeEncounter, OfficeSound and CharacterMotion integrate pursuit, quiet movement, reactions and defense.
- LiftEncounter contains the elevator states and relay board. Breadth-first distances from all ON define the shortest solution length. Only distances 3–5 are used.
- LiftStage, LobbyStage, LobbyPanel, AccessCircuit, AccessDisplay and GateDisplay present the environments, interaction panels and sound cues.
- OfficeHud, Overtime, ShiftMenu and ShiftProfile connect mobile and keyboard input with the three Level 04 saves. Slot 5 begins the lobby, 6 resets the landing and 7 restores the lift ready to call. A landing restart generates a new board. Continuous puzzle edits are held in memory only.
- Editor tests live in RelayReview, LobbyReview and ShiftReview. The automated solution helper is Editor-only.
