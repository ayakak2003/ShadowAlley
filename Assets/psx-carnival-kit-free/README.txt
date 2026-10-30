PSX Carnival Kit Free
=====================

15 PS1-style pieces to build a carnival's midway, taken from PSX Carnival Kit (132 pieces for a
carnival shut for the season: the arch and the ticket booth, game booths, the carousel and the
ferris wheel, the ghost train and the fun house, the big top, the backlot, the clowns, a level to
solve): https://heyheythere.itch.io/psx-carnival-kit
Low-poly, one point-filtered texture atlas, the shading baked into vertex colours, real-world
scale (1 unit = 1 metre).

What's in the zip
-----------------
glb/        one file per piece, with its animations (the best format for Godot, Blender, three.js)
fbx/        one file per piece, with its animations as takes (Unreal, Unity, most 3D apps)
obj/        one file per piece, still (any 3D app)
textures/   atlas.png, the one texture every piece uses, and the seamless canvas, plywood, deck
            and midway earth textures it tiles from, 128x128 a metre, for your own geometry
icons/      an icon per piece, 256x256 PNG with transparency
props.json  every piece: title, group, size, triangles, parts and animations
blender/    every piece in one .blend, the atlas packed in
addons/     the Godot addon, psx_carnival_kit/: this folder is a Godot 4.3+ project that
            opens on its gallery (.gdignore keeps Godot out of the other folders)

Laying it out
-------------
The ground is 4 x 4 m tiles centred on multiples of 4, their tops at 0, as PSX Forest's: the
midway's earth, and its edge with grass to the front, turned to where the grass is. The booths,
the striker, the ticket booth and the light poles stand on it at 0, their fronts facing -Y in
Blender (+Z in Godot, -Z in Unity). The light poles go 6 m apart, a pennant line between them on
the same line. The booth key goes on the striker's stand.

Godot 4.3 and later
-------------------
Copy addons/psx_carnival_kit/ into your project's addons/ folder. Each piece is a scene in
props/: drag it into your level and turn on grid snapping at 1 m. It has a box collider
(StaticBody3D) on each of its parts: the ticket booth's door moves with it. A piece with
animations has an AnimationPlayer:

    high_striker.get_node("AnimationPlayer").play("strike")   # high_striker: the piece in your level

The ticket booth, the striker, the booths and the light poles are machines: their scene root has
machine.gd. A use rings the striker's bell and lights the booths and the poles; the ticket booth
takes its key, then opens:

    ticket_booth.use(carried)                 # takes the booth key from the player's items

demo/gallery.tscn shows every piece: drag to turn, arrows to browse, A for all of them.
PSX Carnival Kit uses the same addon folder: it installs over this one.
The catalog is lit without distance fog so the whole collection stays visible.
The pieces use one material, props.tres: the atlas times the vertex colours, lit, so your lights
fall on them. For the full PS1 look (vertex snap, affine textures, 240p, dither), our PSX Look
shaders turn them over in one line: https://heyheythere.itch.io/psx-look
With PSX Look in res://addons/psx_look/, the gallery shows the pieces through it (P toggles it).

Other engines and apps
----------------------
Use fbx/, glb/ or obj/ with textures/atlas.png. Set the texture's filtering to nearest/point and
turn off mipmaps for the crisp PS1 texels, and multiply it by the vertex colours (the baked
shading) in your material.

License: CC BY 4.0, see LICENSE.txt for the credit line. Made by heyheythere: https://heyheythere.itch.io
