# Engineering interior artwork in v8

**[v29](../PROJECT_STATUS.md)**

Historical reference. Keep the original brief with its milestone. Use the current handoff for the Android build, booth scale and audio changes.

The built-in image generation tool produced [Engineering_v1.png](../../Assets/Art/Environments/Engineering_v1.png). Unity slices this source into two interior views behind the glass. They are backgrounds. The four working desks, Walkers, player, lighting and camera are independent Unity objects. See [visual design](../VISUAL_DESIGN.md) for the rendered views.

```text
A photorealistic background atlas for an original cinematic side-scrolling office survival horror game in Lahore, 11:47 PM during a storm. A landscape 1536x1024 PNG containing TWO separate 3:1 panoramic interior photographs, stacked flush vertically with a straight cut at precisely 50 percent image height. Each is a very wide different room seen straight-on from a side hallway at standing eye level through an invisible wall. Horizontal architectural lines, level photographic camera, subtle distant perspective, complete frame with ceiling and just a sliver of floor. Nighttime low key cinematic natural light with desaturated dark midtones and restrained small patches of light, deep shadow. Fine realistic detail. No people, no zombies, no lettering, no graphic borders, no glass frames close to viewer, no watermarks.
TOP HALF ONLY: a computer hardware prototyping lab in a modern software company's office. Greenish teal industrial fluorescent strips, overhead trays, several long shelving units and benches full of realistic oscilloscopes with tiny lit traces, tool racks, soldering stations, equipment, parts boxes, disassembled computers, analogue dials, cables hanging, one lit amber work lamp, dark swivel chairs. In the back high windows with wet blue city lights. Lived in and abandoned in a hurry. Dark with a few lit surfaces.
BOTTOM HALF ONLY: A company network operations centre at night with one large rectangular video wall showing a blue city map of fine abstract lines, network traces and small colorful diagnostics, warm red emergency lighting reflected across overhead cable trays from the left and a few cold small pendant lights. Dark rows of open plan computer desks, scattered files with black mesh chairs, dim monitors at various angles. A few thin vertical stacks of servers with tiny lights on the right. Ominous grounded realistic industrial office, nuanced shadow detail and red light alongside cool blue. No neon futuristic sci-fi imagery.
Both bands fill their respective halves edge-to-edge including outer edges without any padding, typography or labels. A real film set with ordinary scale objects.
```
