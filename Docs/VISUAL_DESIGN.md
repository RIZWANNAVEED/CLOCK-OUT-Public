# CLOCK OUT — visual direction

**[v29](PROJECT_STATUS.md)**

The rainy title uses a soft reveal. The office no longer flashes. Parking actors scale together on the approach to the nearer booth plane.

## Batch 14 · Infected

Two original AI-generated transparent plates in `Assets/Art/Characters/Resources/Infected` add a female executive in a burgundy waistcoat and an older bearded service worker. Left to right, each row has profile, three-quarter and front views. Heads sit above torsos. `WalkerCast` defines the crops, pivots, posture, stride and arm offsets. Keep the 1536 × 1024 layout when replacing either plate, or update the registration data.

Roles stay with their encounter slots through turns and retries. The two new roles use their own snarl in contact shots and share the articulated limbs of the original rigs. They do not yet have separate jaw frames. The driving sequence keeps its existing four portrait identities with different shoulder and arm motion.

## Current house presentation

Match the colony doorway from Chapter 09. Keep the house on a shared ground and landing coordinate system. The hallway is the near plane, the searched rooms are behind it and the camera reveals them through a widening architectural cutaway. Preserve solid jambs, floor contact, near furniture, a separate stair rail and the same rig dimensions. Keep the family behind the closed master door through the reading and grief sequence. [Reviewed frames](References/HouseContinuity/README.md).

## v21 · The Broken Promise

See [the Play Mode gallery](THE_BROKEN_PROMISE.md) for house lighting, warm memories, the restrained silhouette sequence and bedside portrait.

## v20 • Glass, steel and the wet road

The Rescue uses blue city light through glass, warm pools of task light and red emergency fixtures. Sana wears a muted green shirt and dark trousers. Her cutout parts form a separate animated rig. Draw furniture between the far patrol lane and the near survivors. The street now reuses the depth of the driving renderer and a dedicated rear running rig. See the [Play Mode gallery](THE_RESCUE.md).

## Level 08 • The Run Home

Cold Lahore street lighting and amber lamps frame a side-on chase. The same character sheets drive the chase, captures and quiet street. The opening phone shot and family photograph bracket a new warm memory of Ayaan with the children. Present-day scenes show an empty street and a partly open door. [Unity Play Mode gallery](RUN_HOME.md#play-mode-captures)

## Current Editor revision • Road to the green belt

Anchor the wet wheel tracks, worn lane paint, seams, reflectors and puddles to the road. Frame the last curve with a planted verge, tufts and broad roadside trees. Show each attacker's face and hands beyond the glass, inside the windshield frame. The forced runner should briefly obscure the sightline before the roadblock, swerve and approaching trunk. Keep the distressed cabin insert after impact.

The lift recovery is standing, looking toward the doors. Use the sofa sprite's visible feet for alignment. See [Play Mode evidence](ROAD_HOME.md).

## The Road Home • In the driver's seat

Compose around the open centre of a right-hand-drive windshield. Carry the garage car's interior, sleeves and watch into the city. The active view uses perspective road geometry, kerbs, building fronts, signals, lamps and an extended skyline. Wet paint, long reflections, moving headlight falloff, blue haze and isolated amber fires guide the eye. The plate behind the wheel, layered hands, needles, speed digits and cracks stay in cabin coordinates.

Traffic, the blockade and infected use cutout art in world space. The Walker borrows chase poses from the office. The aftermath is a cinematic still with camera and light changes. The [Play Mode gallery](ROAD_HOME.md) distinguishes the test collision from the continuous route. Review the hero car badge, repeated façades, mirror reflections and hand motion before release.

## The Last Exit • Underground parking

Wet concrete and cool overhead lamps contrast with red beacons and the warm security booth. Eight vehicle cutouts dress fifteen bays. The silver sedan belongs at B-12 only. Frame Ayaan between the camera and the vehicles so the player can see the crouching silhouette. Walkers use the far lane. At the booth, Ayaan passes through a hinged doorway and stands behind the counter while Walkers cross outside.

Source textures and the wheel, light and reflection shader are in Assets/Art/Cinematics/Resources/LastExit. Preserve the atlas layout when revising the artwork. The dashboard and wet city road are illustrated cinematic views. The side-on garage, moving patrols, interactive controls, gate and ramp are rendered in the game. See [Play Mode captures](LAST_EXIT.md).

## The Detour

Floor 02 reuses the lift bank, late office and reception plates. Steel slats expose the trapped group. Four fixed live viewpoints share one game camera. Green tint and a scanning line distinguish surveillance. Keep captions clear of the movement keys. See [CCTV](References/V15_CCTV.png) and [glass](References/V15_Noise.png).

## Lobby sofa depth

From camera to rear, draw Ayaan, the sofa backrest, the seating area and then the patrols. Keep the same walking floor and scale through crouch transitions. Preserve the scripted trolley approach. Position lobby captions above this path. [Play Mode reference](References/Front_Crouch.png).

## Elevator assets

LiftHall, LiftParts and BasementThreshold are generated source plates and textures. The distant crowd is part of the staircase art. The five foreground Walkers use the existing rigs. The cabin uses separate sliding steel panels, a floor readout and a cut to the interior during descent. The scanner close-up shows damaged hardware alongside the manual lock.

## Lobby Escape

Lobby.png is the generated reception background. ServiceKit supplies cart, castors, alarm, dial, scanner, tray, bottle and seating artwork. Runtime actors, glass, moving props and the dial are separate layers. The initial patrol is in the rear lane. The crash moves it to the playable aisle. The side service doorway provides access to the bell.

## Service aisle

The extra 5.8 world units reuse the office shell at native scale. The new GateKit atlas supplies a mesh gate, padlock, key, drawer, notebook, toolbox, maintenance tools, paperwork and switchgear. The key icon is a contextual HUD slot. Keep INSPECT and HIDE neutral around the search locations.

## Workday corrections after v12

The day rig uses 1.26 times its previous uniform scale, with revised chair placement, hand articulation, arm depth and hair outline. The survival rig retains its existing scale. DeskHands and Goodbye are generated artwork integrated into the opening. A still farewell covers the change in office occupancy at closing. Keep the late work light muted but readable until the alarm. The wake-up phone shows 3% and three recent calls from Wife at 1:33, 1:31 and 1:30 AM.

## V12 electrical and records details

Keep the board on the left during the final approach. Leave Ayaan and the incoming Walker visible at the door. Use a dark industrial surface, insulated leads and separate success lamps. The [Play Mode gallery](SECURITY_DOORS.md) shows the desk close-ups with the office visible behind them. Full-scale repeated furniture and an original overhead prop sheet provide continuity. The small security slip uses slanted typeset digits.

## The workday and outbreak

The [captured sequence](OPENING_SEQUENCE.md) uses the original photographic direction. Match the keyboard to seated wrists, the pelvis to the cushion and the feet to the shared floor. The calm head uses a silhouette from the morning portrait. Do not reuse the frightened gait before the alarm. The colleague’s goodbye takes place in the near aisle. Other staff stay seated until their rows dissolve. Never reintroduce looping walk paths through furniture.

Day and Late are matched office plates. Panic supplies the two close-ups. These are original ImageGen assets staged with camera moves, lighting, UI, separate joint animation and sound. Hold visual attention on the photograph, the phone and the lit monitor as the outer desks go dark. The first clear Walker appears with playable cover. Review the desk cut and the apparent contact of wrists, head, shoes and chair on a real screen before accepting fidelity.

## The Promise · morning sequence

Use honey-colored side light, soft shadows, a busy office and shallow focus at 9:30 AM. Hold the framed family portrait long enough to see all three faces. Let it recur after the messages, just before Ayaan smiles. The final focus change moves from the phone to his expression. Keep the storm, red lights, distorted figures and gameplay HUD out of this sequence.

Unity Editor frames from the cut show the [office](References/Promise_Office.png), [family](References/Promise_Family.png), [reply](References/Promise_Sent.png) and [final close-up](References/Promise_Promise.png). These are cinematic frames. Evaluate character locomotion separately in Overtime.

Seven original images in `Assets/Art/Cinematics/Resources/Promise` were generated with ImageGen, using the existing Ayaan art for continuity. The edit uses photographic stills with camera moves, focus changes, floating dust and cuts between poses. Employees and fingers do not move continuously. Check the watch and desk props before locking the art. The opening shader projects the same Family portrait onto the desk frame. Keep this image for future appearances.

`Daylight.shader` samples the image mip chain for focus. The messages, hearts and delivery state are Unity graphics mapped to the phone, allowing text to stay sharp. The morning soundscape comes from Sound, with level adjustments to the office bed and phone alert. It includes keyboards, clicks and distant voices. Effects volume controls the scene. There is no narration or score.

## Target

Graphics are the highest priority. Aim for a realistic, cinematic, non-cartoonish office horror atmosphere inspired by the mood of INSIDE, while retaining CLOCK OUT's own characters, Lahore setting and office escape premise. Use realistic office architecture and furniture, natural human proportions, convincing animation, darkness, dynamic lighting and shadows, rain on windows, red emergency lights and green exit signs. A side view and layered scenery must keep threats, hiding places and escape routes legible. Keep the interface restrained. Test readability with sound muted.

The GDD calls for layered office backgrounds, realistic proportions, rain, red emergency lights and green exit signs. The presentation notes show a *diagram* of the first escape; it is a level design sketch, not representative gameplay art. The user supplied the original CLOCK OUT concept image, now preserved at `Docs/References/CLOCK_OUT_Concept_Office.png`. It shows a wide side view of a rainy Lahore office at 11:47 PM: blue window and city light, warm desk lamp, wet reflective floor, Ayaan concealed under a desk with a phone, a natural proportion Walker, and a green exit with red emergency lighting. This is **concept art, not a Unity gameplay screenshot or proof of achievable fidelity**. A linked `Game-Reference-Art.zip` in the earlier chat belongs to an older three game comparison and remains inaccessible.

## Opening • v10

[Dark title](References/Overtime_Poster_v10.png) → [Lightning reveal](References/Overtime_Lightning_v10.png) → [Main menu](References/Overtime_Menu_v10.png) → [Unlocked checkpoints](References/Overtime_Load_v10.png). These frames come from the Unity Editor. The opening uses an illustrated event outside the playable lane. The size of the crowd does not change the seven encounters.

The original imagegen background in `Assets/UI/Resources/Lockdown.png` was generated for CLOCK OUT. The brief called for a photoreal crowd of adult office workers behind monsoon glass, a distressed lead worker reaching toward the camera, blue lightning above the Lahore skyline, red emergency light on the right and deep shadow on the left. The image contains no titles or menu controls. The crowd is a still. The StormGlass shader adds moving rain and exposure changes. ShiftTitle draws original geometric lettering with worn ivory and red ink. Keep the face clear at peak light. The title returns on the left before the controls appear. Reduce flashes replaces the bright pulse with a gradual reveal.

## Phase 0F • Overtime v9 in Unity

The [Hardware pass](References/Phase0F_Hardware.png), [Print Room release](References/Phase0F_Printer.png) and [Meeting Suite pair](References/Phase0F_Meeting.png) show the live Editor composition. The [motion sheet](References/Phase0F_Motion.png) and [second Walker grapple](References/Phase0F_Bite.png) support animation review. These are Unity outputs. Phone captures are pending.

Keep the cool windows, believable equipment behind glass, amber phones, blue cover screens, emergency lighting and dark reflective floor. The repeated desks are useful landmarks. Vary the surrounding furniture and improve separation of dark shoes from the floor. Check the sleeve and wrist overlap at contact, the discrete face changes and the hidden silhouette during a pass. The [technical review](TEST_REPORT.md) separates measured shoe and jaw alignment from these visual judgments. Review Android texture compression, light and reflection quality before approving production.

## Reference use

Use the supplied concept image for composition, mood, material and lighting targets. Build or acquire separate game ready layers for rear city, windows and rain, office architecture, furniture, characters, foreground and lighting. A single flattened image cannot provide character animation, occlusion, parallax or reactive URP lighting. Compare screenshots of the eventual Unity prototype to the reference at the same landscape framing, and label each image accurately.

## Asset acceptance

- Environment layers should form a coherent office space with believable scale, materials and perspective.
- Characters should have human proportions and animation that matches travel speed; reject obvious sliding, rigid cutout motion and cartoon styling.
- Lighting, shadow direction and rain should support the scene consistently rather than mask missing detail.
- Inspect assets inside Unity at target framing and on Android before declaring graphics accepted.
- Keep original source, license and provenance for every imported asset. Do not purchase assets or use a paid service without authorization.

## Walker attack in v9

The camera follows the actual pair that made contact. Both figures move through the grab, wind-up, jaw closure, pull and release. Ayaan pushes against the jacket in a [front attack](References/Overtime_BiteFront_v9.png) and reaches forward when [caught from behind](References/Overtime_BiteRear_v9.png). If he leaves the last desk early, the [grey Walker can catch him](References/Overtime_BitePair_v9.png). These are Unity Play mode frames.

The [new expressions and generation prompt](References/Overtime_Bite_Prompt.md) document the open and clenched jaws, gasp and wince. The rigs animate in the current room with mirrored contact targets. Short camera movement and synthesized impacts mark contact, followed by the fade. The bite is non-graphic. The mouth changes between two illustrated states. Check arm overlaps and the visibility of the bite at phone size.

## Engineering in v8

The [moving camera](References/Overtime_Scrolling_v8.png) keeps Ayaan at the original scale. Each crossing pairs a warm lamp on the left with a cold blue monitor over the hiding place. The lamp pulses only at the called phone. The emergency light, exit sign and working door mark the far end. These frames come from the Unity touch replay.

- [Software](References/Overtime_Bay1_v8.png) opens on the rain, office equipment and whiteboard.
- [Hardware](References/Overtime_Bay2_v8.png) has oscilloscopes, parts shelves and a lit electronics bench behind the glass.
- [Networks](References/Overtime_Bay3_v8.png) uses a large blue map display and red overhead lighting to mark the checkpoint area.
- [East Wing](References/Overtime_Bay4_v8.png) brings the rainy skyline back into view near the exit.

The [interior artwork and generation prompt](References/Overtime_Engineering_Prompt.md) document the two new backgrounds. The foreground reuses the established desk silhouettes to keep cover recognizable. The four Walkers share two character designs and use different clothing tints and patrol timing. Their movement continues beyond the camera. Only nearby patrols need full posing.

## Overtime visual pass 7

The v6 phone test identified an empty-looking office and an unnatural look over Ayaan's shoulder. The new furniture sits behind the playable lane. Only the bright blue monitor desk in that lane provides cover. The warm lamp marks the phone. These are actual Unity touch replay frames from the three sections.

- [Engineering](References/Overtime_Engineering_v7.png) has working monitors, partitioned desks, chairs, personal belongings, a whiteboard and a small meeting table against the rain.
- [Print room](References/Overtime_Print_v7.png) looks into a green-lit operations floor. A red light on the copier control changes to green when Ayaan unlocks the door.
- [Meeting suite](References/Overtime_Pair_v7.png) looks into a glass boardroom with a projector screen and rain beyond. The second Walker has a grey beard, a balding head and a blue jacket. He moves more slowly toward the call.

The [standing glance](References/Overtime_Glance_v7.png) shifts weight and opens the shoulders. The [running glance](References/Overtime_Sprint_v7.png) is shorter. Neither uses the old fully reversed profile. The head can lead the shirt by one illustrated angle. The [second Walker study](References/Overtime_Grey_v7.png) shows the new head angles during the search. These three studies use a close camera in Unity Play mode. Face changes still use discrete sprites and can be visible in close-up. The second Walker shares the first one's body rig.

The [source sheets and generation prompts](References/Overtime_Wings_Prompts.md) document the furniture, adjoining rooms and second Walker. Judge the playable result from the live frames and recording.

## Overtime visual pass 6

In the [full Unity gameplay frame](References/Overtime_Brace_v6.png), Ayaan covers his mouth as the Walker passes the desk. Keep the area under the desk readable. The injured glass and spilled drink belong at the edges of the action. The [source art and generation prompt](References/Overtime_Aftermath_Prompt.md) document these two transparent decals.

Each foot holds its contact point until it rolls onto the toe. A change in speed during a swing carries through to the next landing. In a reversal the same knee and ankle travel together through the front view. The torso follows the change in weight and the forearms follow the shoulders. Ayaan still checks over his shoulder as he runs. The Walker lifts its head, leans into the phone desk and looks back into the room before it drops its hand.

The [sprint](References/Overtime_Sprint_v6.png), [turn](References/Overtime_Turn_v6.png) and [phone search](References/Overtime_Search_v6.png) studies each show eight Unity Play mode renders in time order from left to right, top row first. They use a closer camera for reviewing the joints. The game keeps its wider framing. The rigs still use a finite set of face and jacket views, so transitions can remain visible in close-up.

The character shader uses the room's 2D lights plus a narrow highlight from the monitor, desk lamp, emergency light and storm. The two shoe shadows shorten and darken as the soles approach the floor. Each shoe reuses one ripple on the wet patches. The ring stays at the landing point while the character moves on. The dry section under the desk stays quiet. Review leg readability in the dark, reflections, and shader cost on the target phone when available.

## Overtime visual pass 5

The [monsoon sky](References/Overtime_Storm_v5.png) sits behind the rain and window mullions. One gradual swell of light illuminates the clouds and window fill. A second shader pass breaks the reflection into thin, uneven streaks across the open floor. It switches off between strikes. The thunder follows the light by 1.36 seconds. The sky uses a single painted cloud bank, so its lightning shape repeats. Lighting and reflection costs on physical devices still need profiling.

The [Walker passing the desk](References/Overtime_Brace_v5.png) shows the cable recess separating Ayaan from the open floor. He lowers his phone, tucks his chin, holds one hand near his mouth and briefly stills his chest. His folded legs angle away from the side plane to keep the knee below his collar. Both rigs now finish a stride by landing the raised heel first. The supporting foot then steps into a balanced stance. A new input can interrupt either step.

The two frames above are from the actual Unity touch replay. The [close-up pose study](References/Overtime_Hiding_v5.png) was sampled with a closer Editor camera to inspect hand placement, the collar and overlapping legs. [Artwork and prompts](References/Overtime_Storm_Prompts.md) document the source textures separately.

## Overtime visual pass 4

In a reversal the head leads, the shoulders follow and the trailing foot releases before the supporting foot. `OfficePivot` keeps a continuous facing angle, even if the player changes direction midway. Front and three-quarter views bridge the mirrored profiles. Ayaan turns his shoulders with his frightened glance, then looks back to the escape route. The rig still switches between discrete views. Check joins on the far sleeve and knees at full speed.

When Ayaan escapes, a hinged panel reveals the records corridor. A cool reflection and a second light reach across the threshold. His rear views, shortening strides and change of scale suggest depth. The corridor is a single layer. The camera moves closer for either outcome and resets on retry.

- [Artwork, input references and generation prompts](References/Overtime_Turn_Prompts.md)
- [Unity Editor study of turns and hiding](References/Overtime_Turns_v4.png) uses sampled poses from Play mode with a close camera.
- [Escape](References/Overtime_Departure_v4.png) and [capture reaction](References/Overtime_Recoil_v4.png) are actual frames from the recorded 60 fps Editor replay.

## Overtime visual pass 3

Play mode builds an articulated side-view rig for each actor in `OfficeRig.cs`. The two static images in the scene provide Edit mode previews and material references. In play, each character has 12 moving pieces with a corresponding window shadow and wet-floor reflection. The art, input references and prompts are in [character art sources](References/Overtime_Rig_Prompts.md). Unity import data defines custom pivots, rounded knees and hips. Changing a pivot also changes the limb length the code expects.

`CharacterMotion.cs` solves the hip, knee and ankle positions from a moving pelvis and two planted feet. Heel strike, weight transfer and toe roll lead into the next step. The hands and shoulders move with breath and the perceived threat. Ayaan turns through five head angles, guards his chest, raises the phone in cover and recoils when spotted. The Walker drags one foot, lifts its head to search and reaches forward in pursuit. The overhead fixtures add soft light and drifting dust. Window light varies gently across the lane.

These captures are from the 60 fps Unity Editor virtual touch replay on 2026-12-23.

- [Ayaan looking back in pursuit](References/Overtime_Chase_v3.png)
- [Calling in cover](References/Overtime_Ringing_v3.png)
- [Sampled motion](References/Overtime_Motion_v3.png) groups head angles, movement, running, cover, phone, patrol, search and pursuit. Black cells are unused. The samples illustrate the rigs at different times, without defining a fixed animation frame count.

Review the real-time transitions on a phone. The rig still uses two-dimensional pieces, five discrete head angles and a mirrored direction change. Extreme bends can reveal layer seams, especially at the knees and shoulders. Judge the result in motion and check the fill cost of the extra lights and sprite layers.

## Earlier playable character art for v2

Version 2 used eight transparent sprite sheets in `Assets/Art/Characters`. The built-in image generator used the existing character references. Ayaan_Walk_v1 and Ayaan_Run_v1 have eight poses each. Ayaan_Hide_v1 has six from standing to crouched, played in reverse on exit. Walker_Shuffle_v1 has eight. The second pass added Ayaan_Glance_v1, Ayaan_Phone_v1 and Walker_Search_v1 with six poses each and Walker_Chase_v1 with eight. Chase frames use individual outlines for the outstretched hands and feet. No paid assets were used.

Unity advances locomotion by distance with separate timing for each gait. Shoe impacts follow the selected pose, including the two landings after Ayaan's airborne run frames. Idle glances, raising the phone and listening run on elapsed time. Small changes in fabric, face and stride are visible between poses. This remains frame animation without skeletal foot locking. Review it in motion on a phone before approval.

## Overtime visual pass 2

The built-in image generator produced `OfficeFicus_v1.png` and `OverturnedChair_v1.png` in `Assets/Art/Props`. The latter includes loose papers. Plants, furniture and the skyline sit at different sorting orders. Falling rain behind the glass and slow water trails on the glass move independently. The camera eases in by 3.5% in cover. The phone lights Ayaan's face, the desk pulses in time with the ringer and the light under the exit brightens on approach.

Three local URP 2D shaders provide the glass, light spill and wet floor. The shadows are projected actor silhouettes. The reflections are shortened copies of the current sprite with distortion and a fade at the edge of the floor. They approximate wet tile and do not simulate room-wide reflections or occlusion. Check the glass cost and the contrast of the shaded clothing on hardware.

These are Unity Game view captures from the second virtual touchscreen replay series on 2026-12-23.

- [Ayaan making the call](References/Overtime_Ringing_v2.png)
- [Walker pursuit](References/Overtime_Chase_v2.png)
- [All 56 poses](References/Overtime_Motion_v2.png) grouped by walk, run, hide, glance, call, shuffle, search and chase. Six-frame rows have two empty cells.

### Original playable capture history

The following earlier captures used a static search pose.

- [Hiding during the call](References/Overtime_Ringing_2026-12-23.png)
- [Running for the exit](References/Overtime_EscapeRun_2026-12-23.png)
- [Pose review](References/Overtime_Poses_2026-12-23.png) with walking, running, hiding, resting and shuffling frames. The last cell of row three is unused.

## Asset development history

At Phase 0B start, Unity's asset search found no imported Sprite assets. Four AI-generated candidates are now in the project: `Assets/Art/Environments/Office_Empty_Background_v1.png`, `Assets/Art/Props/Office_Workstation_v1.png`, `Assets/Art/Characters/Ayaan_Idle_Candidate_v1.png`, and `Assets/Art/Characters/Walker_Idle_Candidate_v1.png`. The office plate was edited from the user-supplied concept image to remove characters, foreground furniture and text. The workstation and two full-body character stills were generated as transparent cutouts using that image for lighting, clothing and proportion direction. All use the built-in image generation tool; no paid asset license was acquired. `GraphicsPrototype` now contains a saved static art layout, captured in `Docs/References/GraphicsPrototype_ArtReview_2026-12-22.png`. The in-engine screenshot shows the rainy office mood and characters at believable scale, but the room is too sparse, the desk front blocks a clear hiding pose, and the characters are not rigged or animated. These remain candidate assets, not accepted final visuals.

The built-in image tool produced `Assets/Art/Props/Office_Workstation_Open_v2.png` by editing the first desk: its central opening is genuine transparent alpha and the Unity render shows the floor through it. It also produced `Assets/Art/Characters/Ayaan_Crouch_Candidate_v1.png` from Ayaan's standing reference. `Docs/References/GraphicsPrototype_HidingArtReview_2026-12-22.png` is an actual Unity camera capture with the crouched figure staged under the desk. This confirms static composition only. The first desk remains in the repository for comparison; the review scene uses version 2. Character pose transitions, movement, hiding interaction, dynamic lighting and Android performance remain unverified.

Additional built-in image generation produced `Assets/Art/Props/Office_Chair_v1.png` and `Assets/Art/Props/Filing_Cabinets_v1.png`, both transparent cutouts based on the supplied concept's material and light direction. `Docs/References/GraphicsPrototype_PropsReview_2026-12-22.png` is the actual Unity camera capture after staging them. The richer layout supports office scale, but the rainy windows, city, floor reflections and ceiling remain baked into one opaque plate. They cannot yet respond independently to camera movement or URP lights.

The built-in image tool also produced `Assets/Art/Environments/Lahore_Skyline_v1.png` as a separate city plate and `Assets/Art/Environments/Rain_Window_Overlay_Candidate_v1.png` as a transparent window candidate. The skyline is suitable for a depth layer trial. The window candidate contains visible glass/edge artifacts and has not passed in-engine composition review; do not use it as final art. The current scene still uses the original opaque office plate.

An edited interior candidate, `Assets/Art/Environments/Office_Interior_WindowCutout_Candidate_v1.png`, kept the floor and ceiling while partially removing the city from the window panes. A direct Unity composite with `Lahore_Skyline_v1.png` was visibly washed out because the panes retained too much pale opacity. The test was rejected and the review scene was restored to `Office_Empty_Background_v1.png`. The candidate remains for comparison only; do not present it as a successful layer solution.

`Assets/Art/Environments/Window_Frames_Clear_v2.png` has clear alpha in every pane. `Assets/Scenes/LayerCompositionTest.unity` combines this frame with `Lahore_Skyline_v1.png`; `Docs/References/LayerCompositionTest_2026-12-22.png` is the actual Unity render showing a legible city behind the frame. This pair passes the Phase 0B layer asset check. Phase 0C still must integrate it with interior architecture and lighting. Phase 0B completion means the prototype has a usable realistic asset set, not that final in-game visual quality or motion is approved.

Phase 0C began with three live URP 2D lights in `GraphicsPrototype`: cool ambient, warm desk and red emergency. `Docs/References/GraphicsPrototype_URP2D_LightingReview_2026-12-22.png` records the actual adjusted Unity render. The current flat plate has baked bright windows and reflections; live lights modify its color but cannot make those baked elements respond independently. Preserve character and exit readability as lighting develops.

A restrained live rain ParticleSystem is now staged over the window zone, using a URP compatible unlit material. `Docs/References/GraphicsPrototype_RainReview_2026-12-22.png` records the actual camera render. The first material produced magenta particles and the first corrected pass was too strong; both were revised. The remaining visible rain should be judged in motion and on Android before calling the effect final.

The layered office trial now uses a SpriteMask on the original office plate to expose `Lahore_Skyline_v1.png`, with `Window_Frames_Clear_v2.png` placed over it. This preserves the stronger interior while making the city an independent sprite. `Docs/References/GraphicsPrototype_LayeredOfficeReview_2026-12-22.png` shows the actual Unity camera image; the composition also survived a scene reload. The window sill transition still needs polish, and this does not establish real time shadows or final mobile quality.

`Assets/Art/Props/Exit_Sign_v1.png` is a separate transparent illuminated sign with readable EXIT text, generated with the built-in image tool from the supplied concept direction. `Docs/References/GraphicsPrototype_AndroidWide_2026-12-22.png` records the scene at the Editor's 1920×840 Android-target Game view after camera reframing. The first wide capture had blue side bars; the revised framing fills the view while keeping the player, Walker and exit visible. Different Android aspect ratios and on-device readability remain to be tested.

## 2026-12-23 · Two desks

The original opaque workstation now holds the phone. The built-in generator adapted the open desk into `Office_Workstation_Monitor_v3.png` for cover, with a separate blue monitor light. A sixth light fills the dark route by the Walker. The red emergency light pulses slowly. Transparent URP rain falls behind the frame. `FloorContact.asset` is a small procedural falloff texture made in Unity. Soft contact shadows move with their owners. They approximate floor occlusion and do not cast silhouettes from each light. Keep the lower dark strip available for touch controls. See [the actual Play mode view](References/Office_PlayMode_2026-12-23.png).
