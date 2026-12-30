# Capture expressions for Overtime v9

**[v29](../PROJECT_STATUS.md)**

Historical reference. Keep the original brief with its milestone. Use the current handoff for the Android build, booth scale and audio changes.

The built-in image generation tool used the existing [Walker](../../Assets/Art/Characters/Walker_Rig_v1.png), [grey Walker](../../Assets/Art/Characters/Walker_Grey_v1.png) and [Ayaan](../../Assets/Art/Characters/Ayaan_Fear_v1.png) sheets as references for [Office_Bite_v1.png](../../Assets/Art/Characters/Office_Bite_v1.png). Unity imports the six transparent sprites at 1,200 pixels per unit with individual neck pivots. The top row supplies the open mouths. The bottom row supplies the clench and wince. The animation runs on the live character rigs.

## Generation prompt

```text
Create a transparent PNG game animation facial expression sprite atlas, landscape 1536 x 1024, 3 columns and 2 rows of six evenly spaced square cells. EXACTLY six separate photorealistic head-and-short-neck cutouts. EVERY SINGLE ONE faces RIGHT in strict 90-degree side profile. No perspective changes, just facial animation. No visible far eye. Keep a straight-up vertical head angle and horizontal eyeline for each. Each sprite centred in its cell, no clipping, about 400 pixels tall with empty transparent gutters all round. Match soft realistic shading, dark hair detail, pores, subdued cool film lighting and faint warm rim from these existing sprite sheets. Show a little neck ending with a clean smooth crop at the shirt collar, no clothing or shoulders. These are expressions for the existing three adult male characters from an original survival horror game.
Left column (top and bottom): match exactly the first right-facing profile head of the dark curly-haired infected man on the FIRST input sheet Walker_Rig, gaunt weathered face, feverish pale eyes and light stubble. Centre column (top and bottom): match the first right-facing profile of the older balding grey-haired infected man with a grey beard and clouded eye from SECOND input Walker_Grey. Right column (top and bottom): match the first right-facing profile of the younger healthy South Asian hero with tousled black hair and dark stubble in the THIRD input, Ayaan_Fear.
TOP ROW: First two heads are ferocious, brow furrowed, mouths opened VERY WIDE to snap like an enraged animal, exposed realistic human teeth and dark mouth interior, distinct gap between upper and lower jaws. Third head is terrified, eyes wide and mouth open gasping, healthy human.
BOTTOM ROW: Repeat the same three profiles directly below with identical head shape, ear positions, skin tone, scale, hair and lighting, only change the mouth and eyes. First two have snarling lips pulled back over bared teeth with jaws now clenched shut in a fierce bite, intense angry squint. Last hero grimaces hard in pain, teeth clenched, eyes squeezed shut.
No wounds, no blood. No props, lettering, dividing lines, frames, shadows on backdrop, or backgrounds. All six isolated assets on true alpha transparency.
```
