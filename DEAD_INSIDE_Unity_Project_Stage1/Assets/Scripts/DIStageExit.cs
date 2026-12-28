using UnityEngine;
public class DIStageExit : MonoBehaviour {
    void OnTriggerEnter(Collider other){var player=other.GetComponent<DIPlayer>();if(!player)return;var gm=FindObjectOfType<DIGameManager>();if(gm)gm.TryCompleteStage();}
}
