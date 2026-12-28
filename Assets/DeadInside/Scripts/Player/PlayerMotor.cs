using System.Collections;
using UnityEngine;

namespace DeadInside
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [Header("References")]
        public Transform cameraTransform;
        public Animator animator;
        public PlayerVitals vitals;

        [Header("Movement")]
        public float moveSpeed = 4.2f;
        public float rotationSpeed = 14f;
        public float gravity = -22f;
        public float jumpHeight = 1.1f;

        [Header("Dash")]
        public float dashSpeed = 11f;
        public float dashDuration = 0.22f;
        public float dashCooldown = 1.0f;

        [Header("Block / Parry")]
        [Range(0f, 1f)] public float blockDamageMultiplier = 0.25f;
        public float parryWindow = 0.24f;

        [Header("Ground Stomp — Right Leg")]
        public float stompEnergyCost = 32f;
        public float stompCooldown = 4f;
        public float stompRadius = 4.2f;
        public float stompDamage = 48f;
        public float stompKnockback = 7f;
        public float stompWindup = 0.38f;
        public float stompRecovery = 0.42f;
        public LayerMask enemyLayers = ~0;
        public GameObject shockwavePrefab;
        public AudioSource audioSource;
        public AudioClip dashClip;
        public AudioClip stompClip;
        public AudioClip parryClip;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector3 dashDirection;
        private bool dashing;
        private bool blocking;
        private bool stomping;
        private float nextDashTime;
        private float nextStompTime;
        private float blockStartedAt;
        private float stompStartedAt;
        private float stompIKWeight;
        private Vector3 stompFootTarget;

        public bool IsBlocking => blocking;
        public bool IsStomping => stomping;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (vitals == null) vitals = GetComponent<PlayerVitals>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (dashing || stomping) { ApplyGravity(); return; }

            Vector2 input = MobileInput.Instance != null ? MobileInput.Instance.Move : ReadKeyboardMove();
            Vector3 forward = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : transform.forward;
            Vector3 right = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : transform.right;
            Vector3 move = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);

            if (move.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(move, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            controller.Move(move * moveSpeed * (blocking ? 0.45f : 1f) * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            ApplyGravity();

            if (animator != null)
            {
                animator.SetFloat("MoveSpeed", move.magnitude);
                animator.SetBool("Blocking", blocking);
            }
        }

        private Vector2 ReadKeyboardMove()
        {
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        }

        private void ApplyGravity()
        {
            if (!controller.isGrounded) verticalVelocity.y += gravity * Time.deltaTime;
            controller.Move(verticalVelocity * Time.deltaTime);
        }

        public void RequestJump()
        {
            if (controller.isGrounded && !stomping && !dashing)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        public void RequestDash()
        {
            if (Time.time < nextDashTime || dashing || stomping || blocking) return;
            Vector2 input = MobileInput.Instance != null ? MobileInput.Instance.Move : ReadKeyboardMove();
            Vector3 forward = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : transform.forward;
            Vector3 right = cameraTransform != null ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : transform.right;
            dashDirection = Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
            if (dashDirection.sqrMagnitude < 0.01f) dashDirection = transform.forward;
            nextDashTime = Time.time + dashCooldown;
            StartCoroutine(DashRoutine());
        }

        private IEnumerator DashRoutine()
        {
            dashing = true;
            if (animator != null) animator.SetTrigger("Dash");
            Play(dashClip);
            float timer = 0f;
            while (timer < dashDuration)
            {
                controller.Move(dashDirection * dashSpeed * Time.deltaTime);
                timer += Time.deltaTime;
                yield return null;
            }
            dashing = false;
        }

        public void SetBlockHeld(bool held)
        {
            if (stomping || dashing) return;
            if (held && !blocking) blockStartedAt = Time.time;
            blocking = held;
            if (animator != null) animator.SetBool("Blocking", blocking);
        }

        public float MitigateIncomingDamage(float rawDamage, Transform attacker)
        {
            if (!blocking) return rawDamage;
            Vector3 toAttacker = attacker != null ? (attacker.position - transform.position).normalized : transform.forward;
            if (Vector3.Dot(transform.forward, toAttacker) < 0.15f) return rawDamage;

            bool parry = Time.time - blockStartedAt <= parryWindow;
            if (parry)
            {
                Play(parryClip);
                if (animator != null) animator.SetTrigger("Parry");
                return 0f;
            }
            return rawDamage * blockDamageMultiplier;
        }

        public void RequestGroundStomp()
        {
            if (Time.time < nextStompTime || stomping || dashing || blocking) return;
            if (vitals != null && !vitals.SpendEnergy(stompEnergyCost)) return;
            nextStompTime = Time.time + stompCooldown;
            StartCoroutine(GroundStompRoutine());
        }

        private IEnumerator GroundStompRoutine()
        {
            stomping = true;
            stompStartedAt = Time.time;
            if (animator != null) animator.SetTrigger("GroundStomp");
            float windup = 0f;
            while (windup < stompWindup)
            {
                stompIKWeight = Mathf.Clamp01(windup / Mathf.Max(0.01f, stompWindup));
                windup += Time.deltaTime;
                yield return null;
            }

            // Impact is synchronized with the right-foot IK reaching the ground.
            stompIKWeight = 1f;
            stompFootTarget = transform.position + transform.forward * 0.48f + Vector3.up * 0.06f;
            Play(stompClip);
            SpawnShockwave();
            DamageNearbyEnemies();

            float recovery = 0f;
            while (recovery < stompRecovery)
            {
                stompIKWeight = 1f - Mathf.Clamp01(recovery / Mathf.Max(0.01f, stompRecovery));
                recovery += Time.deltaTime;
                yield return null;
            }
            stompIKWeight = 0f;
            stomping = false;
        }

        private void SpawnShockwave()
        {
            if (shockwavePrefab != null)
                Instantiate(shockwavePrefab, transform.position + Vector3.up * 0.08f, Quaternion.identity);
            else
                StartCoroutine(ShockwavePulse());
        }

        private IEnumerator ShockwavePulse()
        {
            GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "GroundStomp_Shockwave";
            ring.transform.position = transform.position + Vector3.up * 0.08f;
            ring.transform.localScale = new Vector3(0.3f, 0.025f, 0.3f);
            Collider col = ring.GetComponent<Collider>();
            if (col != null) Destroy(col);
            Renderer rend = ring.GetComponent<Renderer>();
            if (rend != null) rend.material.color = new Color(0.25f, 0.75f, 1f, 0.65f);
            float duration = 0.42f, t = 0f;
            while (t < duration)
            {
                float radius = Mathf.Lerp(0.3f, stompRadius, t / duration);
                ring.transform.localScale = new Vector3(radius * 2f, 0.025f, radius * 2f);
                t += Time.deltaTime;
                yield return null;
            }
            Destroy(ring);
        }

        private void DamageNearbyEnemies()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, stompRadius, enemyLayers, QueryTriggerInteraction.Ignore);
            foreach (Collider hit in hits)
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                IDamageable target = hit.GetComponentInParent<IDamageable>();
                if (target == null) continue;
                Vector3 point = hit.ClosestPoint(transform.position);
                Vector3 away = (hit.transform.position - transform.position).normalized;
                target.TakeDamage(stompDamage, point, away * stompKnockback);
            }
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (animator == null || !animator.isHuman || stompIKWeight <= 0f) return;
            Transform foot = animator.GetBoneTransform(HumanBodyBones.RightFoot);
            if (foot == null) return;

            Vector3 start = foot.position;
            Vector3 planted = transform.position + transform.forward * 0.48f + Vector3.up * 0.05f;
            float phase = Mathf.Clamp01((Time.time - stompStartedAt) / Mathf.Max(0.01f, stompWindup));
            float lift = Mathf.Sin(phase * Mathf.PI) * 0.38f;
            Vector3 target = Vector3.Lerp(start, planted + Vector3.up * lift, stompIKWeight);
            if (phase > 0.82f) target = Vector3.Lerp(target, planted, (phase - 0.82f) / 0.18f);
            animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, stompIKWeight);
            animator.SetIKRotationWeight(AvatarIKGoal.RightFoot, stompIKWeight);
            animator.SetIKPosition(AvatarIKGoal.RightFoot, target);
            animator.SetIKRotation(AvatarIKGoal.RightFoot, transform.rotation);
        }

        private void Play(AudioClip clip)
        {
            if (audioSource != null && clip != null) audioSource.PlayOneShot(clip);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, stompRadius);
        }
    }
}
