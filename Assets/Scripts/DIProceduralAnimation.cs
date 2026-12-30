using UnityEngine;

public class DIProceduralAnimation : MonoBehaviour
{
    Transform leftLeg, rightLeg, leftArm, rightArm, leftElbow, rightElbow, leftKnee, rightKnee;
    Quaternion leftLegRest, rightLegRest, leftArmRest, rightArmRest, leftElbowRest, rightElbowRest, leftKneeRest, rightKneeRest;
    CharacterController controller;
    DIPlayer player;
    DIHealth health;
    Vector3 previousPosition;
    float phase;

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
        health = GetComponent<DIHealth>();
        previousPosition = transform.position;
    }

    void Update()
    {
        float dt = Mathf.Max(Time.deltaTime, .0001f);
        Vector3 velocity = controller ? controller.velocity :
            (transform.position - previousPosition) / dt;
        previousPosition = transform.position;
        velocity.y = 0f;

        if (health && health.IsDown) return;
        if (player && player.IsStomping) return;

        float speed = velocity.magnitude;
        float blend = Mathf.Clamp01(speed / 3.5f);
        if (speed > .08f) phase += dt * Mathf.Clamp(speed, 0f, 6f) * 2.6f;

        float legSwing = Mathf.Sin(phase) * 27f * blend;
        float armSwing = Mathf.Sin(phase) * 15f * blend;

        if (leftLeg) leftLeg.localRotation = Quaternion.Slerp(
            leftLeg.localRotation, leftLegRest * Quaternion.Euler(legSwing, 0, 0), 12f * dt);
        if (rightLeg) rightLeg.localRotation = Quaternion.Slerp(
            rightLeg.localRotation, rightLegRest * Quaternion.Euler(-legSwing, 0, 0), 12f * dt);
        float leftKneeBend = Mathf.Max(0f, -legSwing) * .72f;
        float rightKneeBend = Mathf.Max(0f, legSwing) * .72f;
        if (leftKnee) leftKnee.localRotation = Quaternion.Slerp(
            leftKnee.localRotation, leftKneeRest * Quaternion.Euler(leftKneeBend, 0, 0), 12f * dt);
        if (rightKnee) rightKnee.localRotation = Quaternion.Slerp(
            rightKnee.localRotation, rightKneeRest * Quaternion.Euler(rightKneeBend, 0, 0), 12f * dt);
        if (leftArm) leftArm.localRotation = Quaternion.Slerp(
            leftArm.localRotation, leftArmRest * Quaternion.Euler(-armSwing, 0, 0), 10f * dt);
        if (rightArm) rightArm.localRotation = Quaternion.Slerp(
            rightArm.localRotation, rightArmRest * Quaternion.Euler(armSwing, 0, 0), 10f * dt);
        float elbowBend = 9f * blend;
        if (leftElbow) leftElbow.localRotation = Quaternion.Slerp(
            leftElbow.localRotation, leftElbowRest * Quaternion.Euler(8f + elbowBend + Mathf.Max(0f, -legSwing) * .18f, 0, 0), 9f * dt);
        if (rightElbow) rightElbow.localRotation = Quaternion.Slerp(
            rightElbow.localRotation, rightElbowRest * Quaternion.Euler(8f + elbowBend + Mathf.Max(0f, legSwing) * .18f, 0, 0), 9f * dt);
    }
}
