using System.Collections.Generic;
using UnityEngine;

public class DIProceduralAnimation : MonoBehaviour
{
    Transform leftLeg, rightLeg, leftArm, rightArm, leftElbow, rightElbow, leftKnee, rightKnee, scarfTailLeft, scarfTailRight, coatTailLeft, coatTailRight, head, leftEye, rightEye, leftIris, rightIris, leftPupil, rightPupil, leftEyebrow, rightEyebrow, mouth, longHair, hairStrandLeft, hairStrandRight, castielFringeLeft, castielFringeRight, kayanFringe, kayanSideLock;
    Vector3 leftEyeScale, rightEyeScale, leftIrisScale, rightIrisScale, leftPupilScale, rightPupilScale, leftPupilRestPosition, rightPupilRestPosition, mouthScale;
    Quaternion leftLegRest, rightLegRest, leftArmRest, rightArmRest, leftElbowRest, rightElbowRest, leftKneeRest, rightKneeRest, scarfLeftRest, scarfRightRest, coatLeftRest, coatRightRest, headRest, leftEyebrowRest, rightEyebrowRest, longHairRest, hairStrandLeftRest, hairStrandRightRest, castielFringeLeftRest, castielFringeRightRest, kayanFringeRest, kayanSideLockRest;
    CharacterController controller;
    DIPlayer player;
    DIAICompanion companion;
    DIHealth health;
    DIShield shield;
    TrailRenderer swordTrail;
    Vector3 previousPosition;
    float phase;
    float blinkOffset;
    readonly List<Mesh> generatedMeshes=new List<Mesh>();

    void Start()
    {
        leftLeg = transform.Find("Left Leg Pivot");
        rightLeg = transform.Find("Right Leg Pivot");
        leftKnee = leftLeg ? leftLeg.Find("Left Knee Pivot") : null;
        rightKnee = rightLeg ? rightLeg.Find("Right Knee Pivot") : null;
        leftArm = transform.Find("Left Arm Pivot");
        rightArm = transform.Find("Right Arm Pivot");
        leftElbow = leftArm ? leftArm.Find("Left Elbow Pivot") : null;
        rightElbow = rightArm ? rightArm.Find("Right Elbow Pivot") : null;
        scarfTailLeft = transform.Find("Scarf Tail Left");
        scarfTailRight = transform.Find("Scarf Tail Right");
        coatTailLeft = transform.Find("Back Coat Left Tail");
        coatTailRight = transform.Find("Back Coat Right Tail");
        head = transform.Find("Human head");
        leftEye = head ? head.Find("Left Eye") : null;
        rightEye = head ? head.Find("Right Eye") : null;
        leftIris = head ? head.Find("Left Iris") : null;
        rightIris = head ? head.Find("Right Iris") : null;
        leftPupil = head ? head.Find("Left Pupil") : null;
        rightPupil = head ? head.Find("Right Pupil") : null;
        leftEyebrow = head ? head.Find("Left Eyebrow") : null;
        rightEyebrow = head ? head.Find("Right Eyebrow") : null;
        mouth = head ? head.Find("Mouth") : null;
        longHair = head ? head.Find("Castiel Long Ponytail Core") : null;
        hairStrandLeft = head ? head.Find("Castiel Ponytail Left Lock") : null;
        hairStrandRight = head ? head.Find("Castiel Ponytail Right Lock") : null;
        castielFringeLeft = head ? head.Find("Castiel Swept Fringe Left") : null;
        castielFringeRight = head ? head.Find("Castiel Swept Fringe Right") : null;
        kayanFringe = head ? head.Find("Kayan Fringe Center") : null;
        kayanSideLock = head ? head.Find("Kayan Side Hair Left") : null;
        if(leftEye)leftEyeScale=leftEye.localScale;
        if(rightEye)rightEyeScale=rightEye.localScale;
        if(leftIris)leftIrisScale=leftIris.localScale;
        if(rightIris)rightIrisScale=rightIris.localScale;
        if(leftPupil){leftPupilScale=leftPupil.localScale;leftPupilRestPosition=leftPupil.localPosition;}
        if(rightPupil){rightPupilScale=rightPupil.localScale;rightPupilRestPosition=rightPupil.localPosition;}
        if(mouth)mouthScale=mouth.localScale;
        blinkOffset = Mathf.Abs(transform.position.x * .37f + transform.position.z * .19f);
        if (scarfTailLeft) scarfLeftRest = scarfTailLeft.localRotation;
        if (scarfTailRight) scarfRightRest = scarfTailRight.localRotation;
        if (coatTailLeft) coatLeftRest = coatTailLeft.localRotation;
        if (coatTailRight) coatRightRest = coatTailRight.localRotation;
        if (head) headRest = head.localRotation;
        if(longHair)longHairRest=longHair.localRotation;
        if(hairStrandLeft)hairStrandLeftRest=hairStrandLeft.localRotation;
        if(hairStrandRight)hairStrandRightRest=hairStrandRight.localRotation;
        if(castielFringeLeft)castielFringeLeftRest=castielFringeLeft.localRotation;
        if(castielFringeRight)castielFringeRightRest=castielFringeRight.localRotation;
        if(kayanFringe)kayanFringeRest=kayanFringe.localRotation;
        if(kayanSideLock)kayanSideLockRest=kayanSideLock.localRotation;
        if (leftLeg) leftLegRest = leftLeg.localRotation;
        if (rightLeg) rightLegRest = rightLeg.localRotation;
        if (leftKnee) leftKneeRest = leftKnee.localRotation;
        if (rightKnee) rightKneeRest = rightKnee.localRotation;
        if (leftArm) leftArmRest = leftArm.localRotation;
        if (rightArm) rightArmRest = rightArm.localRotation;
        if (leftElbow) leftElbowRest = leftElbow.localRotation;
        if (rightElbow) rightElbowRest = rightElbow.localRotation;
        controller = GetComponent<CharacterController>();
        player = GetComponent<DIPlayer>();
        companion = GetComponent<DIAICompanion>();
        health = GetComponent<DIHealth>();
        shield = GetComponent<DIShield>();
        swordTrail = GetComponentInChildren<TrailRenderer>(true);
        if(swordTrail){swordTrail.emitting=false;swordTrail.Clear();}
        previousPosition = transform.position;

        // Runtime-only mesh merging avoids storing transient Mesh objects in scene assets.
        CombineCharacterParts(transform);
        CombineCharacterParts(head);
        CombineCharacterParts(leftArm);
        CombineCharacterParts(leftElbow);
        CombineCharacterParts(rightArm);
        CombineCharacterParts(rightElbow);
        CombineCharacterParts(leftLeg);
        CombineCharacterParts(rightLeg);
        CombineCharacterParts(leftKnee);
        CombineCharacterParts(rightKnee);
    }

    void CombineCharacterParts(Transform parent)
    {
        if(!parent)return;
        Dictionary<Material,List<CombineInstance>> groups=new Dictionary<Material,List<CombineInstance>>();
        List<GameObject> originals=new List<GameObject>();
        for(int i=0;i<parent.childCount;i++)
        {
            Transform child=parent.GetChild(i);
            if(child.name=="Human head"||child.name=="Left Eye"||child.name=="Right Eye"||child.name=="Left Iris"||child.name=="Right Iris"||child.name=="Left Pupil"||child.name=="Right Pupil"||child.name=="Left Eyebrow"||child.name=="Right Eyebrow"||child.name=="Mouth"||child.name=="Long tied hair"||child.name=="Left Loose Hair Strand"||child.name=="Right Loose Hair Strand"||child.name=="Castiel Swept Fringe Left"||child.name=="Castiel Swept Fringe Right"||child.name=="Kayan Swept Front Fringe"||child.name=="Kayan Side Hair Lock"||child.name=="Castiel Long Ponytail Core"||child.name=="Castiel Ponytail Left Lock"||child.name=="Castiel Ponytail Right Lock"||child.name=="Castiel Swept Fringe Left"||child.name=="Castiel Swept Fringe Right"||child.name=="Kayan Fringe Center"||child.name=="Kayan Side Hair Left"||child.name=="Scarf Tail Left"||child.name=="Scarf Tail Right"||child.name=="Back Coat Left Tail"||child.name=="Back Coat Right Tail"||child.name=="Castiel - Iron Greatsword"||child.name=="Kayan - Fallen Sword")continue;
            MeshFilter filter=child.GetComponent<MeshFilter>();
            MeshRenderer renderer=child.GetComponent<MeshRenderer>();
            if(!filter||!filter.sharedMesh||!renderer||!renderer.sharedMaterial)continue;
            Material material=renderer.sharedMaterial;
            if(!groups.TryGetValue(material,out List<CombineInstance> instances))
            {
                instances=new List<CombineInstance>();
                groups.Add(material,instances);
            }
            CombineInstance combine=new CombineInstance();
            combine.mesh=filter.sharedMesh;
            combine.transform=parent.worldToLocalMatrix*child.localToWorldMatrix;
            instances.Add(combine);
            originals.Add(child.gameObject);
        }
        foreach(KeyValuePair<Material,List<CombineInstance>> group in groups)
        {
            GameObject combined=new GameObject(parent.name+" - Character Mesh");
            combined.transform.SetParent(parent,false);
            Mesh mesh=new Mesh();
            mesh.name=combined.name;
            mesh.CombineMeshes(group.Value.ToArray(),true,true,false);
            generatedMeshes.Add(mesh);
            combined.AddComponent<MeshFilter>().sharedMesh=mesh;
            combined.AddComponent<MeshRenderer>().sharedMaterial=group.Key;
        }
        for(int i=0;i<originals.Count;i++)Destroy(originals[i]);
    }

    void OnDestroy()
    {
        for(int i=0;i<generatedMeshes.Count;i++)
            if(generatedMeshes[i])Destroy(generatedMeshes[i]);
        generatedMeshes.Clear();
    }

    void Update()
    {
        float dt = Mathf.Max(Time.deltaTime, .0001f);
        Vector3 velocity = controller ? controller.velocity :
            (transform.position - previousPosition) / dt;
        previousPosition = transform.position;
        velocity.y = 0f;

        if (health && health.IsDown) return;

        // Keep the upper-body brace active during the stomp. DIPlayer owns the
        // right-leg impact rotation, so this animator must not overwrite that leg.
        float speed = velocity.magnitude;
        float blend = Mathf.Clamp01(speed / 3.5f);
        if (speed > .08f) phase += dt * Mathf.Clamp(speed, 0f, 6f) * 2.6f;

        float legSwing = Mathf.Sin(phase) * 27f * blend;
        float armSwing = Mathf.Sin(phase) * 15f * blend;
        float idleBreath = Mathf.Sin(Time.time * 1.65f) * (1f - blend) * 2.2f;
        // Small independent idle motion keeps both brothers from looking frozen
        // when standing still, without changing their gameplay root transforms.
        float idleSway = Mathf.Sin(Time.time * 1.12f + (transform.position.x * .7f)) * (1f - blend);
        float idleElbow = Mathf.Sin(Time.time * 1.42f + .8f) * (1f - blend) * 2.4f;
        bool attacking = (player && player.IsAttacking) || (companion && companion.IsAttacking);
        bool finishing = player && player.IsFinishing;
        bool dodging = player && player.IsDodging;
        bool stomping = player && player.IsStomping;
        bool blocking = shield && shield.IsBlocking;
        float guardLean = blocking ? 1f : 0f;
        if(swordTrail)
        {
            bool showBladeTrail=attacking||finishing;
            if(swordTrail.emitting!=showBladeTrail)
            {
                swordTrail.emitting=showBladeTrail;
                if(!showBladeTrail)swordTrail.Clear();
            }
        }

        float leftLegPose = legSwing - guardLean * 5f;
        float rightLegPose = -legSwing + guardLean * 5f;
        float leftArmPose = -armSwing + idleBreath + idleSway * 2.1f;
        float rightArmPose = armSwing - idleBreath - idleSway * 1.7f;
        float leftElbowPose = 8f + 9f * blend + Mathf.Max(0f, -legSwing) * .18f + idleElbow;
        float rightElbowPose = 8f + 9f * blend + Mathf.Max(0f, legSwing) * .18f - idleElbow * .8f;

        if(attacking || finishing)
        {
            leftArmPose -= finishing ? 34f : 19f;
            rightArmPose += finishing ? -42f : 24f;
            leftElbowPose += finishing ? 38f : 18f;
            rightElbowPose += finishing ? 28f : 12f;
        }
        if(dodging)
        {
            leftArmPose -= 24f;
            rightArmPose += 30f;
            leftElbowPose += 24f;
            rightElbowPose += 24f;
            leftLegPose -= 12f;
            rightLegPose += 12f;
        }
        if(blocking)
        {
            // Raised guard: bring the lead arm across the chest and brace the sword arm.
            leftArmPose -= 42f;
            rightArmPose -= 13f;
            leftElbowPose += 34f;
            rightElbowPose += 17f;
        }
        if(stomping)
        {
            leftLegPose += 18f;
            rightLegPose -= 48f;
            leftArmPose -= 28f;
            rightArmPose -= 28f;
            leftElbowPose += 20f;
            rightElbowPose += 20f;
        }

        if (leftLeg) leftLeg.localRotation = Quaternion.Slerp(
            leftLeg.localRotation, leftLegRest * Quaternion.Euler(leftLegPose, 0, 0), 12f * dt);
        if (rightLeg && !stomping) rightLeg.localRotation = Quaternion.Slerp(
            rightLeg.localRotation, rightLegRest * Quaternion.Euler(rightLegPose, 0, 0), 12f * dt);
        float idleKneeShift = Mathf.Sin(Time.time * .92f + blinkOffset) * (1f - blend) * 1.25f;
        float leftKneeBend = Mathf.Max(0f, -leftLegPose) * .72f + (stomping ? 10f : 0f) + idleKneeShift;
        float rightKneeBend = Mathf.Max(0f, -rightLegPose) * .72f - idleKneeShift;
        if (leftKnee) leftKnee.localRotation = Quaternion.Slerp(
            leftKnee.localRotation, leftKneeRest * Quaternion.Euler(leftKneeBend, 0, 0), 12f * dt);
        if (rightKnee) rightKnee.localRotation = Quaternion.Slerp(
            rightKnee.localRotation, rightKneeRest * Quaternion.Euler(rightKneeBend, 0, 0), 12f * dt);
        if (leftArm) leftArm.localRotation = Quaternion.Slerp(
            leftArm.localRotation, leftArmRest * Quaternion.Euler(leftArmPose, 0, 0), 10f * dt);
        if (rightArm) rightArm.localRotation = Quaternion.Slerp(
            rightArm.localRotation, rightArmRest * Quaternion.Euler(rightArmPose, 0, 0), 10f * dt);
        if (leftElbow) leftElbow.localRotation = Quaternion.Slerp(
            leftElbow.localRotation, leftElbowRest * Quaternion.Euler(leftElbowPose, 0, 0), 9f * dt);
        if (rightElbow) rightElbow.localRotation = Quaternion.Slerp(
            rightElbow.localRotation, rightElbowRest * Quaternion.Euler(rightElbowPose, 0, 0), 9f * dt);

        float wind = Mathf.Sin(Time.time * 5.2f + phase) * (.12f + blend * .22f);
        float tailKick = dodging ? 18f : (attacking || finishing ? 11f : 0f);
        if (scarfTailLeft) scarfTailLeft.localRotation = Quaternion.Slerp(
            scarfTailLeft.localRotation, scarfLeftRest * Quaternion.Euler(-wind * 18f - tailKick, wind * 10f, wind * 8f), 7f * dt);
        if (scarfTailRight) scarfTailRight.localRotation = Quaternion.Slerp(
            scarfTailRight.localRotation, scarfRightRest * Quaternion.Euler(wind * 20f - tailKick, -wind * 12f, -wind * 9f), 7f * dt);
        float coatFlow=wind*9f+(dodging?10f:attacking||finishing?6f:0f);
        float hairFlow=wind*5f+(dodging?8f:attacking||finishing?4f:0f);
        if(longHair)longHair.localRotation=Quaternion.Slerp(longHair.localRotation,longHairRest*Quaternion.Euler(hairFlow,-hairFlow*.25f,wind*3f),5f*dt);
        if(hairStrandLeft)hairStrandLeft.localRotation=Quaternion.Slerp(hairStrandLeft.localRotation,hairStrandLeftRest*Quaternion.Euler(hairFlow*.8f,0,-hairFlow*.35f),5.5f*dt);
        if(hairStrandRight)hairStrandRight.localRotation=Quaternion.Slerp(hairStrandRight.localRotation,hairStrandRightRest*Quaternion.Euler(hairFlow,0,hairFlow*.3f),5.5f*dt);
        float fringeMotion=hairFlow*.42f+(attacking||finishing?2.5f:0f);
        if(castielFringeLeft)castielFringeLeft.localRotation=Quaternion.Slerp(castielFringeLeft.localRotation,castielFringeLeftRest*Quaternion.Euler(fringeMotion,0,-fringeMotion*.35f),6f*dt);
        if(castielFringeRight)castielFringeRight.localRotation=Quaternion.Slerp(castielFringeRight.localRotation,castielFringeRightRest*Quaternion.Euler(fringeMotion,0,fringeMotion*.3f),6f*dt);
        if(kayanFringe)kayanFringe.localRotation=Quaternion.Slerp(kayanFringe.localRotation,kayanFringeRest*Quaternion.Euler(fringeMotion,0,fringeMotion*.25f),6f*dt);
        if(kayanSideLock)kayanSideLock.localRotation=Quaternion.Slerp(kayanSideLock.localRotation,kayanSideLockRest*Quaternion.Euler(fringeMotion*.8f,0,-fringeMotion*.3f),6f*dt);
        if (coatTailLeft) coatTailLeft.localRotation=Quaternion.Slerp(
            coatTailLeft.localRotation,coatLeftRest*Quaternion.Euler(-coatFlow,wind*5f,-wind*7f),5.5f*dt);
        if (coatTailRight) coatTailRight.localRotation=Quaternion.Slerp(
            coatTailRight.localRotation,coatRightRest*Quaternion.Euler(-coatFlow*.8f,-wind*5f,wind*7f),5.5f*dt);
        // Keep the eyes outside the static mesh batches so a quick natural blink
        // can be animated without an Animator or extra runtime objects.
        float blinkPhase = Mathf.Repeat(Time.time + blinkOffset, 4.3f);
        float blink = blinkPhase < .18f ? Mathf.Sin((blinkPhase / .18f) * Mathf.PI) : 0f;
        if(leftEye)
        {
            Vector3 scale=leftEyeScale;
            scale.y=Mathf.Lerp(leftEyeScale.y,leftEyeScale.y*.08f,blink);
            leftEye.localScale=scale;
        }
        if(rightEye)
        {
            Vector3 scale=rightEyeScale;
            scale.y=Mathf.Lerp(rightEyeScale.y,rightEyeScale.y*.08f,blink);
            rightEye.localScale=scale;
        }
        if(leftIris)
        {
            Vector3 scale=leftIrisScale;
            scale.y=Mathf.Lerp(leftIrisScale.y,leftIrisScale.y*.08f,blink);
            leftIris.localScale=scale;
        }
        if(rightIris)
        {
            Vector3 scale=rightIrisScale;
            scale.y=Mathf.Lerp(rightIrisScale.y,rightIrisScale.y*.08f,blink);
            rightIris.localScale=scale;
        }
        if(leftPupil)
        {
            Vector3 scale=leftPupilScale;
            scale.y=Mathf.Lerp(leftPupilScale.y,leftPupilScale.y*.08f,blink);
            leftPupil.localScale=scale;
        }
        if(rightPupil)
        {
            Vector3 scale=rightPupilScale;
            scale.y=Mathf.Lerp(rightPupilScale.y,rightPupilScale.y*.08f,blink);
            rightPupil.localScale=scale;
        }
        // Tiny eye shifts add a focused gaze while keeping pupils inside the eye whites.
        float gazeY = attacking || finishing || blocking ? -.004f : Mathf.Sin(Time.time * .65f + blinkOffset) * .006f;
        float gazeZ = dodging ? .004f : 0f;
        if(leftPupil)leftPupil.localPosition=Vector3.Lerp(leftPupil.localPosition,leftPupilRestPosition+new Vector3(0,gazeY,gazeZ),7f*dt);
        if(rightPupil)rightPupil.localPosition=Vector3.Lerp(rightPupil.localPosition,rightPupilRestPosition+new Vector3(0,gazeY,gazeZ),7f*dt);

        // Subtle brow changes give the face a focused expression during combat and guarding.
        float browFocus = attacking || finishing ? 7f : blocking ? 11f : 0f;
        float browTilt = dodging ? 5f : 0f;
        if(leftEyebrow) leftEyebrow.localRotation=Quaternion.Slerp(
            leftEyebrow.localRotation,leftEyebrowRest*Quaternion.Euler(0,0,browFocus+browTilt),9f*dt);
        if(rightEyebrow) rightEyebrow.localRotation=Quaternion.Slerp(
            rightEyebrow.localRotation,rightEyebrowRest*Quaternion.Euler(0,0,-browFocus-browTilt),9f*dt);

        // A small mouth-scale change adds readable effort to attacks without
        // creating extra objects or requiring a facial Animator.
        if(mouth)
        {
            float mouthOpen = finishing || stomping ? 2.25f : attacking ? 1.55f : blocking ? .8f : 1f;
            Vector3 expressionScale = mouthScale;
            expressionScale.y *= mouthOpen;
            mouth.localScale = Vector3.Lerp(mouth.localScale, expressionScale, 10f * dt);
        }

        if (head)
        {
            float headScan = Mathf.Sin(Time.time * .72f + transform.position.z * .13f) * (attacking ? 1.2f : 3.2f) * (1f - blend);
            float combatPitch = stomping ? 9f : dodging ? -7f : finishing ? -8f : attacking ? -4f : 0f;
            float combatYaw = blocking ? -3f : 0f;
            float localMovementX = transform.InverseTransformDirection(velocity).x;
            float movementTilt = Mathf.Clamp(localMovementX * 1.8f, -4f, 4f) * blend;
            head.localRotation = Quaternion.Slerp(
                head.localRotation,
                headRest * Quaternion.Euler(idleBreath * .7f + guardLean * 3f + combatPitch,
                    headScan + combatYaw, (attacking || finishing ? -5f : idleSway * 1.4f) - movementTilt),
                8f * dt);
        }
    }
}
