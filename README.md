# DEAD INSIDE — Stage One Prototype

This repository currently contains the Unity C# gameplay prototype and reference images. It is **not a finished game or a ready-to-install APK**.

## Open in Unity

1. Create or open a Unity **2022.3 LTS** project.
2. Copy this repository's `Assets`, `Packages`, and `ProjectSettings` folders into the project, or add the repository folder through Unity Hub if Unity accepts it.
3. Allow Unity to import scripts and generate missing Unity metadata/default project settings.
4. In the Unity Editor, use **DEAD INSIDE → CREATE ORIGINAL STAGE ONE** if the scenes have not been generated.
5. Open `Assets/Scenes/MainMenu.unity` and test in Play Mode.

The editor setup script generates temporary Main Menu and Stage One scenes. The scenes themselves are generated assets and are not currently committed in this repository.

## Implemented prototype systems

- Third-person CharacterController movement and follow camera.
- Dash/dodge action.
- Sword combo and heavy attack.
- Shield block with a short timed parry window and enemy stagger response.
- Ground Stomp with a procedural right-leg swing, two ground-fracture pulses, area damage and knockback/stagger.
- Health, energy, potion use, Kayan companion follow/combat/revive.
- Enemies and two boss encounters: The Fallen Knight and The Abyss Lord.
- Checkpoints that restore Castiel and Kayan, progression, pickups and stage-exit condition.
- First-launch English/Arabic selection, a three-page text intro, and Low/Medium/High quality presets.

## Important limitations

- Castiel, Kayan, enemies, buildings, props and weapons are currently assembled from Unity primitive shapes. The character reference images are present, but final rigged character/enemy models are not.
- There are no imported animation clips, Animator Controllers, voice-over, music or sound-effect assets in the repository. The Ground Stomp leg movement is procedural placeholder motion, not a final character animation.
- The intro currently displays text; it does not include recorded narration or subtitles timed to voice.
- The HUD still has three locked future-skill placeholders. No extra Castiel skill has been invented or assigned to those slots.
- The game has not been compiled and device-tested from this branch. The Android package identifier, minimum API, IL2CPP setting, Android SDK/NDK and signing configuration must be checked in Unity before release.
- This prototype needs additional art, animation, audio, gameplay balancing, performance optimization and Android testing before it can be called a finished game.

## Character design lock

Use `Assets/ReferenceArt/Castiel_and_Kayan_Official_Reference.jpg` and the other images in `Assets/ReferenceArt/` as the visual source of truth. Keep Castiel visibly taller/broader with the red scarf, and Kayan shorter/slimmer with the blue scarf. Do not replace these designs with unrelated characters.
