using UnityEngine;

public class TreasureChest : MonoBehaviour
{
    DeadInsideGame game;
    bool opened;
    int index;
    public void Init(DeadInsideGame g,int chestIndex)
    {
        game=g;
        index=chestIndex;
        opened=game.ChestAlreadyOpened(index);
        if(opened)GetComponent<Renderer>().material.color=new Color(.14f,.12f,.1f);
    }

    void Update()
    {
        if(opened||!game)return;
        var player=game.Player;
        if(player&&Vector3.Distance(player.position,transform.position)<2.2f)
        {
            opened=true;
            game.MarkChestOpened(index);
            game.CollectTreasure(Random.Range(65,140),Random.Range(1,3));
            transform.Rotate(35,0,0);
        }
    }
}
