Animated Pickups & Loot for Unity
=================================
Version 1.4.0, by Kibbitz.

Animated 64 px pickups: coins, gems, chests, potions, keys, hearts, power-up orbs, popups and
digits.

WHAT IS INSIDE
  ./          1 files
  sheets/64/  37 files

IMPORT SETTINGS (already applied)
  the 195 sprites (all categories and the digits) as 64 px Sprites, every frame sliced into a named
  sprite from the Aseprite JSON (for example coin-gold-3), 64 pixels per unit so one sprite is one
  Unity unit.

DEMO SCENES (Demo/)
  Coins-and-Gems.unity                        Coins and Gems
  Chests-and-Keys.unity                       Chests and Keys
  Potions-Food-and-Hearts.unity               Potions, Food and Hearts
  Power-ups-Orbs-and-Glows.unity              Power-ups, Orbs and Glows
  Weapons-Ammo-and-Extras.unity               Weapons, Ammo and Extras
  Open a scene and press Play to see the animations; the layout scales to any Game view size. The
  Demo folder only holds the scenes and their demo animations, so you can delete it when you no
  longer need it.

HOW TO USE
  Sprites: drag one into the Scene (SpriteRenderer) or set it as the Source Image of a UI Image.
  Sheets are already sliced into named frames (Sprite Mode Multiple): open the arrow next to the
  texture to pick a frame, or select the frames and drag them into the Scene to make an animation.

RENDER PIPELINES
  Built-in, URP and HDRP: the package ships images with their import settings and no
  pipeline-specific materials. The demo scenes use only uGUI and SpriteRenderer and were built in
  URP.

REQUIREMENTS
  Unity 6.6 or newer.
