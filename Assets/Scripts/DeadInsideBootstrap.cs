using UnityEngine;

public class DeadInsideBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EnsureGame()
    {
        if (FindObjectOfType<DeadInsideGame>() == null)
        {
            new GameObject("DEAD INSIDE").AddComponent<DeadInsideGame>();
        }
    }

    void Awake()
    {
        if (FindObjectsOfType<DeadInsideGame>().Length == 0)
            gameObject.AddComponent<DeadInsideGame>();
    }
}
