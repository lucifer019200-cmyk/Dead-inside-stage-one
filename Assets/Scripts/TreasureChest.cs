using UnityEngine;

public class TreasureChest : MonoBehaviour
{
    DeadInsideGame game;
    bool opened;
    public void Init(DeadInsideGame g){game=g;}

    void Update()
    {
        if(opened||!game)return;
        var player=GameObject.Find("CASTIEL");
        if(player&&Vector3.Distance(player.transform.position,transform.position)<2.2f)
        {
            opened=true;
            game.CollectTreasure(Random.Range(65,140),Random.Range(1,3));
            transform.Rotate(35,0,0);
        }
    }
}
