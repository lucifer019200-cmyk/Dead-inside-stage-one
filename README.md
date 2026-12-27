# DEAD INSIDE — Stage One (Rebuilt Prototype)

This is a rebuilt Unity project scaffold for an Android-friendly third-person dark-fantasy action RPG prototype.

## Included
- Unity project folders and package manifest
- C# gameplay systems: player movement, camera follow, touch controls, combat, enemies, health, skills, potions, shop, save data, HUD
- Editor scene generator that creates a playable greybox Stage One arena
- Original generated WAV sound effects and ambient/boss music loops
- Character reference slots and instructions for importing the exact Castiel, Kayan, Frost Lord, and Shadow King reference art

## Important limitations
This ZIP is a real Unity project scaffold, not a finished commercial game or APK. Character meshes/rigs/animations are not included as finished assets. The scene generator creates temporary primitive placeholder characters and environment geometry. Replace these with the exact approved character models and animations when available. Audio files are original synthesized prototype sounds, not recorded professional sound design.

## Open
1. Extract the ZIP.
2. In Unity Hub, choose **Add project from disk** and select this folder.
3. Open with Unity 2022.3 LTS or a compatible newer Unity version.
4. Wait for import, then use **Tools > DEAD INSIDE > Build Stage One Scene**.
5. Open `Assets/Scenes/StageOne.unity` and press Play.

## Android
Switch platform using File > Build Profiles (or Build Settings in older Unity), select Android, then configure your Android SDK/NDK and build. The project is configured for portrait-independent landscape gameplay; verify device resolution and touch layout before release.

## Character art
Place the approved character models/textures in:
- `Assets/Art/Characters/Castiel`
- `Assets/Art/Characters/Kayan`
- `Assets/Art/Characters/FrostLord`
- `Assets/Art/Characters/ShadowKing`

Do not rename the reference identities. The current primitive placeholders are not final character designs.
