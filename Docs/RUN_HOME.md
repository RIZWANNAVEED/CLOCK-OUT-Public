# CLOCK OUT · Chapter 09 · The Run Home

**[v29](PROJECT_STATUS.md)**

The wreck phone lure keeps its sound. During the run the third distinct solid obstacle impact triggers capture. Check rear pursuit and recovery after retry.

## v27 Batch 11

The Chapter 08 crash leads to three warm memories and a strike against the windshield. Four infected surround the damaged car and peel away at different times as Ayaan throws the ringing phone. The 1% battery dies. The driver still has to force the door and run.

| Action | Keyboard | Touch |
| --- | --- | --- |
| Throw the ringing phone | Space | Distract |
| Force the damaged door | Separate Space presses | Force Door |
| Move one lane | Tap Left or Right twice | Tap the same arrow twice or swipe once horizontally |
| Cross two lanes | Four taps in the same direction | Four taps or two separate swipes |
| Break free | Separate Space presses | Break Free |
| Scale the brick wall | Tap Up repeatedly | Climb |
| Run inside the society | Hold Left or Right | Hold the corresponding arrow |
| Pause | Escape | II |

The first directional tap shifts Ayaan's weight. A second tap within 0.72 seconds commits the lane change. Reversing direction replaces the pending tap. A timeout, passing a hazard or changing state clears it. A held arrow cannot auto-repeat. A swipe starts off the buttons and moves one lane once per touch. The countdown in the lane cue counts taps, while the white marker shows actual lateral position. Contact uses that position.

The 620 m route starts at 4.65 m/s and builds toward 6.55 m/s before fatigue, impact or capture penalties. The nominal stride length increases from 2.88 to 3.39 m. The runner loads the supporting foot, drives the opposite elbow, bends into lane changes and shortens his stride under fatigue. The rear view uses the existing skinned character. A separate sprite rig remains available for unsupported shaders.

Ayaan turns right at the society entrance while Canal Road continues ahead. The final turn begins at 606 m after the last possible hazard. The closed gate stays locked. Repeated Up or Climb inputs move Ayaan up the masonry beside it. One foot braces while the other seeks the next ledge. Ayaan gets over the wall, drops on the residential side and looks back through the bars at the pursuers. Hold Right to run the final 26 m. He slows over the last five metres and stops outside number 27 before [Chapter 10](THE_BROKEN_PROMISE.md).

| Mode | Force door | Break free | Climb |
| --- | --- | --- | --- |
| Easy | 3 | 3 in 6.3 s | 7 in 12 s |
| Medium | 4 | 5 in 4.5 s | 10 in 9 s |
| Hard | 6 | 7 in 4.1 s | 14 in 8 s |

The same slots restore the wreck (16), street run (17) and society gate before the climb (18). The house uses slot 23. The internal Gate and Walk state names remain for compatibility.

## Maintenance and validation

- `HomeRun.cs` owns hazards, warning distance, tap recognition, progression, recovery and retries. `Difficulty.cs` retains the existing spacing, hit tolerances and struggle counts. `HomePanel.cs` provides the cues and maps touch and keyboard input. `HomeSequence.cs` consumes each press once across simulation substeps.
- `RunningMan.cs` drives the 15-bone character. `RearStride.cs` is the fallback. `ChaseRoad.cs` stages the street, the turning camera and the side entrance. It reuses Chapter 08's textured attackers through `RoadCity.cs`. `HomeStage.cs` positions the four attackers, wall, foot targets, occlusion and neighbourhood. `CharacterStreet.cs` applies the wall contacts to the side-view rig.
- In a fresh OvertimePrototype Play session, run **CLOCK OUT → Check The Run Home**. Use **Check difficulty** in another session for all lanes across all modes. The local comparison gallery is at `Builds/v27-Run-11/Review.html`.
- **Record running preview** outputs a silent 30 fps Editor video of the wreck, early sprint, final hazards, driveway, wall and residential run. It simulates the middle section without recording it. The full review still exercises every row.

## Play Mode captures

**Historical v19 gallery.** The side camera, jump, slide and mid-run stills below document the earlier build.

### The crashed car

![The crashed car](References/V19_Wreck.png)

### Last charge

![Last charge](References/V19_Phone.png)

### Phone distraction

![Phone distraction](References/V19_Toss.png)

### Forcing the door

![Forcing the door](References/V19_Door.png)

### Crossing lanes

![Crossing lanes](References/V19_Dodge.png)

### Clearing a motorcycle

![Clearing a motorcycle](References/V19_Jump.png)

### Sliding under a shutter

![Sliding under a shutter](References/V19_Slide.png)

### Breaking a hold

![Breaking a hold](References/V19_Grab.png)

### Failed struggle

![Failed struggle](References/V19_Capture.png)

### Trip message

![Trip message](References/V19_Memory1.png)

### A memory of the children

![A memory of the children](References/V19_Memory2.png)

### The last 500 metres

![The last 500 metres](References/V19_Memory3.png)

### The locked society gate

![The locked society gate](References/V19_Gate.png)

### Climbing the iron bars

![Climbing the iron bars](References/V19_Climb.png)

### Pulling over the gate

![Pulling over the gate](References/V19_Vault.png)

### The infected at the gate

![The infected at the gate](References/V19_Landing.png)

### The playable walk

![The playable walk](References/V19_Lane.png)

### Outside number 27

![Outside number 27](References/V19_House.png)

### Chapter card

![Chapter card](References/V19_Complete.png)
