# CLOCK OUT • Level 08 • The Run Home

## v21 · The Broken Promise

The Run Home is now 09. Arrival leads to [10 The Broken Promise](THE_BROKEN_PROMISE.md). The earlier stopping point below is historical.

After the tree impact, Ayaan loses consciousness. Three warm family memories play before a strike against the windshield jolts him awake. His last distraction is the alarm on a phone with 1% battery. He forces his door open, outruns the infected, climbs the locked society gate and walks the last stretch home. The level stops outside number 27. Only his memories show his family. The dark room beyond the open door is deliberately unexplored.

## Controls

| Action | Keyboard | Touch |
| --- | --- | --- |
| Throw the ringing phone | Space | Distract |
| Force the damaged door | Four Space presses | Four taps on Force Door |
| Move across the street while running | Left or Right once per lane | Tap a direction |
| Break a hold | Five Space presses within 4.5 seconds | Tap Break Free |
| Scale the security gate | Ten Up presses within nine seconds | Tap Climb |
| Walk after the landing | Hold Left or Right | Hold a direction |
| Pause | Escape | II |

The camera follows Ayaan from behind along a perspective road. The lane guide at the top shows blocked lanes. Dodge left or right. There are no jump or slide hazards. Up remains available at the gate. Clear stretches allow partial recovery. Fatigue changes speed and posture, while a stumble or struggle costs distance.

## Implementation

The checkout at `ef4e40a` ended at the Level 07 tree crash. It had no saved Level 08 implementation. The wreck and start of the run were built from the supplied description. They occupy new save indices 16 and 17. Index 18 restores the pre-climb scene with a fresh input window. PlayerPrefs keeps earlier checkpoints unlocked. Reaching the doorstep shows only **LEVEL 08 COMPLETE** and a return to the menu. Continue uses the gate checkpoint.

* `HomeRun.cs` contains the course, lane changes, collision windows, pursuit and checkpoints. It uses 620 metres with 30 encounters. The three memories play before the phone sequence. Neither the running checkpoint nor the gate checkpoint replays them.
* `HomeSequence.cs` connects the existing campaign to the street camera and the office capture pose. `RoadSequence.cs` hands off successful runs. Failed drives still use their own retries.
* `ChaseRoad.cs`, `RearStride.cs`, `HomeStage.cs`, `CharacterStreet.cs` and `RunHome/Street.shader` handle street layers, props, joint animation, contact shadows and the gate. The sequence uses original character sheets and generated background plates. The children’s memory uses the original character and family art as reference. The phone reading and framed photo use opening assets directly.
* `HomePanel.cs` uses one safe-area transform for input and drawing. `ShiftMenu.cs` and `ShiftProfile.cs` preserve the original 18 indices alongside four interlude checkpoints. Sound reuses existing footsteps and Workday clips. On-screen cues and prompts carry the route with sound off.
* Editor checks live in `HomeReview.cs`, `RoadReview.cs`, `LobbyReview.cs` and `ShiftReview.cs`. The test runner and its steering inputs are excluded from Android.

## Current captures

See the [v20 crash dream, wake and perspective run](THE_RESCUE.md#level-08--the-run-home).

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
