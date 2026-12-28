using UnityEngine;

namespace DeadInside
{
    public class ThirdPersonCamera : MonoBehaviour
    {
        public Transform target;
        public Vector3 offset = new Vector3(0f, 2.5f, -4.2f);
        [Range(1f, 30f)] public float followSharpness = 14f;
        [Range(1f, 30f)] public float lookSharpness = 16f;
        public float lookHeight = 1.35f;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.TransformPoint(offset);
            float t = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, t);
            Quaternion look = Quaternion.LookRotation((target.position + Vector3.up * lookHeight) - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, 1f - Mathf.Exp(-lookSharpness * Time.deltaTime));
        }
    }
}
