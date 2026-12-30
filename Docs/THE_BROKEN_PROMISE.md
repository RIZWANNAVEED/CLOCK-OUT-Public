# CLOCK OUT · The Broken Promise

**[v29](PROJECT_STATUS.md)**

The study must stay free of the letter. Check the hallway pickup, doorway step and bedroom without the extra chest. The ending soundtrack and cue points are retained.

Local Chapter 10 revision after v22. The v21 gallery below is historical and contains spoilers.

## Playing from a v20 save

Load **09 The Run Home → Society gate** if that stop is unlocked. Climb the adjacent wall, run to the house and enter manually. Continue restores the entrance or upstairs checkpoint once reached. Old saves keep their original unlocks.

| Chapter | Title | Persistent slots |
| --- | --- | --- |
| 01 | Overtime | 1–2 |
| 02 | Blind Spot | 3 |
| 03 | Power Failure | 4 |
| 04 | The Rescue | 19–22 |
| 05 | The Lobby | 5–7 |
| 06 | The Detour | 8–10 |
| 07 | The Last Exit | 11–13 |
| 08 | The Road Home | 14–15 |
| 09 | The Run Home | 16–18 |
| 10 | The Broken Promise | 23 entrance, 24 upstairs, 25 complete |

## Door connections

| Floor | Hall X | Destination |
| --- | ---: | --- |
| Left hall | −16 | Drawing room |
| Left hall | −8 | Kitchen |
| Left hall | −5.15 | TV lounge left |
| Right hall | +5.15 | TV lounge right |
| Right hall | +8 | Bathroom |
| Right hall | +16 | Guest bedroom |
| Right hall | +20 to +27 | Stairs to upper hall after five searches |
| Upper | +32 | Children's bedroom |
| Upper | +40 | Study |
| Upper | +48 | Master bedroom, original letter and scored struggle only |

The lounge is unlocked. The left and right halls end at their respective lounge doors. To change wings, enter the lounge, cross it and exit through the opposite door. Holding a movement key cannot switch wings. The kitchen inspection is now at the broken cup by the sink. The six ordinary rooms share the household keys. The door anchor is the same on both faces. The hall arrival is 0.76 units left of the anchor except at the right lounge door, where it is 0.76 units right. Re-entry reverses the direction.

## Testing the house

1. Inspect the fallen photograph in the TV lounge. Walk to either side, use **Exit Room** and try a locked hall door. Return via that hall’s **TV Lounge** door, open the lounge drawer and wait for Take Keys. A second tap during opening must leave the keys inside.
2. Unlock and inspect the drawing room, kitchen, guest bedroom and bathroom. Walk left to the inner door and press **Exit Room**. Use E, Space or a new tap. Holding a direction against a wall never triggers travel. Use Up at the staircase after all five checks.
3. Visit the children's bedroom and study. A folded letter lies outside the closed master bedroom. Use **Read Letter**. Read five pages with Next and the back arrow. Left and right also turn pages. Use **Skip** or S to dismiss early. **Continue** is available immediately on the final page. There is no minimum reading time or automatic dismissal. Use a new tap, Space, E or Enter when ready. The old pressure meter has been retired.
4. Wait for **Open**. Use E, Space, Enter or the on-screen button. Each of six timed attempts accepts one optional accent. The song carries the scene forward with or without input. There is no deadline, failure or mode-dependent tuning.
5. Only the last action opens the bedroom. The original family reveal, memories, embrace, bedside photograph, final words and credits follow. Only reaching Complete after the credits records slot 25.

## Sang Banay Jahan · music and picture cues

[View the scored ending gallery](References/EndingScore/README.md)

The Desktop file is a 192 kbps MPEG-1 Layer III stereo recording at 44.1 kHz. Its project copy is [TheBrokenPromise_Ending.mp3](../Assets/Audio/Music/Resources/TheBrokenPromise_Ending.mp3). The source and copy have SHA-256 `BC4F54F378120EFC66B896F5CA00068A39FC1570DA4F657F2448A57B463893F2`. Unity reports 6,954,624 samples per channel, or 157.701 seconds. The original remains on the Desktop. The HTML supplies lyric order and meaning only.

The following vocal landmarks are estimates from listening to the recording. Picture cues are measured from playback start, independent of reading time. The first verse starts about 12 seconds later than in the HTML, while the last chorus starts about 20 seconds later.

| Recording time | Vocal or instrumental landmark | Picture |
|---|---|---|
| 0:00–0:25.65 | Two instrumental phrases | Hold the page, glance back, cover the face, lower the hand. The paper slips around 0:19 and lands before the approach. |
| 0:25.65–0:39.85 | First voice near 0:26, obstacles, devastated home and silence | Approach, pull twice, knock, try the lock and lean into the frame. |
| 0:39.85–0:51.05 | Loss of the children and spouse | Six gestures at 39.85, 41.53, 43.40, 45.19, 47.25 and 49.85 seconds. Each accepts a single optional accent. |
| 0:51.05–1:04.45 | First chorus, everything lost | Final shoulder strike gives way to the open door and stumble. Momentary relief at 54.61, family turns at 59.75. |
| 1:04.45–1:28.55 | Looking into their eyes, missing light, trembling hands, broken ties | Hold their gaze, step closer and lower his head. Reach begins at 71.66 seconds, followed by withdrawal. |
| 1:28.55–1:42.20 | Second chorus | Knees buckle, followed by family memories from 92.70 through 102.20. |
| 1:42.20–1:51.90 | Bridge, asking for a last embrace | Rise, open arms and allow the family to approach. |
| 1:51.90–2:08.40 | One last touch, sharing their fate | Distant silhouettes meet. Preserve the bite in shadow. Return to the fallen paper and the promise before the final chorus. |
| 2:08.40–2:20 | Last chorus | Hold the embrace in the background as the bedside photograph comes into focus. |
| 2:20–2:37.701 | Instrumental return and decay | Black, the original two lines, “You can finally clock out.” at 147.34 and CLOCK OUT at 152.20. The credits wait for playback to finish. |

Edit the cue array and stroke offsets in FinaleScore.cs. Check shot fades in FinalePanel and hand targets in FinalePerformance against the recording after moving a boundary. Normal playback uses AudioSource.timeSamples, with the track at pitch 1, no looping and the existing music slider. The regular score fades during pickup. Pause holds playback and the chapter. Continuing from upstairs starts with the door closed and no music cue in progress.

Run **Check The Broken Promise** for the scripted route and **Record Sang Banay Jahan** in a separate fresh Editor Play session for the real sample clock. The latter writes `Library/ArtReview/SangBanayJahan.mp4` at 15 fps with the imported song as the audio track. It omits the effects mix and the intentional pause. Editor review uses isolated progress.


## Performance and staging

The road and porch use the Chapter 09 colony plate. The last street frame and first arrival frame use the same offset between Ayaan, the pavement and number 27. ENTER remains manual. The approach uses separate shoe targets on the pavement, curb and steps. The hand meets the ajar leaf at 1.48 seconds. The original gap opens onto the lounge as the leaf swings inward. The camera cuts on the crossing at 2.34 seconds, while the same stride continues. During the crossing, the two entrance lines sit above the steps. The letter, score and ending clocks are independent of this movement. Inside, each room shares its hall doorway's world coordinate. The hallways and door returns use continuous plaster walls with low skirting. The door frames remain fixed while the carved leaves swing. At the open threshold the view cuts to the matching doorway, preserving world X and walking direction. FinaleStage enables the current interior or the halls, then confines the smoothed camera to the plate and its door returns. The house shader handles the front entrance, stone joins, stair rail and special master reveal. Run **Check house coverage** in a separate Play session for the [paired doors review](References/HouseDoors/README.md). The stair rig advances over 22 treads with alternating plant and lift targets behind a masked copy of the original banister.

The note starts on the floor. Pickup, Letter and Grief precede Knock. The same paper lowers from Ayaan’s hands before he approaches the door. The camera follows his face and hands. Arm targets use the existing sleeve and forearm lengths. Body language carries the reaction. There is no facial blendshape rig or recorded sob performance. The rain mix recedes under the letter and reveal.

The house saves only at the entrance and landing. Reloading 24 reconstructs the downstairs searches and keys and intentionally resets the upstairs search, note and door. No new persistent state is needed.

## Code and verification

Campaign.cs maps slots to chapter numbers. ShiftMenu and ShiftProfile handle selection and saves. FinaleRun manages movement, searches and action timing. FinaleStage, FinalePerformance, House.shader and CharacterStreet present the house and actors. FinalePanel owns the approved letter and credits. FinaleSequence connects controls, audio and completion in OvertimePrototype.

**CLOCK OUT → Record The Broken Promise** replays the review route in a fresh Play session at 25 simulation frames per second. It trims only the long idle reading test. The silent MP4 stays under Library/ArtReview. [House continuity captures](References/HouseContinuity/README.md).

Run Check The Rescue, Check The Broken Promise and Check and record opening from the CLOCK OUT menu in separate fresh Play sessions. The broader test traverses the campaign with a test profile. See [test report](TEST_REPORT.md).

## Archived v21 Unity Play Mode gallery

The following 32 captures include ending spoilers. The original office family image shows three people. The bedside portrait adds Ayaan. The attack is conveyed through a silhouette and caption.

### Chapter selection

![Chapter selection](References/V21_OpeningLoad.png)

### Running clear after the rescue

![Running clear after the rescue](References/V21_RescueLead.png)

### Safe farewell

![Safe farewell](References/V21_RescueFarewell.png)

### At the front door

![At the front door](References/V21_FinaleArrival.png)

### Living room

![Living room](References/V21_FinaleLiving.png)

### Fallen photograph

![Fallen photograph](References/V21_FinalePhoto.png)

### Locked room

![Locked room](References/V21_FinaleLocked.png)

### House keys

![House keys](References/V21_FinaleDrawer.png)

### Packed luggage

![Packed luggage](References/V21_FinaleDrawing.png)

### Kitchen

![Kitchen](References/V21_FinaleKitchen.png)

### Guest bedroom

![Guest bedroom](References/V21_FinaleGuest.png)

### Bathroom

![Bathroom](References/V21_FinaleBath.png)

### Staircase

![Staircase](References/V21_FinaleStairs.png)

### Children’s room

![Children’s room](References/V21_FinaleChildren.png)

### Toy memory

![Toy memory](References/V21_FinaleBear.png)

### Study

![Study](References/V21_FinaleStudy.png)

### Barricaded bedroom

![Barricaded bedroom](References/V21_FinaleBlocked.png)

### Controlled pressure

![Controlled pressure](References/V21_FinalePressure.png)

### First sight of the family

![First sight of the family](References/V21_FinaleFound.png)

### The reveal

![The reveal](References/V21_FinaleReveal.png)

### The letter

![The letter](References/V21_FinaleLetter.png)

### Ayaan falls to his knees

![Ayaan falls to his knees](References/V21_FinaleKnees.png)

### Grief

![Grief](References/V21_FinaleGrief.png)

### Warm memory

![Warm memory](References/V21_FinaleMemory.png)

### Standing again

![Standing again](References/V21_FinaleStand.png)

### Embrace

![Embrace](References/V21_FinaleEmbrace.png)

### Silhouettes

![Silhouettes](References/V21_FinaleShadow.png)

### Bedside photograph

![Bedside photograph](References/V21_FinaleBedside.png)

### The promise

![The promise](References/V21_FinalePromise.png)

### Studio title

![Studio title](References/V21_FinaleStudio.png)

### Credits

![Credits](References/V21_FinaleCredits.png)

### Completion menu

![Completion menu](References/V21_FinaleComplete.png)
