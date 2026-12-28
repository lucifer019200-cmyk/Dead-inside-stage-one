# Character Animator setup

Create these Animator parameters (exact spelling):
- Float `MoveSpeed`
- Bool `Blocking`
- Trigger `Dash`
- Trigger `Parry`
- Trigger `GroundStomp`

Create transitions from locomotion to the corresponding states. The stomp clip should visibly lift and drive the **right leg/foot** into the ground. `PlayerMotor` also applies Humanoid right-foot IK during the stomp so the foot movement is not just a VFX effect. Enable **IK Pass** on the Animator layer for the IK callback to run.

The code fires the trigger but cannot manufacture a polished skeletal animation clip from a generic model. Use a Humanoid rig and author/assign a GroundStomp clip for the intended cinematic motion.
