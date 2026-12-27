# DEAD INSIDE — Stage One

Unity 2022.3 Android/editor prototype. Open this folder in Unity Hub, open
`Assets/Scenes/StageOne.unity`, and press Play. For an APK, install Android
Build Support, switch the Build Settings platform to Android, then build.

**Controls:** WASD/arrows move; J/Space attack; K power attack (hold the mobile
button to charge); L Shadow Arc; Q dodge; P potion; Escape pause. On touch,
use the left joystick and right-side buttons. Drag HUD controls after enabling
**Move HUD** in Settings.

Stage One has a generated abandoned village, three regular enemy archetypes,
one-, four-, and six-enemy encounter groups, exactly two bosses, four widely
spaced checkpoints, chests and dropped loot, upgrades, potions, Kayan's
downed/recovery state, English/Arabic menus, persistent saves, combat HUD,
quality/audio/camera settings, and the uploaded MP3. The death screen offers
only Home and the last checkpoint. The original special is named **Shadow
Arc** because no other skill name was available in the project context.

**Asset note:** The supplied images and soundtrack are included. The brothers
are playable low-poly procedural placeholders, not rigged models matching the
references; the combined brothers image is used on the menu/loading screens.
Dialogue is subtitled, not voice-acted. Unity and the Android SDK were not
available here, so this source project has not been built into or tested as an
APK. The source archive size is not a quality target; Unity's Android runtime
is added during an actual build. Arabic uses a bundled font with presentation
glyphs and contextual shaping; its final appearance still needs verification
in Unity on-device.
