using UnityEngine;
using System.Collections.Generic;

public class DIVillageBuilder : MonoBehaviour {
    static readonly Dictionary<string,Material> sharedWorldMaterials=new Dictionary<string,Material>();
    static readonly Dictionary<string,Material> sharedPartMaterials=new Dictionary<string,Material>();
    static Texture2D worldSurfaceTexture;
    static Texture2D worldNormalTexture;
    int nextEnemyId;
    int nextPickupId;
    void Start() {
        BuildGround();
        BuildOtherRegions();
        BuildRegionTriggers();
        BuildRuins();
        BuildLandmarks();
        BuildCheckpoints();
        BuildLoot();
        BuildEnemies();
        BuildGraveyard();
        BuildDeadTrees();
        BuildBarricades();
        BuildEnvironmentalDetails();
        BuildVillageProps();
        StaticBatchingUtility.Combine(gameObject);
    }


    void BuildRegionTriggers() {
        CreateRegionTrigger("Village Region", new Vector3(0,3,0), new Vector3(108,8,108),
            "Explore the abandoned village and search for the forest road.");
        CreateRegionTrigger("Dark Forest Region", new Vector3(112,3,0), new Vector3(108,8,108),
            "Cross the dark forest and reach the ancient ruins.");
        CreateRegionTrigger("Ancient Ruins Region", new Vector3(0,3,112), new Vector3(108,8,108),
            "Search the ancient ruins. The Fallen Knight guards the northern path.");
        CreateRegionTrigger("Abyss Castle Region", new Vector3(122,3,122), new Vector3(128,8,128),
            "Enter the Abyss Castle and defeat the Abyss Lord.");
    }

    void CreateRegionTrigger(string label, Vector3 position, Vector3 size, string objective) {
        var region = new GameObject(label + " Objective Zone");
        region.transform.position = position;
        var trigger = region.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = size;
        region.AddComponent<DIRegionTrigger>().objective = objective;
    }

    void BuildOtherRegions(){
        // Connected regions: Dark Forest, Ancient Ruins and Abyss Castle.
        Cube("Dark Forest Ground",new Vector3(112,-.65f,0),new Vector3(110,1,110),new Color(.055f,.09f,.065f));
        Cube("Ancient Ruins Ground",new Vector3(0,-.65f,112),new Vector3(110,1,110),new Color(.19f,.18f,.16f));
        Cube("Abyss Castle Ground",new Vector3(122,-.65f,122),new Vector3(130,1,130),new Color(.065f,.055f,.085f));
        int forestTreeCount=QualitySettings.GetQualityLevel()==0?14:26;
        for(int i=0;i<forestTreeCount;i++){
            float x=62+(i%7)*15f,z=-48+(i/7)*31f;
            var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);trunk.name="Dark Forest Ancient Tree";trunk.transform.position=new Vector3(x,4,z);trunk.transform.localScale=new Vector3(1.1f,4.5f,1.1f);ConfigureStatic(trunk,new Color(.075f,.055f,.045f),Vector2.one);
            // Three overlapping canopy tiers read as an old, wind-shaped pine rather than a round blob.
            int canopyTiers=QualitySettings.GetQualityLevel()==0?2:3;
            for(int tier=0;tier<canopyTiers;tier++) {
                var crown=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name="Dark Forest Layered Canopy";
                crown.transform.position=new Vector3(x,7.4f+tier*1.45f,z);
                float width=5.5f-tier*.85f;
                crown.transform.localScale=new Vector3(width,3.6f-tier*.42f,width);
                crown.transform.rotation=Quaternion.Euler(0,i*19f+tier*13f,(i%2==0)?-3f:3f);
                ConfigureStatic(crown,new Color(.028f+tier*.006f,.075f+tier*.012f,.043f+tier*.006f),new Vector2(2.2f,2.2f));
                Object.Destroy(crown.GetComponent<Collider>());
            }
            for(int side=-1;side<=1;side+=2) {
                var branch=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                branch.name="Dark Forest Twisted Branch";
                branch.transform.position=new Vector3(x+side*1.35f,5.8f,z);
                branch.transform.rotation=Quaternion.Euler(0,0,side*48f);
                branch.transform.localScale=new Vector3(.24f,1.8f,.24f);
                ConfigureStatic(branch,new Color(.065f,.047f,.038f),Vector2.one);
                Object.Destroy(branch.GetComponent<Collider>());
            }
            // Exposed roots and low moss break up the repeated tree bases.
            for(int rootIndex=0;rootIndex<2;rootIndex++) {
                float angle=i*37f+rootIndex*180f;
                float radians=angle*Mathf.Deg2Rad;
                var root=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                root.name="Dark Forest Exposed Tree Root";
                root.transform.position=new Vector3(x+Mathf.Cos(radians)*.72f,.22f,z+Mathf.Sin(radians)*.72f);
                root.transform.rotation=Quaternion.Euler(0,angle,68f);
                root.transform.localScale=new Vector3(.17f,.92f,.17f);
                ConfigureStatic(root,new Color(.055f,.042f,.034f),Vector2.one);
                Object.Destroy(root.GetComponent<Collider>());
            }
            var moss=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            moss.name="Dark Forest Root Moss";
            moss.transform.position=new Vector3(x,.34f,z);
            moss.transform.localScale=new Vector3(1.65f,.24f,1.45f);
            ConfigureStatic(moss,new Color(.045f,.085f,.048f),new Vector2(1.2f,1.2f));
            Object.Destroy(moss.GetComponent<Collider>());
        }
        int ruinColumnCount=QualitySettings.GetQualityLevel()==0?8:12;
        for(int i=0;i<ruinColumnCount;i++){
            float x=-42+(i%4)*28f,z=72+(i/4)*35f;
            Cube("Ancient Ruin Column",new Vector3(x,3,z),new Vector3(1.6f,6,1.6f),new Color(.36f,.34f,.29f));
            Cube("Broken Column Capital",new Vector3(x,6.3f,z),new Vector3(2.6f,.7f,2.6f),new Color(.31f,.29f,.25f));
        }
        // Broken lintels connect the ancient columns into the remains of a roofed temple.
        int ruinLintels=QualitySettings.GetQualityLevel()==0?2:4;
        for(int i=0;i<ruinLintels;i++) {
            float z=(i<2)?72f:107f;
            float x=-28f+(i%2)*56f;
            var lintel=Cube("Ancient Temple Broken Lintel",new Vector3(x,6.45f,z),new Vector3(27.5f,.72f,1.45f),new Color(.28f,.26f,.22f));
            lintel.transform.rotation=Quaternion.Euler(0,0,(i%2==0)?2.5f:-3.5f);
            if(i%2==1) {
                var fallen=Cube("Ancient Temple Fallen Beam",new Vector3(x+2.5f,.48f,z+2.1f),new Vector3(8.5f,.48f,.95f),new Color(.20f,.19f,.17f));
                fallen.transform.rotation=Quaternion.Euler(0,12f,13f);
            }
        }
        int castleSegmentCount=QualitySettings.GetQualityLevel()==0?6:9;
        for(int i=0;i<castleSegmentCount;i++){
            float x=72+(i%3)*43f,z=78+(i/3)*42f;
            Cube("Abyss Castle Wall",new Vector3(x,5,z),new Vector3(18,10,2),new Color(.09f,.085f,.12f));
            Cube("Abyss Castle Tower",new Vector3(x-8,8,z+7),new Vector3(4,16,4),new Color(.12f,.11f,.15f));
        }
        // Stone roads connect the four spaces without loading screens.
        for(int i=0;i<20;i++){Cube("Region Connecting Causeway",new Vector3(52+i*5.5f,.02f,0),new Vector3(5,.14f,4),new Color(.22f,.21f,.22f));Cube("Northern Ruin Causeway",new Vector3(0,.02f,52+i*5.5f),new Vector3(4,.14f,5),new Color(.25f,.24f,.22f));}
        // Explicit low-profile bridges close the gaps between all four playable regions.
        for(int i=0;i<14;i++) {
            float t=i*4.2f;
            Cube("Forest To Castle Causeway",new Vector3(112,.02f,55.5f+t),new Vector3(5,.18f,4.4f),new Color(.20f,.19f,.20f));
            Cube("Ruins To Castle Causeway",new Vector3(55.5f+t,.02f,112),new Vector3(4.4f,.18f,5),new Color(.23f,.22f,.20f));
        }
        // Low-cost forest floor silhouettes and fallen timber to break up the open ground.
        int forestFloorCount=QualitySettings.GetQualityLevel()==0?7:14;
        for(int i=0;i<forestFloorCount;i++){
            float x=66f+(i%7)*14f,z=-42f+(i/7)*68f;
            var stone=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            stone.name="Forest Mossy Boulder";
            stone.transform.position=new Vector3(x,.48f,z);
            stone.transform.localScale=new Vector3(2.2f,.85f,1.7f);
            stone.transform.rotation=Quaternion.Euler(0,i*37f,0);
            ConfigureStatic(stone,new Color(.075f,.105f,.085f),new Vector2(1.4f,1.2f));
            Object.Destroy(stone.GetComponent<Collider>());
            var log=Cube("Forest Fallen Timber",new Vector3(x+3f,.38f,z+2.5f),new Vector3(3.6f,.42f,.5f),new Color(.105f,.075f,.052f));
            log.transform.rotation=Quaternion.Euler(0,i*29f,(i%2==0?8f:-7f));
        }
        // Ruin rubble and fractured lintels make the ancient region feel older than the village.
        int ruinDebrisCount=QualitySettings.GetQualityLevel()==0?8:16;
        for(int i=0;i<ruinDebrisCount;i++){
            float x=-48f+(i%8)*13.5f,z=66f+(i/8)*35f;
            var rubble=GameObject.CreatePrimitive(PrimitiveType.Cube);
            rubble.name="Ancient Ruin Fallen Masonry";
            rubble.transform.position=new Vector3(x,.42f,z);
            rubble.transform.localScale=new Vector3(2.2f,.8f,1.1f);
            rubble.transform.rotation=Quaternion.Euler(0,i*31f,(i%3-1)*12f);
            ConfigureStatic(rubble,new Color(.25f,.235f,.205f),new Vector2(1.1f,1f));
            Object.Destroy(rubble.GetComponent<Collider>());
        }
        // Castle buttresses add depth to the defensive walls without expensive effects.
        for(int i=0;i<castleSegmentCount;i++){
            float x=72+(i%3)*43f,z=78+(i/3)*42f;
            for(int side=-1;side<=1;side+=2){
                var buttress=Cube("Abyss Castle Wall Buttress",new Vector3(x+side*7.2f,4.4f,z-1.25f),new Vector3(1.35f,8.8f,2.5f),new Color(.075f,.07f,.095f));
                buttress.transform.rotation=Quaternion.Euler(0,0,side*5f);
            }
            for(int slit=0;slit<3;slit++) {
                float sx=x-5f+slit*5f;
                Cube("Abyss Castle Arrow Slit",new Vector3(sx,5.7f,z-1.08f),new Vector3(.18f,1.25f,.055f),new Color(.018f,.022f,.035f));
            }
            int teeth=QualitySettings.GetQualityLevel()==0?3:5;
            for(int tooth=0;tooth<teeth;tooth++) {
                float tx=x-7f+tooth*(14f/(teeth-1));
                float h=(tooth+i)%3==0?1.1f:.72f;
                Cube("Abyss Castle Broken Battlement",new Vector3(tx,10f+h*.5f,z),new Vector3(1.15f,h,2.25f),new Color(.105f,.095f,.13f));
            }
        }

        // Distinct landmark silhouettes mark the transitions between regions.
        Color gateStone=new Color(.20f,.19f,.18f);
        for(int side=-1;side<=1;side+=2) {
            var forestPillar=Cube("Forest Gate Broken Pillar",new Vector3(112,3.1f,side*4.6f),new Vector3(1.05f,6.2f,1.1f),new Color(.13f,.14f,.12f));
            forestPillar.transform.rotation=Quaternion.Euler(0,0,side*2.5f);
            Cube("Forest Gate Stone Cap",new Vector3(112,6.25f,side*4.6f),new Vector3(1.55f,.48f,1.55f),new Color(.16f,.16f,.14f));
            Cube("Forest Gate Root Brace",new Vector3(112,1.2f,side*3.5f),new Vector3(.35f,2.4f,.4f),new Color(.075f,.055f,.045f));
        }
        var forestLintel=Cube("Forest Gate Fallen Lintel",new Vector3(112,6.7f,0f),new Vector3(1.45f,.72f,10.2f),gateStone);
        forestLintel.transform.rotation=Quaternion.Euler(0,0,1.8f);
        Cube("Forest Gate Hanging Iron Sign",new Vector3(112,5.65f,4.1f),new Vector3(1.15f,1.35f,.12f),new Color(.045f,.055f,.065f));
        for(int side=-1;side<=1;side+=2) {
            Cube("Ancient Temple Entrance Pillar",new Vector3(side*5.1f,3.5f,60f),new Vector3(1.25f,7f,1.3f),new Color(.30f,.28f,.24f));
            Cube("Ancient Temple Entrance Capital",new Vector3(side*5.1f,7.1f,60f),new Vector3(1.9f,.65f,1.9f),new Color(.24f,.23f,.20f));
            var statue=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            statue.name="Ancient Temple Weathered Guardian";
            statue.transform.position=new Vector3(side*5.1f,8.05f,60f);
            statue.transform.localScale=new Vector3(.72f,1.25f,.7f);
            ConfigureStatic(statue,new Color(.25f,.24f,.21f),Vector2.one);
            Object.Destroy(statue.GetComponent<Collider>());
        }
        var templeCrown=Cube("Ancient Temple Entrance Crown",new Vector3(0,7.35f,60f),new Vector3(10.5f,.72f,1.55f),new Color(.27f,.25f,.22f));
        templeCrown.transform.rotation=Quaternion.Euler(0,0,-1.2f);
    }

    // Extra silhouette and surface details built from low-cost primitives for mobile.
    void BuildEnvironmentalDetails() {
        Vector3[] sites={
            new Vector3(-25,0,-27),new Vector3(24,0,-30),new Vector3(-35,0,5),
            new Vector3(32,0,8),new Vector3(-25,0,31),new Vector3(26,0,34),
            new Vector3(-5,0,-42),new Vector3(8,0,43),new Vector3(-43,0,-5),
            new Vector3(43,0,-12),new Vector3(-8,0,22),new Vector3(10,0,-18)
        };
        bool lowGeometry=QualitySettings.GetQualityLevel()==0;
        for(int i=0;i<sites.Length;i++) {
            if(lowGeometry ? i%4!=0 : i%2==1) continue; // Keep the extra geometry budget small on low-end phones.
            Vector3 p=sites[i];
            Color stone=new Color(.29f,.28f,.27f);
            Color dark=new Color(.075f,.078f,.09f);
            Color wood=new Color(.105f,.073f,.052f);
            // Recessed-looking window openings and worn stone surrounds.
            for(int side=-1;side<=1;side+=2) {
                Vector3 w=p+new Vector3(side*2.15f,2.0f,3.13f);
                Cube("Ruined Window Shadow",w,new Vector3(.82f,.92f,.07f),dark);
                Cube("Window Stone Lintel",w+new Vector3(0,.52f,0),new Vector3(1.08f,.16f,.22f),stone);
                Cube("Window Stone Sill",w+new Vector3(0,-.52f,0),new Vector3(1.08f,.16f,.22f),stone);
                Cube("Window Stone Left",w+new Vector3(-.48f,0,0),new Vector3(.14f,.94f,.22f),stone);
                Cube("Window Stone Right",w+new Vector3(.48f,0,0),new Vector3(.14f,.94f,.22f),stone);
            }
            // Broken timber braces and exposed roof supports.
            var brace=Cube("Exposed Roof Timber",p+new Vector3((i%2==0)?-3.2f:3.2f,2.65f,-.5f),new Vector3(.22f,3.2f,.24f),wood);
            brace.transform.rotation=Quaternion.Euler(0,0,(i%2==0)?-13f:13f);
            Cube("Stone Foundation",p+new Vector3(0,.16f,0),new Vector3(8.5f,.32f,7.5f),new Color(.16f,.16f,.18f));
        }
        // Irregular rubble clusters beside roads, rather than evenly spaced decoration.
        int rubbleCount=QualitySettings.GetQualityLevel()==0?12:24;
        for(int i=0;i<rubbleCount;i++) {
            float x=Mathf.Sin(i*12.73f)*49f;
            float z=Mathf.Cos(i*7.91f)*49f;
            if(Mathf.Abs(x)<5f && z>-48f && z<48f) continue;
            var rock=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name="Scattered Village Rubble";
            rock.transform.position=new Vector3(x,.18f+(i%3)*.05f,z);
            rock.transform.localScale=new Vector3(.45f+(i%4)*.16f,.22f+(i%3)*.12f,.38f+(i%5)*.12f);
            rock.transform.rotation=Quaternion.Euler(i*13f,i*29f,i*7f);
            ConfigureStatic(rock,new Color(.19f+(i%3)*.025f,.19f+(i%4)*.018f,.21f+(i%2)*.02f),Vector2.one);
            Object.Destroy(rock.GetComponent<Collider>());
        }
        // Castle wall crowns and narrow defensive openings.
        int battlementCount=QualitySettings.GetQualityLevel()==0?6:9;
        for(int i=0;i<battlementCount;i++) {
            float x=72+(i%3)*43f,z=78+(i/3)*42f;
            for(int j=-1;j<=1;j++) {
                Cube("Castle Battlement",new Vector3(x+j*3.1f,10.7f,z),new Vector3(1.5f,1.2f,2.25f),new Color(.075f,.07f,.095f));
            }
            Cube("Castle Arrow Slit",new Vector3(x,5.8f,z-1.08f),new Vector3(.32f,1.25f,.08f),new Color(.025f,.025f,.035f));
        }
        // Stone edging makes the main village road read more clearly at night.
        for(int i=0;i<9;i++) {
            float z=-45+i*10.8f;
            Cube("Road Edge Stone Left",new Vector3(-3.15f,.04f,z),new Vector3(.38f,.18f,2.1f),new Color(.17f,.17f,.19f));
            Cube("Road Edge Stone Right",new Vector3(3.15f,.04f,z),new Vector3(.38f,.18f,2.1f),new Color(.17f,.17f,.19f));
        }
    }

    void BuildVillageProps() {
        bool low=QualitySettings.GetQualityLevel()==0;
        Color timber=new Color(.105f,.068f,.045f);
        Color wornWood=new Color(.16f,.105f,.067f);
        Color iron=new Color(.12f,.13f,.15f);
        Color cloth=new Color(.27f,.055f,.045f);

        // A broken graveyard perimeter: short, irregular rails leave gaps for traversal.
        int fencePanels=low?3:5;
        for(int i=0;i<fencePanels;i++) {
            float z=-14f+i*5f;
            float x=-49f;
            var postA=Cube("Graveyard Broken Fence Post",new Vector3(x,.62f,z),new Vector3(.18f,1.25f,.18f),timber);
            postA.transform.rotation=Quaternion.Euler(0,0,(i%2==0)?-4f:5f);
            var postB=Cube("Graveyard Broken Fence Post",new Vector3(x+3.1f,.48f,z+.25f),new Vector3(.18f,.95f,.18f),timber);
            postB.transform.rotation=Quaternion.Euler(0,0,(i%2==0)?7f:-6f);
            var rail=Cube("Graveyard Fallen Fence Rail",new Vector3(x+1.55f,.72f,z+.08f),new Vector3(3.35f,.13f,.16f),wornWood);
            rail.transform.rotation=Quaternion.Euler(0,0,(i%2==0)?-3f:4f);
            if(i%2==0) {
                var lower=Cube("Graveyard Split Fence Rail",new Vector3(x+1.45f,.34f,z+.12f),new Vector3(2.8f,.10f,.13f),timber);
                lower.transform.rotation=Quaternion.Euler(0,0,8f);
            }
        }

        // A damaged handcart gives the village a readable human-scale story prop.
        Vector3 cart=new Vector3(15f,.0f,-13f);
        var cartBed=Cube("Abandoned Supply Cart Bed",cart+new Vector3(0,.72f,0),new Vector3(2.1f,.18f,1.25f),wornWood);
        cartBed.transform.rotation=Quaternion.Euler(0,0,-4f);
        for(int side=-1;side<=1;side+=2) {
            Cube("Cart Side Board",cart+new Vector3(0,1.05f,side*.55f),new Vector3(2.0f,.48f,.12f),timber);
            var wheel=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name="Abandoned Cart Ironbound Wheel";
            wheel.transform.position=cart+new Vector3(side*1.0f,.48f,side*.70f);
            wheel.transform.rotation=Quaternion.Euler(90f,0,0);
            wheel.transform.localScale=new Vector3(.78f,.12f,.78f);
            ConfigureStatic(wheel,new Color(.075f,.06f,.05f),Vector2.one);
            Object.Destroy(wheel.GetComponent<Collider>());
            var hub=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name="Cart Wheel Hub";
            hub.transform.position=wheel.transform.position+new Vector3(0,0,side*.075f);
            hub.transform.rotation=wheel.transform.rotation;
            hub.transform.localScale=new Vector3(.20f,.14f,.20f);
            ConfigureStatic(hub,iron,Vector2.one);
            Object.Destroy(hub.GetComponent<Collider>());
        }
        var handle=Cube("Cart Broken Drawbar",cart+new Vector3(1.75f,.42f,0),new Vector3(1.7f,.12f,.13f),timber);
        handle.transform.rotation=Quaternion.Euler(0,0,9f);
        var looseBoard=Cube("Cart Fallen Plank",cart+new Vector3(-.25f,1.02f,-.12f),new Vector3(1.4f,.09f,.20f),wornWood);
        looseBoard.transform.rotation=Quaternion.Euler(12f,18f,24f);

        // Weathered storage clusters tell the story of an abandoned supply route.
        int storageClusters=low?2:4;
        for(int i=0;i<storageClusters;i++) {
            Vector3 p=new Vector3((i%2==0)?-24f:25f,.0f,-25f+(i/2)*13f);
            var crateBase=Cube("Ruined Supply Crate",p+new Vector3(0,.42f,0),new Vector3(1.05f,.82f,.92f),wornWood);
            crateBase.transform.rotation=Quaternion.Euler(0,(i*17f)%35f-17f,(i%2==0)?2f:-3f);
            Cube("Supply Crate Front Brace",p+new Vector3(0,.43f,-.475f),new Vector3(1.12f,.09f,.055f),iron);
            Cube("Supply Crate Side Brace",p+new Vector3(-.53f,.43f,0),new Vector3(.055f,.09f,.96f),iron);
            if(i%2==0) {
                var lid=Cube("Broken Supply Crate Lid",p+new Vector3(.12f,.91f,.05f),new Vector3(1.18f,.10f,.98f),timber);
                lid.transform.rotation=Quaternion.Euler(8f,0,(i==0)?13f:-11f);
            }
            var barrel=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name="Abandoned Water Barrel";
            barrel.transform.position=p+new Vector3(1.45f,.48f,.25f);
            barrel.transform.localScale=new Vector3(.62f,.48f,.62f);
            ConfigureStatic(barrel,new Color(.12f,.075f,.045f),Vector2.one);
            Object.Destroy(barrel.GetComponent<Collider>());
            for(int band=-1;band<=1;band+=2) {
                var hoop=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                hoop.name="Barrel Iron Hoop";
                hoop.transform.position=barrel.transform.position+new Vector3(0,band*.25f,0);
                hoop.transform.localScale=new Vector3(.65f,.035f,.65f);
                ConfigureStatic(hoop,iron,Vector2.one);
                Object.Destroy(hoop.GetComponent<Collider>());
            }
        }

        // Uneven grave markers, chipped and tilted, reinforce the village's abandoned edge.
        int markerCount=low?3:6;
        for(int i=0;i<markerCount;i++) {
            float x=-52.5f+(i%3)*1.6f;
            float z=-24f+(i/3)*3.4f;
            var marker=Cube("Weathered Grave Marker",new Vector3(x,.48f,z),new Vector3(.82f,.95f,.20f),new Color(.20f,.205f,.22f));
            marker.transform.rotation=Quaternion.Euler(0,(i*13f)%28f-14f,(i%2==0)?-5f:4f);
            Cube("Grave Marker Inscription",new Vector3(x,.48f,z-.112f),new Vector3(.28f,.055f,.018f),new Color(.095f,.10f,.12f));
        }

        // Torn brotherhood pennants add a strong color accent without particle effects.
        int pennantCount=low?1:2;
        for(int i=0;i<pennantCount;i++) {
            Vector3 p=new Vector3(i==0?-32f:31f,0,i==0?18f:22f);
            var pole=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name="Old Brotherhood Banner Pole";
            pole.transform.position=p+new Vector3(0,2.45f,0);
            pole.transform.localScale=new Vector3(.075f,2.45f,.075f);
            ConfigureStatic(pole,iron,Vector2.one);
            Object.Destroy(pole.GetComponent<Collider>());
            var banner=Cube("Torn Red Brotherhood Banner",p+new Vector3(.48f,3.75f,.02f),new Vector3(.92f,1.75f,.07f),cloth);
            banner.transform.rotation=Quaternion.Euler(0,0,(i==0)?-3f:4f);
            Cube("Banner Crossbar",p+new Vector3(.43f,4.55f,.02f),new Vector3(1.05f,.075f,.075f),timber);
            Cube("Banner Iron Finial",p+new Vector3(0,4.98f,0),new Vector3(.15f,.20f,.15f),iron);
        }

        // Dark fractured seams break up the repeated stone-road tiles.
        int crackCount=low?6:12;
        for(int i=0;i<crackCount;i++) {
            float z=-42f+i*7.2f;
            float x=(i%2==0)?-.9f:1.1f;
            var crack=Cube("Road Fracture Inlay",new Vector3(x,.047f,z),new Vector3(.055f,.012f,1.05f+(i%3)*.35f),new Color(.055f,.057f,.065f));
            crack.transform.rotation=Quaternion.Euler(0,(i%2==0)?12f:-17f,(i%3-1)*3f);
        }
    }

    void BuildGround() {
        Cube("Village Ground", new Vector3(0,-.6f,0), new Vector3(110,1,110), new Color(.12f,.13f,.15f));
        // Broken stone path crossing the village.
        for(int i=0;i<18;i++) {
            float z=-48+i*5.5f;
            Cube("Broken Main Road",new Vector3(0,-.02f,z),new Vector3(5,.12f,4.5f),new Color(.27f,.26f,.25f));
        }
        for(int i=0;i<12;i++) {
            float x=-30+i*5.5f;
            Cube("Side Road",new Vector3(x,.0f,5),new Vector3(4.5f,.12f,4),new Color(.23f,.23f,.24f));
        }
    }

    void BuildRuins() {
        Vector3[] sites={
            new Vector3(-25,0,-27),new Vector3(24,0,-30),new Vector3(-35,0,5),
            new Vector3(32,0,8),new Vector3(-25,0,31),new Vector3(26,0,34),
            new Vector3(-5,0,-42),new Vector3(8,0,43),new Vector3(-43,0,-5),
            new Vector3(43,0,-12),new Vector3(-8,0,22),new Vector3(10,0,-18)
        };
        int houseCount=QualitySettings.GetQualityLevel()==0?8:sites.Length;
        for(int i=0;i<houseCount;i++) {
            Vector3 p=sites[i];
            Color wall=new Color(.22f+((i%3)*.025f),.22f,.23f);
            // Broken wall sections leave readable doorways and sight lines.
            var backWall=Cube("House Back Wall "+(i+1),p+new Vector3(0,1.5f,3.35f),new Vector3(8,3.2f,.3f),wall);
            backWall.transform.rotation=Quaternion.Euler(0,(i%2==0)?-1.5f:1.5f,(i%3==0)?1.2f:0f);
            var leftWall=Cube("House Left Wall "+(i+1),p+new Vector3(-3.85f,1.5f,0),new Vector3(.3f,3.2f,6.8f),wall);
            leftWall.transform.rotation=Quaternion.Euler(0,0,(i%2==0)?1.5f:-1.5f);
            var rightWall=Cube("House Right Wall "+(i+1),p+new Vector3(3.85f,1.1f,.5f),new Vector3(.3f,2.3f,5.8f),wall);
            rightWall.transform.rotation=Quaternion.Euler(0,0,(i%3==0)?-2f:1f);
            Cube("Broken Front Wall A",p+new Vector3(-2.7f,1.15f,-3.35f),new Vector3(2.6f,2.3f,.3f),wall);
            Cube("Broken Front Wall B",p+new Vector3(2.8f,.8f,-3.35f),new Vector3(2.4f,1.6f,.3f),wall);
            // A broken, uneven roof silhouette instead of one flat slab.
            Color roof=new Color(.085f,.078f,.075f);
            var roofA=Cube("Collapsed Roof Left "+(i+1),p+new Vector3(-2.0f,3.08f,.45f),new Vector3(4.5f,.26f,3.7f),roof);
            roofA.transform.rotation=Quaternion.Euler(0,0,(i%2==0)?-7f:5f);
            var roofB=Cube("Collapsed Roof Center "+(i+1),p+new Vector3(1.25f,3.18f,.15f),new Vector3(3.6f,.25f,3.25f),new Color(.105f,.095f,.09f));
            roofB.transform.rotation=Quaternion.Euler(0,(i%2==0)?4f:-6f,(i%3==0)?13f:-9f);
            if(i%3!=0) {
                var roofC=Cube("Fallen Roof Section "+(i+1),p+new Vector3(2.5f,.52f,-1.1f),new Vector3(3.2f,.22f,2.0f),roof);
                roofC.transform.rotation=Quaternion.Euler(0,i*11f,(i%2==0)?-18f:14f);
            }
            Cube("Fallen Roof Beam",p+new Vector3(-1.5f,.35f,-.5f),new Vector3(.25f,.35f,6f),new Color(.12f,.085f,.065f));

            // Layered stone framing, recessed windows and broken roof timbers.
            Color trim=new Color(.31f,.29f,.27f);
            Color shadow=new Color(.045f,.05f,.065f);
            Color timber=new Color(.105f,.068f,.045f);
            float windowSide=(i%2==0)?-1f:1f;
            Cube("Window Recess "+i,p+new Vector3(windowSide*3.68f,1.95f,1.25f),
                new Vector3(.055f,1.05f,1.15f),shadow);
            Cube("Window Lintel "+i,p+new Vector3(windowSide*3.60f,2.52f,1.25f),
                new Vector3(.42f,.16f,1.38f),trim);
            Cube("Window Sill "+i,p+new Vector3(windowSide*3.60f,1.38f,1.25f),
                new Vector3(.42f,.16f,1.38f),trim);
            Cube("Door Header "+i,p+new Vector3(0,2.38f,-3.30f),
                new Vector3(1.65f,.22f,.42f),trim);
            Cube("Door Left Stone "+i,p+new Vector3(-.78f,1.18f,-3.30f),
                new Vector3(.20f,2.35f,.42f),trim);
            Cube("Door Right Stone "+i,p+new Vector3(.78f,1.18f,-3.30f),
                new Vector3(.20f,2.35f,.42f),trim);

            for(int beamIndex=0;beamIndex<3;beamIndex++) {
                float bx=-2.6f+beamIndex*2.35f;
                var rafter=Cube("Exposed Roof Rafter "+i+" "+beamIndex,
                    p+new Vector3(bx,2.65f,-.15f),new Vector3(.16f,2.6f,.18f),timber);
                rafter.transform.rotation=Quaternion.Euler(0,0,(beamIndex%2==0)?-17f:13f);
            }
            var brokenLintel=Cube("Collapsed Diagonal Lintel "+i,
                p+new Vector3((i%2==0)?-2.1f:2.1f,2.75f,-2.95f),
                new Vector3(2.7f,.20f,.24f),timber);
            brokenLintel.transform.rotation=Quaternion.Euler(0,0,(i%2==0)?-21f:18f);
            for(int stoneIndex=0;stoneIndex<3;stoneIndex++) {
                float sx=-1.4f+stoneIndex*1.25f;
                var fallenStone=GameObject.CreatePrimitive(PrimitiveType.Sphere);
                fallenStone.name="House Interior Fallen Masonry "+i+" "+stoneIndex;
                fallenStone.transform.position=p+new Vector3(sx,.22f+stoneIndex*.035f,.2f+(stoneIndex%2)*.8f);
                fallenStone.transform.localScale=new Vector3(.8f,.38f,.65f);
                fallenStone.transform.rotation=Quaternion.Euler(0,i*19f+stoneIndex*23f,(stoneIndex-1)*8f);
                ConfigureStatic(fallenStone,new Color(.17f+stoneIndex*.018f,.16f+stoneIndex*.016f,.16f+stoneIndex*.014f),new Vector2(1f,1f));
                Object.Destroy(fallenStone.GetComponent<Collider>());
            }
            // Distinct door planks and a broken shutter make each shell less repetitive.
            if(i%2==0) {
                var doorPlank=Cube("House Hanging Door Plank "+i,p+new Vector3(.22f,.92f,-3.12f),new Vector3(.24f,1.75f,.10f),timber);
                doorPlank.transform.rotation=Quaternion.Euler(0,0,(i%4==0)?-5f:4f);
                Cube("House Door Iron Strap "+i,p+new Vector3(.22f,1.12f,-3.05f),new Vector3(.62f,.075f,.045f),trim);
                var shutter=Cube("House Broken Window Shutter "+i,p+new Vector3(windowSide*3.48f,1.92f,1.25f),new Vector3(.12f,.72f,.78f),timber);
                shutter.transform.rotation=Quaternion.Euler(0,0,(i%4==0)?12f:-9f);
            }
            if(i%3==0) {
                var chimney=Cube("Collapsed House Chimney "+i,p+new Vector3(2.35f,3.65f,2.15f),new Vector3(.72f,1.65f,.72f),new Color(.16f,.15f,.15f));
                chimney.transform.rotation=Quaternion.Euler(0,0,(i%2==0)?-5f:7f);
                Cube("Chimney Broken Cap "+i,p+new Vector3(2.35f,4.48f,2.15f),new Vector3(.95f,.16f,.90f),trim);
            }
        }
        int debrisCount=QualitySettings.GetQualityLevel()==0?18:34;
        for(int i=0;i<debrisCount;i++) {
            float x=Mathf.Sin(i*17.13f)*47, z=Mathf.Cos(i*9.71f)*47;
            Cube("Debris",new Vector3(x,.25f,z),new Vector3(.6f,.5f,.8f),new Color(.29f,.28f,.27f));
        }
    }

    void BuildLandmarks() {
        // Village well and ruined shrine.
        var well=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        well.name="Old Village Well";well.transform.position=new Vector3(0,.55f,8);
        well.transform.localScale=new Vector3(3,1,3);
        ConfigureStatic(well,new Color(.18f,.19f,.2f),new Vector2(1.2f,1.2f));
        var wellRim=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wellRim.name="Village Well Carved Stone Rim";
        wellRim.transform.position=new Vector3(0,1.62f,8);
        wellRim.transform.localScale=new Vector3(3.25f,.16f,3.25f);
        ConfigureStatic(wellRim,new Color(.28f,.27f,.25f),Vector2.one);
        var wellWater=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        wellWater.name="Village Well Dark Water";
        wellWater.transform.position=new Vector3(0,1.54f,8);
        wellWater.transform.localScale=new Vector3(2.55f,.035f,2.55f);
        ConfigureStatic(wellWater,new Color(.018f,.035f,.052f),Vector2.one);
        for(int side=-1;side<=1;side+=2) {
            var support=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            support.name="Village Well Timber Support";
            support.transform.position=new Vector3(side*1.35f,2.85f,8);
            support.transform.localScale=new Vector3(.13f,1.25f,.13f);
            ConfigureStatic(support,new Color(.12f,.075f,.045f),Vector2.one);
        }
        var wellBeam=Cube("Village Well Crossbeam",new Vector3(0,4.02f,8),new Vector3(3.15f,.16f,.18f),new Color(.11f,.07f,.045f));
        var wellRoof=Cube("Village Well Broken Canopy",new Vector3(0,4.30f,8),new Vector3(3.5f,.18f,2.5f),new Color(.09f,.075f,.065f));
        wellRoof.transform.rotation=Quaternion.Euler(0,0,5f);
        Cube("Shrine Base",new Vector3(0,.3f,-39),new Vector3(12,.6f,8),new Color(.2f,.2f,.22f));
        Cube("Shrine Pillar Left",new Vector3(-4,3,-39),new Vector3(1,6,1),new Color(.28f,.27f,.26f));
        Cube("Shrine Pillar Right",new Vector3(4,3,-39),new Vector3(1,6,1),new Color(.28f,.27f,.26f));
        Cube("Shrine Broken Lintel",new Vector3(0,6,-39),new Vector3(9,.7f,1.3f),new Color(.24f,.23f,.22f));
        var exit=GameObject.CreatePrimitive(PrimitiveType.Cube);exit.name="Stage One Shrine Exit";exit.transform.position=new Vector3(0,1,-39);exit.transform.localScale=new Vector3(9,2,7);exit.GetComponent<Renderer>().enabled=false;exit.GetComponent<Collider>().isTrigger=true;exit.AddComponent<DIStageExit>();
    }

    void BuildCheckpoints() {
        Vector3[] positions={
            new Vector3(-43,1,-42), new Vector3(42,1,-15),
            new Vector3(-40,1,37), new Vector3(95,1,15),
            new Vector3(0,1,112), new Vector3(115,1,115)
        };
        for(int i=0;i<6;i++) {
            var cp=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cp.name="Checkpoint "+(i+1);cp.transform.position=positions[i];
            cp.transform.localScale=new Vector3(1.8f,1.4f,1.8f);
            cp.GetComponent<Renderer>().material.color=new Color(.12f,.65f,.85f);
            cp.GetComponent<Collider>().isTrigger=true;
            Color stone=new Color(.19f,.21f,.25f),rune=new Color(.12f,.48f,.66f);
            Cube("Checkpoint Stone Plinth "+(i+1),positions[i]+new Vector3(0,-.38f,0),new Vector3(3.0f,.38f,3.0f),stone);
            int pillars=QualitySettings.GetQualityLevel()==0?2:4;
            for(int p=0;p<pillars;p++) {
                float angle=p*(pillars==2?Mathf.PI:Mathf.PI*.5f);
                Vector3 offset=new Vector3(Mathf.Cos(angle)*1.12f,1.05f,Mathf.Sin(angle)*1.12f);
                Cube("Checkpoint Rune Pillar "+(i+1),positions[i]+offset,new Vector3(.22f,2.1f,.22f),stone);
                Cube("Checkpoint Rune Inlay "+(i+1),positions[i]+offset+new Vector3(0,.05f,.12f),new Vector3(.07f,.72f,.035f),rune);
            }
            Cube("Checkpoint Broken Crown "+(i+1),positions[i]+new Vector3(0,2.12f,0),new Vector3(2.5f,.18f,.24f),stone);
            var crystal=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crystal.name="Checkpoint Soul Beacon "+(i+1);
            crystal.transform.position=positions[i]+new Vector3(0,1.55f,0);
            crystal.transform.localScale=new Vector3(.42f,.78f,.42f);
            ConfigureStatic(crystal,new Color(.22f,.72f,.92f),Vector2.one);
            var crystalCollider=crystal.GetComponent<Collider>();if(crystalCollider)Object.Destroy(crystalCollider);
            cp.AddComponent<DICheckpoint>().index=i+1;
        }
    }


    void BuildGraveyard() {
        Vector3 center=new Vector3(-39,0,-4);
        int graveCount=QualitySettings.GetQualityLevel()==0?6:9;
        for(int i=0;i<graveCount;i++) {
            float x=(i%3)*2.4f-2.4f, z=(i/3)*3.1f-3.1f;
            Cube("Forgotten Grave",center+new Vector3(x,.35f,z),new Vector3(1.15f,.22f,1.9f),new Color(.19f,.20f,.22f));
            Cube("Weathered Headstone",center+new Vector3(x,.95f,z+1.1f),new Vector3(.75f,1.2f,.22f),new Color(.27f,.28f,.30f));
            Cube("Headstone Mark",center+new Vector3(x,1.05f,z+.96f),new Vector3(.12f,.62f,.035f),new Color(.12f,.13f,.15f));
        }
    }

    void BuildDeadTrees() {
        Vector3[] roots={new Vector3(-46,0,18),new Vector3(46,0,28),new Vector3(-44,0,-31),new Vector3(45,0,-42),new Vector3(13,0,47),new Vector3(-13,0,47)};
        int treeCount=QualitySettings.GetQualityLevel()==0?4:roots.Length;
        for(int i=0;i<treeCount;i++) {
            var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);trunk.name="Dead Village Tree";trunk.transform.position=roots[i]+Vector3.up*2.2f;trunk.transform.localScale=new Vector3(.48f,2.3f,.48f);trunk.transform.rotation=Quaternion.Euler(0,0,(i%2==0?8f:-9f));
            ConfigureStatic(trunk,new Color(.13f,.105f,.095f),Vector2.one);
            Cube("Broken Branch",roots[i]+new Vector3(i%2==0?-.9f:1f,3.7f,.1f),new Vector3(2.2f,.22f,.24f),new Color(.13f,.105f,.095f));
            Cube("Dead Branch Tip",roots[i]+new Vector3(i%2==0?-1.7f:1.8f,4.25f,.1f),new Vector3(.2f,1.2f,.2f),new Color(.13f,.105f,.095f));
        }
    }

    void BuildBarricades() {
        for(int i=0;i<5;i++) {
            Vector3 p=new Vector3(-20+i*10,.55f,12+(i%2)*2);
            Cube("Broken Road Barricade",p,new Vector3(4,.22f,.25f),new Color(.16f,.11f,.085f));
            Cube("Barricade Post L",p+new Vector3(-1.5f,-.2f,0),new Vector3(.22f,1.5f,.22f),new Color(.14f,.095f,.07f));
            Cube("Barricade Post R",p+new Vector3(1.5f,-.2f,0),new Vector3(.22f,1.5f,.22f),new Color(.14f,.095f,.07f));
        }
    }

    void BuildLoot() {
        MakePickup("Gold Cache",new Vector3(-15,.7f,-12),DIPickup.Kind.Gold,35,new Color(1f,.72f,.12f));
        MakePickup("Potion Cache",new Vector3(17,.7f,17),DIPickup.Kind.Potion,2,new Color(.8f,.12f,.2f));
        MakePickup("Upgrade Materials",new Vector3(-31,.7f,17),DIPickup.Kind.Material,3,new Color(.2f,.75f,.55f));
        MakePickup("Hidden Gold",new Vector3(34,.7f,-38),DIPickup.Kind.Gold,60,new Color(1f,.72f,.12f));
        MakePickup("Village Potion",new Vector3(5,.7f,-32),DIPickup.Kind.Potion,1,new Color(.8f,.12f,.2f));
    }

    void MakePickup(string n,Vector3 pos,DIPickup.Kind kind,int amount,Color color) {
        int pickupId=++nextPickupId;
        if(PlayerPrefs.GetInt("DI_PickupDefeated_"+pickupId,0)==1)return;
        var o=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        o.name=n;o.transform.position=pos;o.transform.localScale=Vector3.one*.8f;
        var pickupRenderer=o.GetComponent<Renderer>();
        if(pickupRenderer){var pickupMaterial=SharedPartMaterial(color);if(pickupMaterial)pickupRenderer.sharedMaterial=pickupMaterial;}
        var pickupCollider=o.GetComponent<Collider>();
        if(pickupCollider)pickupCollider.isTrigger=true;
        var pickup=o.AddComponent<DIPickup>();pickup.kind=kind;pickup.amount=amount;pickup.persistentIndex=pickupId;
    }

    void BuildEnemies() {
        SpawnEnemy("Village Stalker",new Vector3(-15,1,-22),50,7,2.8f,false,new Color(.25f,.12f,.16f));
        SpawnEnemy("Village Stalker",new Vector3(18,1,-12),50,7,2.8f,false,new Color(.25f,.12f,.16f));
        SpawnEnemy("Ash Guard",new Vector3(-30,1,0),95,11,1.8f,false,new Color(.22f,.24f,.29f));
        SpawnEnemy("Ash Guard",new Vector3(30,1,25),95,11,1.8f,false,new Color(.22f,.24f,.29f));
        SpawnEnemy("Ruin Hound",new Vector3(8,1,26),42,6,3.8f,false,new Color(.32f,.18f,.12f));
        SpawnEnemy("Ruin Hound",new Vector3(-8,1,-35),42,6,3.8f,false,new Color(.32f,.18f,.12f));
        SpawnEnemy("Village Stalker",new Vector3(40,1,0),50,7,2.8f,false,new Color(.25f,.12f,.16f));
        SpawnEnemy("Ash Guard",new Vector3(-40,1,28),95,11,1.8f,false,new Color(.22f,.24f,.29f));
        SpawnEnemy("Ruin Hound",new Vector3(36,1,-38),42,6,3.8f,false,new Color(.32f,.18f,.12f));
        SpawnEnemy("Boss - The Fallen Knight",new Vector3(35,1,153),450,18,1.6f,true,new Color(.45f,.08f,.08f));
        SpawnEnemy("Boss - The Abyss Lord",new Vector3(178,1,145),520,20,1.4f,true,new Color(.12f,.12f,.38f));
        SpawnEnemy("Forest Stalker",new Vector3(102,1,20),90,11,2.7f,false,new Color(.13f,.20f,.14f));
        SpawnEnemy("Forest Stalker",new Vector3(145,1,32),105,12,2.5f,false,new Color(.13f,.20f,.14f));
        SpawnEnemy("Ruin Sentinel",new Vector3(25,1,120),130,14,1.8f,false,new Color(.28f,.25f,.19f));
        SpawnEnemy("Ruin Sentinel",new Vector3(-32,1,135),145,15,1.7f,false,new Color(.28f,.25f,.19f));
        SpawnEnemy("Abyss Guard",new Vector3(165,1,110),155,16,2f,false,new Color(.12f,.10f,.22f));
    }

    void SpawnEnemy(string n,Vector3 p,float hp,float dmg,float speed,bool boss,Color color) {
        int spawnId=++nextEnemyId;
        var progress=FindObjectOfType<DIGameManager>();
        if(boss&&progress){if(n.Contains("Fallen")&&progress.fallenKnightDefeated)return;if(n.Contains("Abyss")&&progress.abyssLordDefeated)return;}
        if(PlayerPrefs.GetInt("DI_EnemyDefeated_"+spawnId,0)==1)return;
        var e=GameObject.CreatePrimitive(PrimitiveType.Capsule);
        e.name=n+" #"+spawnId;e.transform.position=p;
        bool hound=n.Contains("Hound");
        e.transform.localScale=boss?new Vector3(1.75f,2.25f,1.75f):(hound?new Vector3(1.05f,.62f,1.45f):n.Contains("Guard")?new Vector3(1.18f,1.22f,1.18f):new Vector3(.82f,1.05f,.82f));
        var enemyRenderer=e.GetComponent<Renderer>();
        if(enemyRenderer)enemyRenderer.enabled=false; // Keep the root capsule only as a hidden gameplay collider.
        if(hound){
            e.transform.rotation=Quaternion.Euler(90,0,0);
            Color hide=color*1.12f;
            AddOrganicPart(e.transform,"Hound Muscular Body",new Vector3(0,0,0),new Vector3(.92f,.66f,1.38f),hide);
            AddOrganicPart(e.transform,"Hound Chest",new Vector3(0,.06f,.38f),new Vector3(.68f,.72f,.72f),hide);
            AddPart(e.transform,"Hound Neck",new Vector3(0,.05f,.42f),new Vector3(.58f,.58f,.55f),hide);
            AddPart(e.transform,"Hound Skull",new Vector3(0,.10f,.72f),new Vector3(.48f,.48f,.48f),hide);
            AddPart(e.transform,"Hound Muzzle",new Vector3(0,-.02f,.98f),new Vector3(.34f,.25f,.30f),new Color(.16f,.10f,.085f));
            AddPart(e.transform,"Hound Ear Left",new Vector3(-.19f,.37f,.68f),new Vector3(.15f,.34f,.17f),hide);
            AddPart(e.transform,"Hound Ear Right",new Vector3(.19f,.37f,.68f),new Vector3(.15f,.34f,.17f),hide);
            AddPart(e.transform,"Hound Eye Left",new Vector3(-.18f,.17f,.90f),new Vector3(.07f,.07f,.035f),new Color(.9f,.24f,.08f));
            AddPart(e.transform,"Hound Eye Right",new Vector3(.18f,.17f,.90f),new Vector3(.07f,.07f,.035f),new Color(.9f,.24f,.08f));
            AddPart(e.transform,"Hound Front Leg Left",new Vector3(-.30f,-.42f,.40f),new Vector3(.18f,.72f,.20f),hide);
            AddPart(e.transform,"Hound Front Leg Right",new Vector3(.30f,-.42f,.40f),new Vector3(.18f,.72f,.20f),hide);
            AddPart(e.transform,"Hound Rear Leg Left",new Vector3(-.30f,-.42f,-.42f),new Vector3(.20f,.68f,.22f),hide);
            AddPart(e.transform,"Hound Rear Leg Right",new Vector3(.30f,-.42f,-.42f),new Vector3(.20f,.68f,.22f),hide);
            AddPart(e.transform,"Hound Tail",new Vector3(0,.12f,-.82f),new Vector3(.16f,.18f,.68f),hide);
            AddPart(e.transform,"Hound Back Ridge",new Vector3(0,.40f,-.12f),new Vector3(.20f,.22f,.92f),new Color(.12f,.10f,.095f));
            for(int spike=0;spike<3;spike++) {
                AddOrganicPart(e.transform,"Hound Ridge Spike "+spike,new Vector3(0,.57f,-.48f+spike*.34f),new Vector3(.13f,.30f,.14f),new Color(.22f,.19f,.17f));
            }
        }
        else {
            Color hide=color*1.12f;
            AddOrganicPart(e.transform,"Enemy Torso",new Vector3(0,.12f,0),new Vector3(.82f,1.12f,.56f),hide);
            AddOrganicPart(e.transform,"Enemy Head",new Vector3(0,.86f,.08f),new Vector3(.55f,.62f,.5f),new Color(.20f,.17f,.16f));
            AddOrganicPart(e.transform,"Enemy Pelvis",new Vector3(0,-.52f,0),new Vector3(.68f,.48f,.5f),color*.88f);
            AddOrganicPart(e.transform,"Enemy Upper Arm Left",new Vector3(-.52f,.12f,0),new Vector3(.28f,.78f,.3f),hide);
            AddOrganicPart(e.transform,"Enemy Upper Arm Right",new Vector3(.52f,.12f,0),new Vector3(.28f,.78f,.3f),hide);
            AddOrganicPart(e.transform,"Enemy Forearm Left",new Vector3(-.57f,-.35f,.08f),new Vector3(.24f,.58f,.25f),color*.82f);
            AddOrganicPart(e.transform,"Enemy Forearm Right",new Vector3(.57f,-.35f,.08f),new Vector3(.24f,.58f,.25f),color*.82f);
            AddOrganicPart(e.transform,"Enemy Leg Left",new Vector3(-.25f,-.91f,0),new Vector3(.30f,.82f,.34f),color*.76f);
            AddOrganicPart(e.transform,"Enemy Leg Right",new Vector3(.25f,-.91f,0),new Vector3(.30f,.82f,.34f),color*.76f);
            AddPart(e.transform,"Ragged Shoulder Left",new Vector3(-.48f,.43f,0),new Vector3(.42f,.34f,.5f),color*1.22f);
            AddPart(e.transform,"Ragged Shoulder Right",new Vector3(.48f,.43f,0),new Vector3(.42f,.34f,.5f),color*1.22f);
            AddPart(e.transform,"Iron Face Mask",new Vector3(0,.88f,.32f),new Vector3(.42f,.35f,.12f),new Color(.22f,.23f,.25f));
            if(!boss&&n.Contains("Forest")) {
                AddPart(e.transform,"Forest Stalker Bark Shoulder Left",new Vector3(-.50f,.48f,-.02f),new Vector3(.42f,.46f,.48f),new Color(.12f,.17f,.12f));
                AddPart(e.transform,"Forest Stalker Bark Shoulder Right",new Vector3(.50f,.48f,-.02f),new Vector3(.42f,.46f,.48f),new Color(.12f,.17f,.12f));
                AddPart(e.transform,"Forest Stalker Antler Left",new Vector3(-.30f,1.34f,-.02f),new Vector3(.13f,.58f,.13f),new Color(.20f,.16f,.11f));
                AddPart(e.transform,"Forest Stalker Antler Right",new Vector3(.30f,1.34f,-.02f),new Vector3(.13f,.58f,.13f),new Color(.20f,.16f,.11f));
                AddPart(e.transform,"Forest Stalker Moss Mantle",new Vector3(0,-.28f,-.36f),new Vector3(.94f,.85f,.16f),new Color(.10f,.15f,.10f));
            }
            if(!boss&&n.Contains("Sentinel")) {
                AddPart(e.transform,"Ruin Sentinel Crown Ridge",new Vector3(0,1.30f,.02f),new Vector3(.18f,.56f,.18f),new Color(.43f,.37f,.25f));
                AddPart(e.transform,"Ruin Sentinel Stone Shoulder Left",new Vector3(-.58f,.45f,.02f),new Vector3(.46f,.42f,.52f),new Color(.32f,.29f,.23f));
                AddPart(e.transform,"Ruin Sentinel Stone Shoulder Right",new Vector3(.58f,.45f,.02f),new Vector3(.46f,.42f,.52f),new Color(.32f,.29f,.23f));
                AddPart(e.transform,"Ruin Sentinel Chest Plate",new Vector3(0,.10f,.34f),new Vector3(.70f,.72f,.16f),new Color(.37f,.34f,.28f));
            }
            if(!boss&&n.Contains("Abyss")) {
                AddPart(e.transform,"Abyss Guard Horn Left",new Vector3(-.32f,1.24f,.02f),new Vector3(.16f,.48f,.16f),new Color(.16f,.14f,.25f));
                AddPart(e.transform,"Abyss Guard Horn Right",new Vector3(.32f,1.24f,.02f),new Vector3(.16f,.48f,.16f),new Color(.16f,.14f,.25f));
                AddPart(e.transform,"Abyss Guard Chest Sigil",new Vector3(0,.18f,.34f),new Vector3(.22f,.32f,.05f),new Color(.15f,.28f,.58f));
            }
            if(boss){
                bool fallen=n.Contains("Fallen");
                Color accent=fallen?new Color(.42f,.075f,.055f):new Color(.12f,.20f,.42f);
                Color metal=fallen?new Color(.31f,.29f,.27f):new Color(.22f,.25f,.34f);
                AddPart(e.transform,"Broken Crown",new Vector3(0,1.22f,.05f),new Vector3(.7f,.22f,.48f),new Color(.38f,.31f,.22f));
                AddPart(e.transform,"Boss Greatblade",new Vector3(.85f,.1f,.3f),new Vector3(.16f,.16f,1.8f),new Color(.48f,.49f,.53f));
                AddPart(e.transform,"Boss Greatblade Crossguard",new Vector3(.85f,.1f,-.58f),new Vector3(.82f,.13f,.17f),metal);
                AddPart(e.transform,"Boss Greatblade Grip",new Vector3(.85f,.1f,-.84f),new Vector3(.16f,.16f,.42f),new Color(.10f,.065f,.045f));
                AddPart(e.transform,"Boss Greatblade Pommel",new Vector3(.85f,.1f,-1.08f),new Vector3(.24f,.24f,.20f),metal);
                AddPart(e.transform,"Boss Chest Plate",new Vector3(0,.12f,.43f),new Vector3(.9f,.8f,.22f),metal);
                AddPart(e.transform,"Boss Chest Sigil",new Vector3(0,.18f,.56f),new Vector3(.25f,.42f,.055f),accent);
                AddOrganicPart(e.transform,"Boss Left Eye Glow",new Vector3(-.13f,.91f,.345f),new Vector3(.075f,.045f,.025f),fallen?new Color(.95f,.12f,.045f):new Color(.20f,.52f,1f));
                AddOrganicPart(e.transform,"Boss Right Eye Glow",new Vector3(.13f,.91f,.345f),new Vector3(.075f,.045f,.025f),fallen?new Color(.95f,.12f,.045f):new Color(.20f,.52f,1f));
                AddPart(e.transform,"Boss War Mantle",new Vector3(0,-.28f,-.48f),new Vector3(1.05f,1.35f,.12f),accent);
                AddPart(e.transform,"Boss Left Arm Plate",new Vector3(-.58f,.05f,.08f),new Vector3(.32f,.72f,.42f),metal);
                AddPart(e.transform,"Boss Right Arm Plate",new Vector3(.58f,.05f,.08f),new Vector3(.32f,.72f,.42f),metal);
                AddPart(e.transform,"Boss Waist Guard",new Vector3(0,-.48f,.34f),new Vector3(.85f,.25f,.2f),accent);
                AddPart(e.transform,"Boss Left Greave",new Vector3(-.28f,-.82f,.12f),new Vector3(.28f,.48f,.32f),metal);
                AddPart(e.transform,"Boss Right Greave",new Vector3(.28f,-.82f,.12f),new Vector3(.28f,.48f,.32f),metal);
                if(fallen) {
                    AddPart(e.transform,"Fallen Knight Broken Brow",new Vector3(0,1.12f,.34f),new Vector3(.62f,.14f,.12f),metal);
                    AddPart(e.transform,"Fallen Knight Crown Spike Left",new Vector3(-.27f,1.43f,.02f),new Vector3(.13f,.55f,.14f),metal);
                    AddPart(e.transform,"Fallen Knight Crown Spike Right",new Vector3(.25f,1.36f,.02f),new Vector3(.12f,.42f,.13f),metal);
                    AddPart(e.transform,"Fallen Knight Red Chest Slash",new Vector3(0,.22f,.565f),new Vector3(.08f,.52f,.035f),accent);
                    AddPart(e.transform,"Fallen Knight Shoulder Crest",new Vector3(-.61f,.47f,.05f),new Vector3(.38f,.16f,.48f),accent);
                } else {
                    AddPart(e.transform,"Abyss Lord Crown Center",new Vector3(0,1.48f,.02f),new Vector3(.20f,.78f,.18f),metal);
                    AddPart(e.transform,"Abyss Lord Crown Horn Left",new Vector3(-.39f,1.40f,.02f),new Vector3(.14f,.68f,.16f),metal);
                    AddPart(e.transform,"Abyss Lord Crown Horn Right",new Vector3(.39f,1.40f,.02f),new Vector3(.14f,.68f,.16f),metal);
                    AddPart(e.transform,"Abyss Lord Chest Rune",new Vector3(0,.18f,.575f),new Vector3(.30f,.10f,.035f),accent);
                    AddPart(e.transform,"Abyss Lord Mantle Clasp",new Vector3(0,.58f,-.56f),new Vector3(.24f,.24f,.07f),metal);
                }
            }
        }
        var ai=e.AddComponent<DIEnemy>();ai.health=hp;ai.damage=dmg;ai.speed=speed;ai.boss=boss;ai.persistentIndex=spawnId;ai.activationRadius=boss?18f:52f;if(boss)e.AddComponent<DIBossDialogue>();
    }
    Material SharedPartMaterial(Color color){
        string key=ColorUtility.ToHtmlStringRGBA(color);
        if(sharedPartMaterials.TryGetValue(key,out Material cached)&&cached)return cached;
        Shader shader=Shader.Find("Standard");
        if(!shader)shader=Shader.Find("Universal Render Pipeline/Lit");
        if(!shader)return null;
        var material=new Material(shader);
        material.color=color;
        material.SetFloat("_Glossiness",.16f);
        material.SetFloat("_Metallic",.04f);
        // Bright accent materials use restrained emission for boss eyes, soul beacons and loot.
        if(material.HasProperty("_EmissionColor")&&Mathf.Max(color.r,Mathf.Max(color.g,color.b))>.85f) {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor",color*1.25f);
        }
        sharedPartMaterials[key]=material;
        return material;
    }

    void AddPart(Transform parent,string n,Vector3 localPos,Vector3 scale,Color color){
        var part=GameObject.CreatePrimitive(PrimitiveType.Cube);part.name=n;part.transform.SetParent(parent);part.transform.localPosition=localPos;part.transform.localScale=scale;
        var renderer=part.GetComponent<Renderer>();
        if(renderer){var material=SharedPartMaterial(color);if(material)renderer.sharedMaterial=material;}
        var col=part.GetComponent<Collider>();if(col)Destroy(col);
    }

    void AddOrganicPart(Transform parent,string n,Vector3 localPos,Vector3 scale,Color color){
        var part=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        part.name=n;
        part.transform.SetParent(parent,false);
        part.transform.localPosition=localPos;
        part.transform.localRotation=Quaternion.identity;
        part.transform.localScale=scale;
        var renderer=part.GetComponent<Renderer>();
        if(renderer){var material=SharedPartMaterial(color);if(material)renderer.sharedMaterial=material;}
        var col=part.GetComponent<Collider>();
        if(col)Destroy(col);
    }

    static float TileNoise(float u,float v,float scale) {
        float a=Mathf.PerlinNoise(u*scale,v*scale);
        float b=Mathf.PerlinNoise((u-1f)*scale,v*scale);
        float c=Mathf.PerlinNoise(u*scale,(v-1f)*scale);
        float d=Mathf.PerlinNoise((u-1f)*scale,(v-1f)*scale);
        return Mathf.Lerp(Mathf.Lerp(a,b,u),Mathf.Lerp(c,d,u),v);
    }

    static Texture2D GetWorldSurfaceTexture() {
        if(worldSurfaceTexture)return worldSurfaceTexture;
        const int size=256;
        worldSurfaceTexture=new Texture2D(size,size,TextureFormat.RGBA32,true);
        worldSurfaceTexture.name="DEAD INSIDE - Tiled Weathered Stone";
        worldSurfaceTexture.wrapMode=TextureWrapMode.Repeat;
        worldSurfaceTexture.filterMode=FilterMode.Trilinear;
        worldSurfaceTexture.anisoLevel=2;
        Color[] pixels=new Color[size*size];
        for(int y=0;y<size;y++)for(int x=0;x<size;x++) {
            float u=(float)x/size,v=(float)y/size;
            float broad=TileNoise(u,v,4f);
            float medium=TileNoise(u,v,17f);
            float fine=TileNoise(u,v,73f);
            float ridge=Mathf.Abs(TileNoise(u,v,23f)-.5f);
            float shade=.72f+(broad-.5f)*.38f+(medium-.5f)*.22f+(fine-.5f)*.12f;
            if(ridge<.018f)shade*=.72f;
            shade=Mathf.Clamp01(shade);
            pixels[y*size+x]=new Color(shade,shade,shade,1f);
        }
        worldSurfaceTexture.SetPixels(pixels);
        worldSurfaceTexture.Apply(true,true);
        return worldSurfaceTexture;
    }

    static Texture2D GetWorldNormalTexture() {
        if(worldNormalTexture)return worldNormalTexture;
        const int size=128;
        float[] heights=new float[size*size];
        for(int y=0;y<size;y++)for(int x=0;x<size;x++){
            float u=(float)x/size,v=(float)y/size;
            heights[y*size+x]=TileNoise(u,v,4f)*.38f+TileNoise(u,v,17f)*.22f+TileNoise(u,v,73f)*.12f+Mathf.Abs(TileNoise(u,v,23f)-.5f)*.28f;
        }
        worldNormalTexture=new Texture2D(size,size,TextureFormat.RGBA32,true,true);
        worldNormalTexture.name="DEAD INSIDE - Weathered Stone Normal";
        worldNormalTexture.wrapMode=TextureWrapMode.Repeat;
        worldNormalTexture.filterMode=FilterMode.Trilinear;
        worldNormalTexture.anisoLevel=2;
        Color[] pixels=new Color[size*size];
        for(int y=0;y<size;y++)for(int x=0;x<size;x++){
            int left=y*size+(x+size-1)%size;
            int right=y*size+(x+1)%size;
            int down=((y+size-1)%size)*size+x;
            int up=((y+1)%size)*size+x;
            Vector3 normal=new Vector3((heights[left]-heights[right])*2.4f,1f,(heights[down]-heights[up])*2.4f).normalized;
            pixels[y*size+x]=new Color(normal.x*.5f+.5f,normal.y*.5f+.5f,normal.z*.5f+.5f,1f);
        }
        worldNormalTexture.SetPixels(pixels);
        worldNormalTexture.Apply(true,true);
        return worldNormalTexture;
    }

    Material SharedWorldMaterial(Color color, Renderer renderer, Vector2 tileScale) {
        string key=ColorUtility.ToHtmlStringRGBA(color)+"_"+Mathf.RoundToInt(tileScale.x*10f)+"_"+Mathf.RoundToInt(tileScale.y*10f);
        if(sharedWorldMaterials.TryGetValue(key,out Material cached) && cached) return cached;
        Shader shader=Shader.Find("Standard");
        if(!shader) shader=Shader.Find("Universal Render Pipeline/Lit");
        if(!shader && renderer) shader=renderer.sharedMaterial.shader;
        if(!shader) return renderer?renderer.sharedMaterial:null;
        var material=new Material(shader);
        material.color=color;
        material.SetFloat("_Glossiness",.18f);
        material.SetFloat("_Metallic",0f);
        material.mainTexture=GetWorldSurfaceTexture();
        material.mainTextureScale=tileScale;
        if(material.HasProperty("_BumpMap")){
            material.EnableKeyword("_NORMALMAP");
            material.SetTexture("_BumpMap",GetWorldNormalTexture());
            material.SetFloat("_BumpScale",.22f);
        }
        sharedWorldMaterials[key]=material;
        return material;
    }

    void ConfigureStatic(GameObject obj,Color color,Vector2 tileScale) {
        if(!obj) return;
        var renderer=obj.GetComponent<Renderer>();
        if(renderer) {
            var material=SharedWorldMaterial(color,renderer,tileScale);
            if(material) renderer.sharedMaterial=material;
        }
        obj.isStatic=true;
        obj.transform.SetParent(transform,true);
    }


    void OnDestroy() {
        // These caches are static so all generated meshes share them during the scene.
        // Release them when the builder's scene is unloaded to avoid retaining GPU resources.
        foreach(Material material in sharedWorldMaterials.Values)
            if(material)Destroy(material);
        sharedWorldMaterials.Clear();

        foreach(Material material in sharedPartMaterials.Values)
            if(material)Destroy(material);
        sharedPartMaterials.Clear();

        if(worldSurfaceTexture) {
            Destroy(worldSurfaceTexture);
            worldSurfaceTexture=null;
        }
        if(worldNormalTexture) {
            Destroy(worldNormalTexture);
            worldNormalTexture=null;
        }
    }

    GameObject Cube(string n,Vector3 p,Vector3 s,Color c) {
        var o=GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name=n;o.transform.position=p;o.transform.localScale=s;
        Vector2 tiling=new Vector2(Mathf.Max(1f,s.x/3f),Mathf.Max(1f,s.z/3f));
        ConfigureStatic(o,c,tiling);
        return o;
    }
}
