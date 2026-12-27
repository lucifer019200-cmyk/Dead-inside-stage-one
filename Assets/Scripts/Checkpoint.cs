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
        var player=game.Player;
        if(player&&Vector3.Distance(player.position,transform.position)<2.5f)
        {
            used=true;
            game.ActivateCheckpoint(index);
        }
    }
}
