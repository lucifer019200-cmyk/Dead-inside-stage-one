# DEAD INSIDE — Stage One

This repository contains the Unity source for the first playable-stage candidate. It is still under development and is **not yet a verified Android release**.

## Open in Unity

1. Open the project with Unity 2022.3 LTS.
2. Allow Unity to import the assets and packages.
3. In the Editor, use **DEAD INSIDE → CREATE ORIGINAL STAGE ONE**.
4. Open `Assets/Scenes/MainMenu.unity` and test the generated scenes in Play Mode.

The editor setup script generates the Main Menu and Stage One scenes. The generated scene files are not committed to the repository; they are recreated by the setup/build hook.

## Current gameplay systems

- Third-person Castiel movement with a follow camera and right-side touch-drag orbit.
- Left-side touch joystick, sword combo, heavy attack, physical Ground Stomp, dodge, shield toggle and potion controls.
- Pause/resume and return-to-menu flow.
- Castiel and Kayan have separate proportions, red/blue scarves, face details, hair strands, armor layers, shaped swords and procedural walk cycles.
- Kayan follows and fights alongside Castiel, uses collision-aware movement, can be targeted by enemies, and can be revived.
- Enemy wind-up telegraphs, stagger, parry response, boss enrage, distinct guardian armor, encounter dialogue and a contextual low-health finisher.
- Four connected regions: abandoned village, dark forest, ancient ruins and Abyss Castle.
- Region-based objectives, six checkpoints, pickups, upgrades, two bosses and a shrine stage-exit condition.
- First-launch English/Arabic choice, a three-page intro, Android system text-to-speech when an installed voice is available, and Low/Medium/High presets with frame-rate budgets (30/45/60 FPS).
- Static world geometry uses shared, tiled procedural weathering materials and runtime static batching to reduce draw calls on mobile.

## Controls

- Left side: drag to move.
- Middle-right area: drag to rotate the camera.
- Right-side buttons: sword combo, heavy attack, Ground Stomp, dodge, shield and potion.
- Pause: top-right button.
- Keyboard testing: WASD/arrows to move, mouse drag/right mouse to rotate, J/K/L for attacks, F for a contextual finisher, Shift to dodge, H for potion and C for shield.

## Art and production limitations

- The character designs still use Unity primitive geometry rather than final imported, rigged 3D character models. The Castiel/Kayan reference images remain design references, not in-game models.
- Environment structures and enemies are still primarily procedural primitive geometry. Static batching improves rendering efficiency but does not replace authored environment assets.
- Locomotion and the Ground Stomp leg movement are procedural placeholders; there are no imported animation packs or Animator Controllers.
- Intro narration uses the Android device's installed Text-to-Speech voice. It is not recorded cinematic voice acting.
- A moonlit ruined-village menu backdrop and original procedural audio: low ambient drone plus sword, impact, stomp, parry and pickup effects. These are synthesized at runtime, not recorded cinematic audio.
- The project still needs full Unity compilation, Android device testing, combat and progression balancing, art/audio production, and performance profiling before it can be called finished.

## Character design lock

Use `Assets/ReferenceArt/Castiel_and_Kayan_Official_Reference.jpg` and the other images in `Assets/ReferenceArt/` as the visual source of truth. Castiel remains the taller, broader older brother with long tied black hair and a red scarf. Kayan remains shorter and slimmer, with short black hair and a blue scarf. Both are human characters; do not add horns, wings or demonic features.
