using UnityEngine;
using System.Collections;
public class DIGameManager : MonoBehaviour {
    public int gold=100,potions=3,checkpoint=0,materials=0,kills=0,bossesDefeated=0;
    public DIPlayer player; public DIHealth companionHealth; public string objective="Explore the abandoned village";
    public bool stageComplete, showDeathScreen; public bool fallenKnightDefeated, abyssLordDefeated; Vector3 startPoint=new Vector3(0,.73f,0);
    void Awake(){Load();}
    void Start(){
        // Only a successfully activated gameplay scene records a started journey.
        PlayerPrefs.SetInt("DI_Started",1);
        PlayerPrefs.Save();
        if(player&&player.health)player.health.OnDeath+=OnPlayerDown;
        if(stageComplete)objective="Stage One complete. The village is silent.";
        else if(bossesDefeated>=2)objective="Return to the ruined shrine to finish Stage One.";
        else if(fallenKnightDefeated)objective="The first guardian has fallen. Find the second.";
        if(checkpoint>0)StartCoroutine(RestoreSavedCheckpoint());
    }
    IEnumerator RestoreSavedCheckpoint(){
        // Wait until DIVillageBuilder.Start has created the checkpoint objects.
        yield return null;
        var savedCheckpoint=FindCheckpoint(checkpoint);
        if(!savedCheckpoint||!player)yield break;
        player.ResetAfterRespawn();
        Vector3 spawn=new Vector3(savedCheckpoint.transform.position.x+2f,.73f,savedCheckpoint.transform.position.z);
        var controller=player.GetComponent<CharacterController>();
        if(controller)controller.enabled=false;
        player.transform.position=spawn;
        if(controller)controller.enabled=true;
        var companion=FindObjectOfType<DIAICompanion>();
        if(companion)companion.ResetAfterRespawn();
        if(!stageComplete&&bossesDefeated<2)objective="Resumed at the last secured checkpoint.";
    }
    DICheckpoint FindCheckpoint(int index){
        var checkpoints=FindObjectsOfType<DICheckpoint>();
        foreach(var cp in checkpoints)if(cp.index==index)return cp;
        return null;
    }
    void Update(){}
    public void Save(){PlayerPrefs.SetInt("DI_Gold",gold);PlayerPrefs.SetInt("DI_Potions",potions);PlayerPrefs.SetInt("DI_Materials",materials);PlayerPrefs.SetInt("DI_Checkpoint",checkpoint);PlayerPrefs.SetInt("DI_Kills",kills);PlayerPrefs.SetInt("DI_Bosses",bossesDefeated);PlayerPrefs.SetInt("DI_Complete",stageComplete?1:0);PlayerPrefs.SetInt("DI_FallenKnightDefeated",fallenKnightDefeated?1:0);PlayerPrefs.SetInt("DI_AbyssLordDefeated",abyssLordDefeated?1:0);PlayerPrefs.Save();}
    public void Load(){gold=Mathf.Clamp(PlayerPrefs.GetInt("DI_Gold",100),0,1000000);potions=Mathf.Clamp(PlayerPrefs.GetInt("DI_Potions",3),0,9999);materials=Mathf.Clamp(PlayerPrefs.GetInt("DI_Materials",0),0,99999);checkpoint=Mathf.Clamp(PlayerPrefs.GetInt("DI_Checkpoint",0),0,6);kills=Mathf.Max(0,PlayerPrefs.GetInt("DI_Kills",0));bossesDefeated=Mathf.Clamp(PlayerPrefs.GetInt("DI_Bosses",0),0,2);stageComplete=PlayerPrefs.GetInt("DI_Complete",0)==1;fallenKnightDefeated=PlayerPrefs.GetInt("DI_FallenKnightDefeated",0)==1;abyssLordDefeated=PlayerPrefs.GetInt("DI_AbyssLordDefeated",0)==1;if(bossesDefeated>=2){fallenKnightDefeated=true;abyssLordDefeated=true;}else if(bossesDefeated==1&&!fallenKnightDefeated&&!abyssLordDefeated){fallenKnightDefeated=true;}bossesDefeated=(fallenKnightDefeated?1:0)+(abyssLordDefeated?1:0);if(stageComplete){fallenKnightDefeated=true;abyssLordDefeated=true;bossesDefeated=2;}}
    public void ActivateCheckpoint(int n){
        checkpoint=Mathf.Max(checkpoint,n);
        if(player&&player.health){player.health.Heal(player.health.maxHealth);player.energy=player.maxEnergy;}
        var companion=FindObjectOfType<DIAICompanion>();
        if(companion&&companion.health)StartCoroutine(RestoreCompanion(companion));
        Save();
        if(DIProgression.I)DIProgression.I.Save();
        objective="Checkpoint secured. Castiel and Kayan have recovered.";
    }
    IEnumerator RestoreCompanion(DIAICompanion companion){
        if(companion.IsDown)yield return StartCoroutine(companion.Revive());
        if(companion&&companion.health)companion.health.Heal(companion.health.maxHealth);
    }
    public void BuyPotion(){if(gold>=25){gold-=25;potions++;Save();}}
    public void OnEnemyKilled(DIEnemy enemy){kills++;if(enemy.boss){bool firstClear;if(enemy.name.IndexOf("Fallen",System.StringComparison.OrdinalIgnoreCase)>=0){firstClear=!fallenKnightDefeated;fallenKnightDefeated=true;}else{firstClear=!abyssLordDefeated;abyssLordDefeated=true;}bossesDefeated=(fallenKnightDefeated?1:0)+(abyssLordDefeated?1:0);if(firstClear){gold+=150;materials+=3;}objective=bossesDefeated>=2?"Return to the ruined shrine to finish Stage One.":"The first guardian has fallen. Find the second.";}else gold+=15;Save();}
    public void SetRegionObjective(string value){if(bossesDefeated>=2||stageComplete)return;if(fallenKnightDefeated&&value.IndexOf("Fallen Knight",System.StringComparison.OrdinalIgnoreCase)>=0){objective="The first guardian has fallen. Find the second.";return;}objective=value;}
    public void TryCompleteStage(){if(bossesDefeated>=2&&!stageComplete){stageComplete=true;objective="Stage One complete. The village is silent.";Save();}}
    void OnPlayerDown(){showDeathScreen=true;objective="YOU DIED";}
    public void Respawn(){showDeathScreen=false;if(player){player.ResetAfterRespawn();Vector3 pos=startPoint;var cps=FindObjectsOfType<DICheckpoint>();foreach(var c in cps)if(c.index==checkpoint)pos=new Vector3(c.transform.position.x+2f,.73f,c.transform.position.z);var cc=player.GetComponent<CharacterController>();if(cc)cc.enabled=false;player.transform.position=pos;if(cc)cc.enabled=true;}var companion=FindObjectOfType<DIAICompanion>();if(companion)companion.ResetAfterRespawn();objective="Regroup and continue the hunt.";}
    void OnApplicationPause(bool paused){if(paused){Save();if(DIProgression.I)DIProgression.I.Save();}}
    void OnApplicationQuit(){Save();if(DIProgression.I)DIProgression.I.Save();}
}
