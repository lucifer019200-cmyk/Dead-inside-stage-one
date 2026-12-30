using UnityEngine;

public class DIRegionTrigger : MonoBehaviour
{
    [TextArea] public string objective;

    void OnTriggerEnter(Collider other)
    {
        if (!other.GetComponent<DIPlayer>()) return;
        var manager = FindObjectOfType<DIGameManager>();
        if (manager) manager.SetRegionObjective(objective);
    }
}
