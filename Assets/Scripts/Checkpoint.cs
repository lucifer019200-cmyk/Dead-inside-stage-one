using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    DeadInsideGame game;
    int index;
    bool used;

    public void Init(DeadInsideGame g,int i){game=g;index=i;}

    void Update()
    {
        if(!game||used)return;
        var player=GameObject.Find("CASTIEL");
        if(player&&Vector3.Distance(player.transform.position,transform.position)<2.5f)
        {
            used=true;
            game.ActivateCheckpoint(index);
        }
    }
}
