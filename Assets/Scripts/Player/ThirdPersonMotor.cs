using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonMotor : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float runSpeed = 7.5f;
    public float jumpHeight = 1.3f;
    public float gravity = -20f;
    public Transform cameraTransform;
    CharacterController controller;
    Vector3 verticalVelocity;
    Vector2 mobileMove;
    bool jumpQueued;
    bool runHeld;

    void Awake() { controller = GetComponent<CharacterController>(); }
    public void SetMove(Vector2 value) { mobileMove = Vector2.ClampMagnitude(value, 1); }
    public void QueueJump() { jumpQueued = true; }
    public void SetRun(bool value) { runHeld = value; }

    void Update()
    {
        Vector2 input = mobileMove;
#if UNITY_EDITOR || UNITY_STANDALONE
        input += new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetKeyDown(KeyCode.Space)) jumpQueued = true;
        runHeld |= Input.GetKey(KeyCode.LeftShift);
#endif
        input = Vector2.ClampMagnitude(input, 1);
        Vector3 forward = cameraTransform ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform ? cameraTransform.right : Vector3.right;
        forward.y = 0; right.y = 0;
        forward.Normalize(); right.Normalize();
        Vector3 move = forward * input.y + right * input.x;
        if (move.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 14f * Time.deltaTime);
        }
        controller.Move(move * (runHeld ? runSpeed : moveSpeed) * Time.deltaTime);
        if (controller.isGrounded && verticalVelocity.y < 0) verticalVelocity.y = -2f;
        if (jumpQueued && controller.isGrounded)
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        jumpQueued = false;
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
        runHeld = false;
    }
}
