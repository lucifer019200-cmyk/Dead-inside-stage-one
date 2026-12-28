# DEAD INSIDE — Unity Stage One Project

This ZIP is a **complete Unity project folder structure**, not only an Assets export.

## Open
1. Extract the entire ZIP.
2. In Unity Hub choose **Add > Add project from disk**.
3. Select the extracted `DEAD_INSIDE_Unity_Stage1_Project` folder.
4. Open it with **Unity 2022.3 LTS**.
5. Wait for import, then run **Dead Inside > Create Stage One Test Scene** from the Unity menu.

## Current playable foundation
- Third-person CharacterController movement and camera follow
- Dash
- Sword block and timed parry logic
- Right-leg Ground Stomp with Humanoid right-foot IK, shockwave, area damage and knockback
- Health and energy components
- Enemy damage receiver
- Editor tool to generate a basic test arena with placeholder enemies

## Important limitations
This is a clean starter prototype, not a finished commercial game or ready APK. The test scene uses capsule placeholders. Final Castiel/Kayan models, Humanoid Avatar, animation clips/controller, enemy AI/attacks, shop, potion inventory, skills UI, story, checkpoint/save UI, audio assets, and device testing still need to be implemented.
For the Ground Stomp leg motion, assign a Humanoid model and Animator Controller with a `GroundStomp` trigger/state, enable IK Pass on the Animator layer, and assign an actual stomp animation clip. The code includes procedural right-foot IK but cannot generate polished character animation by itself.

## Android
The project is configured with package ID `com.deadinside.stageone`, minimum Android API 23, and IL2CPP backend. Install the Android Build Support module (SDK/NDK + OpenJDK) for the selected Unity editor before building.
