# Prompt log: Week 9, Claude web conversation 01

| | |
|---|---|
| Week | 9 |
| Tool | Claude (web, claude.ai) |
| Conversation | Web 01 |
| Topic | 3D bust of Prince Mihail Sturdza on a museum pedestal for the AR app, then rig, shape keys and animations |
| Date | 2026-11-28 to 2026-11-29 |
| Prompts | 8 |

## Summary

The conversation produced a coloured, textured 3D bust of Prince Mihail Sturdza on a museum pedestal for the Unity AR app, built entirely in code with Blender 5.3 (Python module) in Claude's workspace. The model went through several rounds of corrections (cut, collar, epaulettes, sash, orders, face, ears, moustache, eyelids, colours, marble pedestal), each delivered as FBX, Blender file, textures and preview renders. In the last prompt the bust was rigged for the app: a 6-bone armature with smooth skinning, 9 shape keys for mouth and blinks, a simple mouth interior, and 5 looping or one-shot head animations, exported as sturdza.fbx with exactly named takes and checked by re-import.

## Prompts

### Prompt 1

**Prompt:**

> I'm building an Android AR app (Unity 6, URP, AR Foundation) about the Mihăileană Academy in Iași. Its founder, Prince Mihail Sturdza (ruler of Moldavia 1834-1849), will appear in the app as a speaking guide. Please create a 3D model of his bust on a museum pedestal, coloured and textured. No animation and no rig for now: first I want the model to look right; animations come later in a separate step.
>
> I've attached 9 reference pictures. How to use them:
> - The FACE and the UNIFORM come from the painted portraits and the lithograph ("MIXAIL I / MICHEL I"). They show him as ruling prince in the 1840s, in his mid-forties: dark brown, slightly wavy hair swept back and up from a high forehead; strong side-whiskers along the jaw; a full moustache with curled, turned-up ends; a shaven chin; a long straight nose; dark eyes with heavy upper lids; an oval face and a calm, dignified, slightly proud expression.
> - The two outdoor photos (Baden-Baden) and the profile photo show him OLD (later beard, bronze). Use them only for the bust's proportions and cut, the profile and the pedestal idea. Not for his age, beard or colour.
>
> The bust:
> - Head, neck and upper chest, cut in a classic bust shape: across the chest just below the medals and through the upper arms, with the epaulettes included, on a small round or square socle.
> - Fully coloured like a painted (polychrome) museum bust: natural skin tones, dark brown hair, the real uniform colours. NOT marble, NOT bronze, NOT a single colour. Realistic but slightly simplified so it reads well on a phone screen; not cartoonish.
> - Uniform, as in the paintings: a dark navy / black military tunic; a high standing collar with gold embroidery (oak-leaf pattern); heavy gold fringed epaulettes; a crimson moiré sash worn diagonally across the chest (follow the paintings for its direction); an eight-pointed silver star of an order on the chest; the oval jewelled portrait medallion; a small cross order at the collar; a row of gold buttons. Optional: the dark red velvet mantle draped over the shoulders, if it doesn't make the shape too heavy.
> - Hair, whiskers and moustache are sculpted mesh with painted texture: no particle hair or hair cards (they don't survive the export to Unity).
> - He looks straight ahead along the model's front.
>
> Prepare the face for a talking animation later (don't animate it now):
> - Clean topology around the mouth and eyes (edge loops around the mouth and eyes, a mouth that can open: lips as a closed line with a simple inner mouth behind them).
> - Eyeballs as separate objects, so they can turn and blink later; eyelids modelled.
> - The moustache as part of the head, sitting just above the upper lip, so lip movement can show under it.
>
> The pedestal:
> - A museum pedestal (plinth): a tall square column with a moulded base and top, in a warm stone (for example the reddish sandstone of the Baden-Baden pedestal) or a dark polished wood. Your choice; it should look like a museum display piece and suit the bust's colours.
> - A small brass plaque on the front reading, in three lines: MIHAIL STURDZA / DOMNUL MOLDOVEI / 1834 - 1849 (readable, not mirrored).
>
> Sizes and layout (real-world scale, metres):
> - The bust about life size: about 0.65-0.70 m from the bottom of its socle to the top of the head.
> - The pedestal about 1.10 m tall, so the face is at about 1.60-1.70 m, at eye level for an adult.
> - Objects, named exactly: "Bust" (head + chest + socle), "EyeLeft", "EyeRight", "Pedestal" (with the plaque). The bust must be usable without the pedestal (the app may show him floating without it).
> - Origins: "Pedestal" at the centre of its bottom face; "Bust" at the centre of its socle's bottom face, sitting exactly on top of the pedestal.
> - In Blender: Z up, the bust facing Blender's front (-Y, the Front view). Apply all transforms before export (scale 1, rotation 0).
>
> For a phone (mobile AR):
> - In total at most about 40,000 triangles (the face can take most of them; the pedestal stays simple).
> - Few materials: ideally one for the bust (one texture atlas), one for the eyes and one for the pedestal. All opaque: no transparency, no alpha.
> - Textures: base colour PNG, 2048 x 2048 for the bust, 1024 for the eyes and the pedestal; a normal map is welcome. Bake the ambient occlusion and the small shadows INTO the base colour (the app adds no AO of its own). No emission.
> - Smooth shading with correct, exported normals (weighted or custom split normals), no visible faceting on the face.
>
> Please deliver:
> 1. The FBX file (with the objects above, embedded or separate textures) and the texture PNGs, as downloads.
> 2. The Blender file, if you can, so it can be edited later.
> 3. Preview renders: front, three-quarter, side, and a close-up of the face, with neutral lighting.
> 4. A short report: the final size in metres, the triangle count per object, the material and texture names, and anything you simplified.
>
> We'll iterate on the look before anything else, so tell me which parts you're least sure about (likeness, colours, medals) and I'll point you to the reference that settles them.

**Attachments:**

- The prompt text above was sent as a text file attachment (b8b1bd1f-attachment.txt).
- 1795878613412_Baden-Baden-Stourdza-Kapelle-21-Michael_Stourdza-gje.jpg: outdoor photo of the old bronze bust on a reddish sandstone pedestal with a plaque (Baden-Baden).
- 1795878613413_F_rst_Michael_Stourzda_-_panoramio.jpg: outdoor photo of the same bust in a garden, pedestal with two plaques.
- 1795878613415_images_1.jpg: lithograph portrait captioned "MIXAIL I / MICHEL I", uniform with epaulettes, sash, orders and mantle.
- 1795878613416_images_2.jpg: painted portrait, dark uniform, red sash, orders, red velvet mantle, plumed hat.
- 1795878613417_images_3.jpg: brightly coloured painted portrait, gold epaulettes, red sash, star and portrait medallion.
- 1795878613418_images_4.jpg: painted portrait (faded colours) with the same uniform and orders.
- 1795878613419_images_5.jpg: small black-and-white reproduction of a portrait.
- 1795878613420_images_6.jpg: profile photo of the old bronze bust (romaniancoins watermark).
- 1795878613420_images.jpg: coloured painted portrait with warm background, plumed hat and orders.

**What was done:**

- Installed Blender 5.3 as a Python module in the workspace and built the whole model procedurally in code.
- Modelled the head and neck from a signed-distance description of the face and projected a designed mesh onto it, with edge loops around the mouth and eyes, a closed lip line with an inner mouth, modelled eyelids, and sculpted hair, whiskers and moustache (moustache curls as small tubes).
- Built the uniform (tunic, mantle, high collar, epaulettes with fringe and straps, sash from his left shoulder to his right hip, eight-pointed star, portrait medallion, oval badge, collar cross, buttons), a round socle, separate eyeballs and a reddish sandstone pedestal with a brass plaque.
- Unwrapped UVs, baked position, normal and ambient occlusion maps, and painted the textures from them (skin, hair strands, oak-leaf collar embroidery, moiré sash, orders, plaque text), with AO baked into the base colour and normal maps from height.
- Fixed problems found in test renders: helmet-like hair, a pinch at the crown, closed eye slits, eyeballs floating 1.1 m above the head (double parent transform), and a dark texture seam.
- Exported the FBX for Unity, saved the Blender file and rendered the previews.
- Reported sizes (bust 0.692 m tall, pedestal 1.10 m, eye line 1.655 m), triangle counts (26,057 total), materials and textures, simplifications and the parts it was least sure of.

**Files created or changed:** MihailSturdza_Bust.fbx, MihailSturdza_Bust.blend, T_Bust_BaseColor.png, T_Bust_Normal.png, T_Eyes_BaseColor.png, T_Pedestal_BaseColor.png, T_Pedestal_Normal.png, preview_front.png, preview_threequarter.png, preview_side.png, preview_face.png, preview_full.png, preview_plaque.png, MihailSturdza_Bust_package.zip. Working scripts (not delivered): sdf.py, head.py, body.py, assemble.py, uvbake.py, texture.py, finalize.py, rig_render.py, quickview.py, sdfview.py.

### Prompt 2

**Prompt:**

> I opened the blender file, but I see only pink on the model. how can I see the actual textures on the model?

**Attachments:** None

**What was done:**

- Explained that pink means Blender could not find the texture images, because the .blend only linked to the PNGs in the same folder.
- Packed all five textures inside the .blend and re-sent it.
- Explained how to see textures: Material Preview or Rendered viewport mode, or File, External Data, Find Missing Files.

**Files created or changed:** MihailSturdza_Bust.blend (textures packed), MihailSturdza_Bust_package.zip (updated).

### Prompt 3

**Prompt:**

> a good start, but needs improvements.
> make the pedestal look like it's made of marble
> the bust must be 'cut clean' on the bottom side (now it has a curvy form) and the underside of it must have a single color, the uniform color (now there are a bunch of colored circles on the bottom of the bust)
> the bottom button floats instead of beeing atached to the uniform
> its right shoulder pad is colored right, but the shape is not good, while the left shoulder pad is colored wrong, but has the correct color.
> on his right shoulder, the yellow part that goes between the pad and the collar clips through the uniform
> the collar and the uniform are not atached one to another, so there is a gap almost all around the collar
> make the moustache to not use 3D geometry and to be just texture
> the bottom eyelid is too closed, so it was cut to better show the eye. open the eyelid a bit more and make it whole.
> the hair should have a bit of volume on both sides, right above the ears.
> the eyebrows are a bit to big and don't have a natural shape.
> there is a random small hole in his upper lip and the bottom lip is textured to big under the mouth oppening.
> the teeth should not be visible in the default pose (closed mouth).
> the ears are not textured, nor do they have detailed geometry.
> the nose is to big and it is pointy in the middle.
> the facial hair shouldn't go so far down the neck and should cover more the cheeks.
> the face also looks a bit off. I atached a picture of it to take another look at it.

**Attachments:**

- 1795886412430_image.png: close-up crop of a painted portrait showing his face (hair, eyes, moustache, collar).

**What was done:**

- Changed the pedestal to white marble with grey veins.
- Made a flat horizontal cut with a separate underside cap in the plain uniform colour.
- Sank the buttons and the star into the cloth (measured contact gap 0.2 mm or less).
- Rebuilt both epaulettes from one mirrored model with outward-facing normals; made the strap a thin solid strip resting on the shoulder; sank the collar's lower edge into the uniform.
- Removed the 3D moustache and painted it in the texture; lowered and rounded the lower eyelid; closed the lip line; added side hair volume; drew thinner, natural brows; shrank the lower-lip colour.
- Added detailed, skin-coloured ear meshes; made the nose smaller and smoother; narrowed the jaw and thinned the lips; moved the whiskers onto the cheeks and off the neck.
- Added an outward-normals check for Unity back-face culling and fixed half-inverted epaulette fringe faces.
- Re-exported and rendered version 2 previews; reported 28,352 triangles and the remaining weaknesses (likeness, whisker edges, hair).

**Files created or changed:** MihailSturdza_Bust.fbx, MihailSturdza_Bust.blend, all five texture PNGs, preview_front.png, preview_threequarter.png, preview_side.png, preview_face.png, preview_underside.png, preview_full.png, preview_plaque.png, MihailSturdza_Bust_package.zip. Working scripts changed: sdf.py, head.py, body.py, texture.py, assemble.py, uvbake.py, finalize.py; new check_normals.py and extra_views.py.

### Prompt 4

**Prompt:**

> better, but there are still some problems:
> the collar and the uniform are still not connected
> the facial hair should go a bit less to the side of the neck and it should have a bit more of a curved end on the neck, not a sharp angle like it has now
> the bottom eyelids still have that hole in them over the iris
> the ears look pushed in the head because of the way they are just placed on the head an pushed in and the geometry on the head near the inner ear part is not adjusted to fit the ear
> the mustache looks like it's made out of 2 distinct parts: the 2 curly parts and a rectangle under the nose. the part under the nose should connect and blend naturally to the 2 curly parts.
> the decoration on the uniform (the one with the red dot in the middle) clips through the uniform with its bottom part
> the yellow button is not centered on the uniform and is put to the left (as you look at the face of the model)
> there are some red pached of red on the back of the uniform. only the middle of the back part of the uniform has the right color
> the marble texture on the pedestal doesn't look convincing

**Attachments:** None

**What was done:**

- Found and fixed a bug in the eye opening (upper and lower lid edges could be swapped), which caused the hole in the lower lid; rebuilt the rims from ordered chains.
- Found and fixed a UV-scaling bug that distorted the islands around the eyes and mouth and caused a dark stripe; fixed the lash-line paint.
- Extended the uniform up inside the collar so the collar is connected all round.
- Removed the red mantle; made the sash go around the body with clean ends at the cut.
- Made all decorations follow the curve of the chest; moved the badge onto the sash; centred the buttons.
- Painted the moustache as one continuous shape tapering into the curls; gave the whiskers a rounded lower end on the neck.
- Added an ear root on the head, seated the ears and gave them a smoother outline.
- Replaced the marble with a Carrara-style texture with directional veins.
- Re-exported and rendered version 3 previews (30,432 triangles).

**Files created or changed:** MihailSturdza_Bust.fbx, MihailSturdza_Bust.blend, texture PNGs, preview_front.png, preview_threequarter.png, preview_side.png, preview_face.png, preview_ear.png, preview_back.png, preview_underside.png, preview_full.png, preview_plaque.png, MihailSturdza_Bust_package.zip. Working scripts changed: head.py, body.py, sdf.py, texture.py, uvbake.py; new insp.py.

### Prompt 5

**Prompt:**

> better, but some changes must stil be done:
> the way the chest is built it makes him look like he has boobs. this must be fixed.
> the red band clips on the right hand on the front of the model.
> the decorations on his chest changed, for some reason, and now they are either hidden by the red band, either they clip through the uniform. also they don't resemble the real ones. look in the atached picture for a reference on how they should look like.
> the ears could be pushed just a bit in the head becuase they look like they are about to fall from his head.
> the curly part of the mustache must not extend so far towards the ears so that we make some room for the beard because now the beards is placed to much on the neck, while the majority of it should have been placed on the cheeks.
> the colors are rather matte. they should be made just a bit more pastel looking so that the model doesn't look so platic like and shiny.
> there are also 2 dotted lines that go from just under the chin to the bottom of the neck on its front side in blender. are this part of the model or they are just some feature of Blender?

**Attachments:**

- 1795899436660_image.png: Blender viewport screenshot of the bust's chest from the front (sash, orders, buttons, socle).
- 1795899451385_image.png: Blender viewport side view of the bust on the pedestal, showing the chest shape.
- 1795899761260_image.png: crop of a painted portrait showing the face, sash and the real orders.

**What was done:**

- Explained that the dotted lines are Blender's relationship lines (eyes parented to Bust), not geometry, and how to hide them.
- Replaced the two chest bulges with one broad, flatter chest.
- Made the sash rest on the outermost surface so it no longer passes through the arm; it goes under the arms at the sides.
- Found that the texture step still used the decoration positions from the first version; made geometry and texture share one set of positions.
- Rebuilt the decorations to match the painting: portrait medallion with jewelled frame, silver star with gold and red centre, new oval silver sunburst badge, red Maltese cross at the collar.
- Pushed the ears slightly into the head; shortened the moustache curls; moved the whiskers up onto the cheeks.
- Made the bust colours about 18% less saturated and slightly lighter, and the bust material rougher.
- Re-exported and rendered version 4 previews (31,116 triangles).

**Files created or changed:** MihailSturdza_Bust.fbx, MihailSturdza_Bust.blend, texture PNGs, preview_front.png, preview_chest.png, preview_threequarter.png, preview_side.png, preview_back.png, preview_face.png, preview_ear.png, preview_underside.png, preview_plaque.png, MihailSturdza_Bust_package.zip.

### Prompt 6

**Prompt:**

> very nice. only 2 things must now be changed: on the back side, on the right arm, there is a left out pice of the red band that forms a sharp, arror like head. this ponty things must be removed. the other thing is the fact that the red band must go over the yellow decoration on the left shoulder, but now it goes under it.

**Attachments:**

- 1795902040269_image.png: Blender viewport screenshot of the back of the bust, showing the sash ending in a pointed piece.

**What was done:**

- Gave the sash a straight, square end on the back instead of the pointed sliver.
- Made the sash drape over the gold strap and the inner edge of the epaulette on his left shoulder; checked that no gold vertex pokes through.
- Re-exported and rendered the back, shoulder, front and chest previews.

**Files created or changed:** MihailSturdza_Bust.fbx, MihailSturdza_Bust.blend, preview_back.png, preview_shoulder.png, preview_front.png, preview_chest.png, MihailSturdza_Bust_package.zip.

### Prompt 7

**Prompt:**

> the problem on the back side is fixed, but the red band on top of the yellow shoulder decoration is still a bit off. the red band is wider on the shoulder than on the rest of the body, so it must be narrowed a bit to get a more consistent width.

**Attachments:** None

**What was done:**

- Explained the cause: the sash was a slice of a tilted plane, about 13 cm wide on the flat shoulder top instead of 8.8 cm.
- Rebuilt the sash from a centre line with its width measured across the surface (84 to 102 mm everywhere).
- Fixed two side effects found in close-ups: a red streak on the collar (sash edge now stops outside the collar) and a gold sliver of the strap poking through the sash.
- Re-exported and rendered previews (31,524 triangles).

**Files created or changed:** MihailSturdza_Bust.fbx, MihailSturdza_Bust.blend, preview_shoulder.png, preview_shoulder_back.png, preview_back.png, preview_front.png, preview_chest.png, MihailSturdza_Bust_package.zip.

### Prompt 8

**Prompt:**

> I like the bust as it is now, so please keep everything that is already there. The next step is making him come alive when he speaks. The model goes into a Unity AR app on an Android phone. He speaks in two places: by the academy (recorded lines of 10 to 60 s) and in a question-and-answer mode, where answers of any length and in many languages are made by text to speech while the app runs.
>
> Because of that, please split the work like this:
> - The MOUTH and the BLINKS are moved by the app from the voice while it plays. For these, give me SHAPE KEYS only, not animations.
> - The HEAD and the BODY get a small skeleton and a few looping animations (idle, talking, listening, thinking, a nod). The app blends between them.
>
> KEEP EXACTLY AS THEY ARE (the app depends on them):
> - The object names and the hierarchy: MihailSturdza_Bust -> Bust (with the children EyeLeft and EyeRight) and Pedestal. Only add to it.
> - The size (0.50 x 1.79 x 0.47 m, life size), the pivot (the bottom centre of the pedestal), the axes, the facing direction and the FBX export settings you used last time. In Unity the front is still +Z and the eyes are at about y 1.655.
> - The mesh shapes, UVs, materials (M_Bust, M_Eyes, M_Pedestal) and textures. If the mouth interior below needs texture space, use an unused area of the existing T_Bust_BaseColor (same file name, same 2048 size) and tell me what changed.
> - The triangle counts, about the same (Bust ~30k, eyes 720 each, pedestal 174). A little extra for the mouth interior is fine.
> - The PEDESTAL never moves. It stays a static mesh: no bones, no skinning, no keys.
>
> 1. SKELETON (one armature, as few bones as possible, at most 8)
> - Root: at the origin, never animated.
> - Chest: at the bottom of the bust. It only carries a very small breathing motion.
> - Neck, then Head (at the base of the skull).
> - Eye_L and Eye_R: at the centre of each eyeball, so the app can turn the eyes slightly toward the viewer.
> Skin the Bust mesh smoothly, with at most 4 influences per vertex (fewer is better on a phone). The collar, uniform and shoulders stay on Chest / Root, so the cut edge of the bust never moves. Skin each eye fully to its own eye bone, and parent the eye bones to Head, so the eyes always stay in their sockets when the head turns. Check the hair, the whiskers and the moustache at the head's largest turn: no tearing and no stretching into the collar.
>
> 2. SHAPE KEYS on the Bust mesh (Basis = today's face, mouth closed)
> Use exactly these names. Each one is at its full shape at 1.0, must look natural at any value from 0 to 1, and must combine with the others without breaking (the app mixes them every frame):
> - Jaw_Open: the jaw and lower lip drop, as on a clear "ah", about 1.5 cm at the chin. The moustache moves only a little with the upper lip.
> - Mouth_Round: lips pushed forward and rounded ("oo", "o").
> - Mouth_Wide: lips stretched to the sides ("ee", "i").
> - Mouth_Press: lips pressed together ("m", "b", "p").
> - Smile_Slight: a restrained, dignified half smile.
> - Brow_Raise: both eyebrows up a little (emphasis).
> - Brow_Frown: the brows drawn together a little (thinking).
> - Blink_L, Blink_R: each upper eyelid fully closed over its eye.
> When the jaw opens there must be no hole: model a simple dark mouth interior (a dark cavity, a hint of upper and lower teeth and a tongue), on the Bust mesh and its material. The sides of the cavity are only seen in shadow.
> Check these pairs at 1.0: Jaw_Open + Mouth_Round, Jaw_Open + Mouth_Wide, and Blink_L + Blink_R together with Brow_Raise.
>
> 3. ANIMATIONS (actions on the armature, 30 fps)
> - Bones only: no shape keys in any of them.
> - Every loop must join seamlessly (first frame = last frame).
> - Root never moves.
> - The motion stays calm and restrained, like a ruling prince of the 1840s: head turns at most +/-12 degrees, tilts and nods at most +/-8 degrees, breathing barely visible. Nothing cartoonish.
> The actions:
> - Idle (loop, 8 s): breathing, a slow small weight shift of the head, now and then a tiny look aside and back.
> - Talk (loop, 6 s): what the head does while he speaks: small nods on stresses, a slight tilt, a short look to one side and back to the viewer. The mouth is not in it.
> - Listen (loop, 6 s): the head slightly tilted and turned toward the viewer, attentive, with a slow small nod.
> - Think (loop, 4 s): a glance up and to one side, the head slightly raised, while he waits for the answer.
> - Nod (one shot, 1.5 s): a dignified greeting nod. It starts and ends in the Idle pose.
> All of them start and end close to the same neutral pose (head facing straight ahead), so the app can cross-fade between any two of them.
>
> 4. EXPORT
> - One FBX, sturdza.fbx, with the same settings as last time, plus: the armature; deform bones only; no leaf bones; the shape keys on; baked animation with every action as its own take, named exactly Idle, Talk, Listen, Think, Nod; no extra takes (for example no "ArmatureAction" or "Scene").
> - Embed the textures as before.
> - Also give me the .blend file.
>
> 5. CHECK BEFORE YOU DELIVER, and send me
> - Renders, front and 3/4 view, close up on the face: each shape key at 1.0, the three pairs above, and the head at the largest turn and tilt of each action.
> - A short report: the bone names and their parents, the shape key names, each action's name, length in frames, whether it loops, and the largest rotation per bone; the triangle count per object before and after; anything you changed in the textures; and anything you could not do as asked.

**Attachments:**

- The prompt text above was sent as a text file attachment (fa1e1b08-attachment.txt).

**What was done:**

- Added upper and lower teeth and a tongue to the Bust mesh (+412 triangles) with UVs in three previously empty strips of T_Bust_BaseColor (9,472 pixels changed; normal map unchanged).
- Created the 9 shape keys with the exact names (all saved at 0) and checked them, the three pairs and in-between values in renders; tuned strength, an oval jaw opening and the blink falloff.
- Built a 6-bone armature (Root, Chest, Neck, Head, Eye_L, Eye_R) and skinned the bust smoothly (at most 3 influences), with the cut edge on Root and the eyes fully on their eye bones.
- Created the actions Idle (240 frames), Talk (180), Listen (180), Think (120) as seamless loops and Nod (45) as a one-shot, rotation-only, within the requested limits, each in its own NLA strip so the takes carry the exact names.
- Checked every frame of every action against the collar with the jaw closed, half and fully open; adjusted throat and under-chin weights, nod depth and a neck-lean forward glide until nothing touched the collar.
- Found that the exporter put constant shape-key and pedestal curves into every take, which would override the app's lip-sync in Unity; changed the export so takes contain bone curves only.
- Found that bone translation keys were exported wrongly with the required "Apply Transform" setting; made all actions rotation-only.
- Verified by re-import: exactly five takes (Idle, Talk, Listen, Think, Nod), 9 shape keys, 0.0007 mm worst difference to the Blender scene over 23 sampled frames, pedestal static.
- Reported bones and parents, shape keys, actions with frames, loops and rotation maxima, triangle counts before and after (Bust 29,910 to 30,322), the texture change, and deviations (Unity root now named "sturdza" after the file, rotation-only breathing and glide, Listen's slight tilt at start and end, eye bones keyed in some actions).

**Files created or changed:** sturdza.fbx, sturdza.blend, T_Bust_BaseColor.png (three small areas changed), sturdza_package.zip, rig_renders/shapekeys_front.png, rig_renders/shapekeys_threequarter.png, rig_renders/actions_extremes_front.png, rig_renders/actions_extremes_threequarter.png. Working scripts (not delivered): rig.py, render_keys.py, render_actions.py, check_anim.py, export_rig.py.

## Outputs used in the project

| Output | Made in prompt | Notes |
|---|---|---|
| MihailSturdza_Bust.fbx | 1, 3, 4, 5, 6, 7 | Static bust; replaced in each round, final static version from prompt 7 |
| MihailSturdza_Bust.blend | 1, 2, 3, 4, 5, 6, 7 | Textures packed from prompt 2; final static version from prompt 7 |
| T_Bust_BaseColor.png | 1, 3, 4, 5, 8 | Repainted in each round; in prompt 8 only three small unused areas changed |
| T_Bust_Normal.png | 1, 3, 4, 5 | Unchanged in prompt 8 |
| T_Eyes_BaseColor.png | 1, 3, 4, 5 | |
| T_Pedestal_BaseColor.png | 1, 3, 4 | Sandstone in prompt 1, marble from prompt 3, improved marble in prompt 4 |
| T_Pedestal_Normal.png | 1, 3, 4 | |
| Preview renders (preview_*.png) | 1, 3, 4, 5, 6, 7 | For review; replaced in each round |
| MihailSturdza_Bust_package.zip | 1, 2, 3, 4, 5, 6, 7 | Bundle of the files above; replaced in each round |
| sturdza.fbx | 8 | Rigged model with shape keys and takes Idle, Talk, Listen, Think, Nod; for the app |
| sturdza.blend | 8 | Rigged Blender file, textures packed |
| rig_renders (4 contact sheets) | 8 | Check renders of shape keys and action extremes |
| sturdza_package.zip | 8 | Bundle of the rigged deliverables |
