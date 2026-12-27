using UnityEngine;
public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 3.2f, -5.5f);
    public float followSharpness = 10f;
    public float lookHeight = 1.4f;
    void LateUpdate()
    {
        if (!target) return;
        Vector3 desired = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desired, followSharpness * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * lookHeight);
    }
}
