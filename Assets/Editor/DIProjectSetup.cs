using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Collections.Generic;

public static class DIProjectSetup {
    static void SetOwnedMaterialColor(Renderer renderer,Color color) {
        if(!renderer) return;
        Material source=renderer.sharedMaterial;
        if(!source) return;
        var ownedMaterial=new Material(source);
        ownedMaterial.color=color;
        renderer.sharedMaterial=ownedMaterial;
    }
    static bool suppressBuildDialog = false;
    public static void CreateForBuild() {
        suppressBuildDialog = true;
        try { Create(); }
        finally { suppressBuildDialog = false; }
    }

    static void AddHumanDetails(Transform root,bool castiel){
        Color armor=new Color(.055f,.065f,.085f);
        Color cloth=castiel?new Color(.55f,.055f,.07f):new Color(.06f,.22f,.48f);
        Color hair=new Color(.025f,.02f,.025f);
        Color skin=new Color(.68f,.52f,.42f);
        Color leather=new Color(.12f,.075f,.045f);
        Color steel=new Color(.24f,.27f,.32f);
        Color brotherAccent=castiel?new Color(.62f,.075f,.075f):new Color(.08f,.36f,.68f);
        Dictionary<string,Material> characterMaterials=new Dictionary<string,Material>();
        Material GetMaterial(Color color){
            string key=ColorUtility.ToHtmlStringRGBA(color);
            if(characterMaterials.TryGetValue(key,out Material cached))return cached;
            Shader shader=Shader.Find("Standard");if(!shader)shader=Shader.Find("Diffuse");
            var material=new Material(shader);material.color=color;
            float brightness=(color.r+color.g+color.b)/3f;
            float chroma=Mathf.Max(color.r,Mathf.Max(color.g,color.b))-Mathf.Min(color.r,Mathf.Min(color.g,color.b));
            bool metal=brightness>.18f&&chroma<.16f;
            if(material.HasProperty("_Metallic"))material.SetFloat("_Metallic",metal ? .62f : .035f);
            if(material.HasProperty("_Glossiness"))material.SetFloat("_Glossiness",metal ? .68f : .24f);
            characterMaterials[key]=material;return material;
        }

        GameObject Make(string n,Vector3 pos,Vector3 scale,Color color,PrimitiveType type=PrimitiveType.Sphere){
            var o=GameObject.CreatePrimitive(type);
            o.name=n;o.transform.SetParent(root,false);o.transform.localPosition=pos;o.transform.localScale=scale;
            var r=o.GetComponent<Renderer>();if(r)r.sharedMaterial=GetMaterial(color);
            var c=o.GetComponent<Collider>();if(c)Object.DestroyImmediate(c);
            return o;
        }
        GameObject MakeOn(Transform parent,string n,Vector3 pos,Vector3 scale,Color color,PrimitiveType type=PrimitiveType.Sphere){
            var o=GameObject.CreatePrimitive(type);
            o.name=n;o.transform.SetParent(parent,false);o.transform.localPosition=pos;o.transform.localScale=scale;
            var r=o.GetComponent<Renderer>();if(r)r.sharedMaterial=GetMaterial(color);
            var c=o.GetComponent<Collider>();if(c)Object.DestroyImmediate(c);
            return o;
        }
        GameObject MakeHumanHead(Transform parent,string n,Vector3 pos,Vector3 scale,Color color){
            var obj=new GameObject(n);
            obj.transform.SetParent(parent,false);
            obj.transform.localPosition=pos;
            obj.transform.localScale=scale;
            const int segments=12;
            float[] ys={-.50f,-.37f,-.12f,.15f,.36f,.50f};
            float[] widths={.22f,.36f,.48f,.47f,.38f,.16f};
            float[] depths={.25f,.34f,.405f,.39f,.31f,.15f};
            Vector3[] vertices=new Vector3[ys.Length*segments+2];
            for(int ring=0;ring<ys.Length;ring++){
                for(int i=0;i<segments;i++){
                    float angle=(Mathf.PI*2f*i)/segments;
                    vertices[ring*segments+i]=new Vector3(Mathf.Sin(angle)*widths[ring],ys[ring],Mathf.Cos(angle)*depths[ring]);
                }
            }
            int bottom=ys.Length*segments,top=bottom+1;
            vertices[bottom]=new Vector3(0,ys[0],0);
            vertices[top]=new Vector3(0,ys[ys.Length-1],0);
            int[] triangles=new int[(ys.Length-1)*segments*6+segments*6];
            int t=0;
            for(int ring=0;ring<ys.Length-1;ring++)for(int i=0;i<segments;i++){
                int a=ring*segments+i,b=ring*segments+(i+1)%segments;
                int d=(ring+1)*segments+(i+1)%segments,e=(ring+1)*segments+i;
                triangles[t++]=a;triangles[t++]=b;triangles[t++]=e;
                triangles[t++]=b;triangles[t++]=d;triangles[t++]=e;
            }
            for(int i=0;i<segments;i++){
                int next=(i+1)%segments;
                triangles[t++]=bottom;triangles[t++]=next;triangles[t++]=i;
                int a=(ys.Length-1)*segments+i,b=(ys.Length-1)*segments+next;
                triangles[t++]=top;triangles[t++]=a;triangles[t++]=b;
            }
            var mesh=new Mesh();
            mesh.name=n+" - Sculpted Low Poly Mesh";
            mesh.vertices=vertices;mesh.triangles=triangles;
            mesh.RecalculateNormals();mesh.RecalculateBounds();
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            obj.AddComponent<MeshRenderer>().sharedMaterial=GetMaterial(color);
            return obj;
        }

        GameObject MakeTaperedTorso(){
            var o=new GameObject("Tapered Black Chest Armor");
            o.transform.SetParent(root,false);
            o.transform.localPosition=new Vector3(0,.39f,.015f);
            o.transform.localScale=new Vector3(.73f,.63f,.43f);
            float[] ys={-.5f,-.18f,.22f,.5f};
            float[] widths={.34f,.47f,.43f,.35f};
            float[] depths={.34f,.43f,.39f,.30f};
            Vector3[] vertices=new Vector3[34];
            for(int ring=0;ring<4;ring++)for(int i=0;i<8;i++){
                float angle=i*Mathf.PI/4f;
                vertices[ring*8+i]=new Vector3(Mathf.Sin(angle)*widths[ring],ys[ring],Mathf.Cos(angle)*depths[ring]);
            }
            vertices[32]=new Vector3(0,ys[0],0);
            vertices[33]=new Vector3(0,ys[3],0);
            int[] triangles=new int[8*3*6+8*3*2];
            int t=0;
            for(int ring=0;ring<3;ring++)for(int i=0;i<8;i++){
                int a=ring*8+i,b=ring*8+(i+1)%8,c=(ring+1)*8+i,d=(ring+1)*8+(i+1)%8;
                triangles[t++]=a;triangles[t++]=b;triangles[t++]=c;
                triangles[t++]=b;triangles[t++]=d;triangles[t++]=c;
            }
            for(int i=0;i<8;i++){
                int next=(i+1)%8;
                triangles[t++]=32;triangles[t++]=next;triangles[t++]=i;
                triangles[t++]=33;triangles[t++]=24+i;triangles[t++]=24+next;
            }
            var mesh=new Mesh();mesh.name="Tapered Low Poly Chest Armor Mesh";
            mesh.vertices=vertices;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();
            o.AddComponent<MeshFilter>().sharedMesh=mesh;
            o.AddComponent<MeshRenderer>().sharedMaterial=GetMaterial(armor);
            return o;
        }

        // Faceted tapered hair strands: custom meshes replace the rounded primitive hair clumps.\n        GameObject MakeHairStrand(Transform parent,string name,Vector3 start,Vector3 end,float width){\n            var go=new GameObject(name);go.transform.SetParent(parent,false);\n            Vector3 axis=(end-start).normalized;Vector3 side=Vector3.Cross(axis,Vector3.forward);if(side.sqrMagnitude<.01f)side=Vector3.right;side.Normalize();Vector3 depth=Vector3.Cross(axis,side).normalized;\n            Vector3[] v=new Vector3[12];float[] taper={1f,.88f,.64f,.34f};\n            for(int ring=0;ring<4;ring++){float t=ring/3f;Vector3 center=Vector3.Lerp(start,end,t);float w=width*taper[ring];v[ring*3]=center+side*w;v[ring*3+1]=center-side*w;v[ring*3+2]=center+depth*w*.48f;}\n            int[] tri={0,3,1,1,3,4,1,4,2,2,4,5,2,5,0,0,5,3,3,6,4,4,6,7,4,7,5,5,7,8,5,8,3,3,8,6,6,9,7,7,9,10,7,10,8,8,10,11,8,11,6,6,11,9};\n            var mesh=new Mesh();mesh.name=name+" Mesh";mesh.vertices=v;mesh.triangles=tri;mesh.RecalculateNormals();mesh.RecalculateBounds();\n            go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=GetMaterial(hair);return go;\n        }\n\n        // Curved low-poly cloth ribbon used for scarf tails and the chest drape.\n        GameObject MakeClothRibbon(Transform parent,string name,Vector3[] centers,float[] widths){\n            var go=new GameObject(name);go.transform.SetParent(parent,false);Vector3[] v=new Vector3[centers.Length*2];\n            for(int i=0;i<centers.Length;i++){Vector3 tangent=(i==centers.Length-1?centers[i]-centers[i-1]:centers[Mathf.Min(i+1,centers.Length-1)]-centers[i]).normalized;Vector3 side=Vector3.Cross(tangent,Vector3.forward);if(side.sqrMagnitude<.01f)side=Vector3.right;side.Normalize();v[i*2]=centers[i]-side*widths[i];v[i*2+1]=centers[i]+side*widths[i];}\n            int[] tri=new int[(centers.Length-1)*12];int t=0;for(int i=0;i<centers.Length-1;i++){int a=i*2,b=a+1,d=a+2,e=a+3;tri[t++]=a;tri[t++]=b;tri[t++]=d;tri[t++]=b;tri[t++]=e;tri[t++]=d;tri[t++]=d;tri[t++]=b;tri[t++]=a;tri[t++]=d;tri[t++]=e;tri[t++]=b;}\n            var mesh=new Mesh();mesh.name=name+" Mesh";mesh.vertices=v;mesh.triangles=tri;mesh.RecalculateNormals();mesh.RecalculateBounds();go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=GetMaterial(cloth);return go;\n        }\n\n        // Neck and layered torso silhouette.
        Make("Neck",new Vector3(0,.69f,.015f),new Vector3(.22f,.28f,.22f),skin);
        MakeTaperedTorso();
        Make("Chest Plate Center",new Vector3(0,.43f,.238f),new Vector3(.43f,.48f,.105f),new Color(.095f,.11f,.14f));
        Make("Upper Chest Guard",new Vector3(0,.63f,.19f),new Vector3(.54f,.20f,.13f),steel);
        Make("Lower Torso Armor",new Vector3(0,-.12f,.015f),new Vector3(.62f,.31f,.40f),armor,PrimitiveType.Capsule);
        Make("Leather Waist Belt",new Vector3(0,.075f,.015f),new Vector3(.69f,.14f,.46f),leather,PrimitiveType.Cube);
        Make("Iron Belt Buckle",new Vector3(0,.075f,.252f),new Vector3(.14f,.13f,.045f),steel,PrimitiveType.Cube);
        Make("Front Waist Tabard",new Vector3(0,-.19f,.235f),new Vector3(.48f,.30f,.075f),cloth,PrimitiveType.Cube);
        Make("Left Waist Armor Flap",new Vector3(-.29f,-.18f,.10f),new Vector3(.16f,.34f,.28f),armor,PrimitiveType.Cube);
        Make("Right Waist Armor Flap",new Vector3(.29f,-.18f,.10f),new Vector3(.16f,.34f,.28f),armor,PrimitiveType.Cube);
        Make("Left Belt Pouch",new Vector3(-.40f,.04f,.08f),new Vector3(.15f,.17f,.14f),leather,PrimitiveType.Cube);
        Make("Right Belt Pouch",new Vector3(.40f,.04f,.08f),new Vector3(.15f,.17f,.14f),leather,PrimitiveType.Cube);
        Make("Diagonal Chest Strap",new Vector3(-.09f,.40f,.285f),new Vector3(.095f,.67f,.045f),leather,PrimitiveType.Cube);
        Make("Brotherhood Chest Crest",new Vector3(0,.43f,.333f),new Vector3(.13f,.18f,.035f),castiel?new Color(.72f,.12f,.08f):new Color(.12f,.38f,.78f));

        // A dedicated head pivot keeps the jaw, eyes and hair aligned when the head turns.
        var headPivot=new GameObject("Human head");
        headPivot.transform.SetParent(root,false);
        headPivot.transform.localPosition=new Vector3(0,.96f,.02f);
        MakeHumanHead(headPivot.transform,"Head Mesh",Vector3.zero,castiel?new Vector3(.37f,.46f,.34f):new Vector3(.35f,.43f,.32f),skin);
        MakeOn(headPivot.transform,"Jaw",new Vector3(0,-.17f,.055f),castiel?new Vector3(.29f,.19f,.29f):new Vector3(.265f,.155f,.27f),skin);
        MakeOn(headPivot.transform,"Black hair",new Vector3(0,.24f,-.045f),new Vector3(.41f,.24f,.39f),hair);
        MakeOn(headPivot.transform,"Hair Fringe",new Vector3(0,.145f,.16f),new Vector3(.34f,.13f,.13f),hair);
        MakeOn(headPivot.transform,"Left Ear",new Vector3(-.185f,-.01f,0),new Vector3(.075f,.12f,.08f),skin);
        MakeOn(headPivot.transform,"Right Ear",new Vector3(.185f,-.01f,0),new Vector3(.075f,.12f,.08f),skin);
        Color eyeWhite=new Color(.9f,.87f,.8f),pupil=new Color(.018f,.015f,.018f);
        Vector3 eyeScale=castiel?new Vector3(.064f,.045f,.027f):new Vector3(.061f,.043f,.026f);
        MakeOn(headPivot.transform,"Left Eye",new Vector3(-.083f,.055f,.164f),eyeScale,eyeWhite);
        MakeOn(headPivot.transform,"Right Eye",new Vector3(.083f,.055f,.164f),eyeScale,eyeWhite);
        Color iris=castiel?new Color(.48f,.20f,.10f):new Color(.10f,.43f,.68f);
        MakeOn(headPivot.transform,"Left Iris",new Vector3(-.083f,.055f,.181f),new Vector3(.043f,.039f,.012f),iris);
        MakeOn(headPivot.transform,"Right Iris",new Vector3(.083f,.055f,.181f),new Vector3(.043f,.039f,.012f),iris);
        MakeOn(headPivot.transform,"Left Pupil",new Vector3(-.083f,.055f,.188f),new Vector3(.025f,.035f,.012f),pupil);
        MakeOn(headPivot.transform,"Right Pupil",new Vector3(.083f,.055f,.188f),new Vector3(.025f,.035f,.012f),pupil);
        Vector3 browScale=castiel?new Vector3(.09f,.022f,.025f):new Vector3(.085f,.017f,.022f);
        MakeOn(headPivot.transform,"Left Eyebrow",new Vector3(-.083f,.118f,.172f),browScale,hair,PrimitiveType.Cube);
        MakeOn(headPivot.transform,"Right Eyebrow",new Vector3(.083f,.118f,.172f),browScale,hair,PrimitiveType.Cube);
        MakeOn(headPivot.transform,"Nose",new Vector3(0,-.015f,.205f),castiel?new Vector3(.052f,.085f,.065f):new Vector3(.047f,.075f,.058f),skin);
        MakeOn(headPivot.transform,"Nose Bridge",new Vector3(0,.005f,.205f),new Vector3(.045f,.105f,.055f),skin,PrimitiveType.Sphere);
        MakeOn(headPivot.transform,"Left Cheek",new Vector3(-.105f,-.045f,.155f),new Vector3(.075f,.07f,.045f),skin,PrimitiveType.Sphere);
        MakeOn(headPivot.transform,"Right Cheek",new Vector3(.105f,-.045f,.155f),new Vector3(.075f,.07f,.045f),skin,PrimitiveType.Sphere);
        MakeOn(headPivot.transform,"Mouth",new Vector3(0,-.105f,.195f),new Vector3(.075f,.014f,.012f),new Color(.19f,.065f,.06f),PrimitiveType.Capsule);
        MakeOn(headPivot.transform,"Hair Crown",new Vector3(0,.325f,-.035f),new Vector3(.36f,.13f,.32f),hair);
        MakeOn(headPivot.transform,"Hair Lock Left",new Vector3(-.16f,.20f,.10f),new Vector3(.13f,.23f,.16f),hair);
        MakeOn(headPivot.transform,"Hair Lock Right",new Vector3(.16f,.20f,.10f),new Vector3(.13f,.23f,.16f),hair);
        MakeOn(headPivot.transform,"Cheek Guard Left",new Vector3(-.16f,-.10f,.10f),new Vector3(.075f,.19f,.11f),armor);
        MakeOn(headPivot.transform,"Cheek Guard Right",new Vector3(.16f,-.10f,.10f),new Vector3(.075f,.19f,.11f),armor);
        Make("Collar Front",new Vector3(0,.72f,.20f),new Vector3(.42f,.12f,.16f),steel);
        Make("Collar Back",new Vector3(0,.72f,-.18f),new Vector3(.42f,.12f,.15f),leather);

        if(castiel){
            MakeHairStrand(headPivot.transform,"Castiel Long Ponytail Core",new Vector3(0,-.05f,-.28f),new Vector3(0,-.91f,-.58f),.115f);
            MakeHairStrand(headPivot.transform,"Castiel Ponytail Left Lock",new Vector3(-.07f,-.12f,-.30f),new Vector3(-.23f,-.76f,-.51f),.075f);
            MakeHairStrand(headPivot.transform,"Castiel Ponytail Right Lock",new Vector3(.07f,-.12f,-.30f),new Vector3(.19f,-.82f,-.55f),.072f);
            MakeHairStrand(headPivot.transform,"Castiel Side Hair Left",new Vector3(-.22f,.12f,.02f),new Vector3(-.31f,-.35f,.10f),.065f);
            MakeHairStrand(headPivot.transform,"Castiel Side Hair Right",new Vector3(.22f,.12f,.02f),new Vector3(.29f,-.26f,.12f),.06f);
            MakeHairStrand(headPivot.transform,"Castiel Crown Spike A",new Vector3(-.10f,.32f,-.02f),new Vector3(-.28f,.52f,-.08f),.075f);
            MakeHairStrand(headPivot.transform,"Castiel Crown Spike B",new Vector3(.02f,.34f,-.02f),new Vector3(.18f,.55f,-.07f),.07f);
            var castielFringeLeft=MakeOn(headPivot.transform,"Castiel Swept Fringe Left",new Vector3(-.12f,.145f,.17f),new Vector3(.12f,.23f,.12f),hair,PrimitiveType.Capsule);
            castielFringeLeft.transform.localRotation=Quaternion.Euler(0,0,-24f);
            var castielFringeRight=MakeOn(headPivot.transform,"Castiel Swept Fringe Right",new Vector3(.10f,.16f,.17f),new Vector3(.11f,.19f,.11f),hair,PrimitiveType.Capsule);
            castielFringeRight.transform.localRotation=Quaternion.Euler(0,0,18f);
            var castielCrownLock=MakeOn(headPivot.transform,"Castiel Crown Hair Lock",new Vector3(-.08f,.38f,-.035f),new Vector3(.10f,.20f,.12f),hair,PrimitiveType.Capsule);
            castielCrownLock.transform.localRotation=Quaternion.Euler(0,0,-28f);
            MakeOn(headPivot.transform,"Hair Tie",new Vector3(0,-.36f,-.38f),new Vector3(.16f,.075f,.15f),new Color(.16f,.035f,.035f));
            Make("Red Scarf",new Vector3(0,.69f,-.025f),new Vector3(.64f,.15f,.29f),cloth);
        }else{
            Make("Blue Scarf",new Vector3(0,.68f,-.025f),new Vector3(.60f,.14f,.26f),cloth);
            MakeHairStrand(headPivot.transform,"Kayan Side Hair Left",new Vector3(-.18f,.15f,.02f),new Vector3(-.27f,-.17f,.09f),.065f);
            MakeHairStrand(headPivot.transform,"Kayan Side Hair Right",new Vector3(.18f,.15f,.02f),new Vector3(.27f,-.12f,.10f),.06f);
            MakeHairStrand(headPivot.transform,"Kayan Fringe Center",new Vector3(-.03f,.30f,.12f),new Vector3(-.10f,.02f,.24f),.075f);
            MakeHairStrand(headPivot.transform,"Kayan Fringe Right",new Vector3(.08f,.30f,.12f),new Vector3(.18f,.04f,.22f),.07f);
            MakeHairStrand(headPivot.transform,"Kayan Fringe Left",new Vector3(-.12f,.27f,.10f),new Vector3(-.22f,.02f,.19f),.065f);
            MakeHairStrand(headPivot.transform,"Kayan Crown Spike",new Vector3(.02f,.34f,-.02f),new Vector3(.12f,.49f,-.06f),.065f);
        }

        // Fine armor trim, rivets and layered cloth edging.
        Make("Chest Plate Upper Trim",new Vector3(0,.665f,.255f),new Vector3(.46f,.035f,.035f),steel,PrimitiveType.Capsule);
        Make("Chest Plate Lower Trim",new Vector3(0,.205f,.255f),new Vector3(.40f,.028f,.03f),steel,PrimitiveType.Capsule);
        Make("Chest Crest Medallion",new Vector3(0,.47f,.315f),new Vector3(.12f,.16f,.035f),brotherAccent,PrimitiveType.Sphere);
        Make("Chest Rivet Left",new Vector3(-.205f,.48f,.292f),new Vector3(.045f,.045f,.025f),new Color(.62f,.57f,.43f));
        Make("Chest Rivet Right",new Vector3(.205f,.48f,.292f),new Vector3(.045f,.045f,.025f),new Color(.62f,.57f,.43f));
        Make("Belt Center Ornament",new Vector3(0,.075f,.282f),new Vector3(.075f,.075f,.035f),new Color(.68f,.52f,.30f));
        Make("Left Shoulder Rivet",new Vector3(-.43f,.69f,.13f),new Vector3(.055f,.055f,.04f),new Color(.62f,.57f,.43f));
        Make("Right Shoulder Rivet",new Vector3(.43f,.69f,.13f),new Vector3(.055f,.055f,.04f),new Color(.62f,.57f,.43f));
        Make("Coat Hem Left",new Vector3(-.20f,-.69f,-.19f),new Vector3(.22f,.035f,.025f),steel,PrimitiveType.Cube);
        Make("Coat Hem Right",new Vector3(.20f,-.69f,-.19f),new Vector3(.22f,.035f,.025f),steel,PrimitiveType.Cube);

        // Shoulder armor is parented to the articulated arm pivots so it follows
        // the upper arms during locomotion, guarding, dodging and sword attacks.
        Make("Left Chest Strap Buckle",new Vector3(-.19f,.52f,.286f),new Vector3(.11f,.10f,.035f),steel,PrimitiveType.Cube);
        var leftArmPivot=new GameObject("Left Arm Pivot");leftArmPivot.transform.SetParent(root,false);leftArmPivot.transform.localPosition=new Vector3(-.44f,.57f,0);
        MakeOn(leftArmPivot.transform,"Left shoulder armor",new Vector3(.01f,0,0),new Vector3(.31f,.29f,.34f),steel);
        MakeOn(leftArmPivot.transform,"Left Shoulder Crest",new Vector3(.01f,0,.18f),new Vector3(.17f,.16f,.055f),cloth);
        MakeOn(leftArmPivot.transform,"Left Pauldron Outer Plate",new Vector3(-.03f,.13f,.015f),new Vector3(.39f,.22f,.36f),armor,PrimitiveType.Sphere);
        MakeOn(leftArmPivot.transform,"Left Pauldron Raised Ridge",new Vector3(-.03f,.23f,.035f),new Vector3(.25f,.055f,.27f),steel,PrimitiveType.Sphere);
        MakeOn(leftArmPivot.transform,"Left Pauldron Edge Trim",new Vector3(-.03f,.195f,.02f),new Vector3(.29f,.035f,.28f),steel,PrimitiveType.Cube);
        MakeOn(leftArmPivot.transform,"Left Arm Leather Binding",new Vector3(0,-.27f,.02f),new Vector3(.22f,.065f,.23f),leather,PrimitiveType.Cube);
        MakeOn(leftArmPivot.transform,"Left Upper Arm",new Vector3(0,-.19f,0),new Vector3(.20f,.37f,.21f),armor,PrimitiveType.Capsule);
        MakeOn(leftArmPivot.transform,"Left Upper Arm Plate",new Vector3(-.015f,-.20f,.105f),new Vector3(.17f,.24f,.08f),steel);
        var leftElbow=new GameObject("Left Elbow Pivot");leftElbow.transform.SetParent(leftArmPivot.transform,false);leftElbow.transform.localPosition=new Vector3(-.025f,-.37f,.015f);
        MakeOn(leftElbow.transform,"Left Elbow Joint",Vector3.zero,new Vector3(.16f,.16f,.16f),leather);
        MakeOn(leftElbow.transform,"Left Forearm",new Vector3(0,-.15f,.01f),new Vector3(.17f,.30f,.18f),armor,PrimitiveType.Capsule);
        MakeOn(leftElbow.transform,"Left Forearm Guard",new Vector3(-.01f,-.15f,.105f),new Vector3(.19f,.22f,.08f),steel);
        MakeOn(leftElbow.transform,"Left Bracer Upper Strap",new Vector3(-.01f,-.065f,.025f),new Vector3(.19f,.045f,.20f),leather,PrimitiveType.Cube);
        MakeOn(leftElbow.transform,"Left Bracer Lower Strap",new Vector3(-.01f,-.245f,.025f),new Vector3(.19f,.04f,.20f),leather,PrimitiveType.Cube);
        MakeOn(leftElbow.transform,"Left Bracer Crest",new Vector3(-.01f,-.15f,.153f),new Vector3(.075f,.11f,.025f),brotherAccent,PrimitiveType.Cube);
        MakeOn(leftElbow.transform,"Left Glove",new Vector3(-.01f,-.32f,.055f),new Vector3(.16f,.14f,.16f),leather);
        MakeOn(leftElbow.transform,"Left Glove Knuckle Plate",new Vector3(-.01f,-.29f,.135f),new Vector3(.13f,.055f,.045f),steel,PrimitiveType.Cube);
        for(int finger=0;finger<4;finger++)
            MakeOn(leftElbow.transform,"Left Finger "+finger,new Vector3(-.07f+finger*.04f,-.43f,.09f),new Vector3(.032f,.12f,.035f),skin);
        MakeOn(leftElbow.transform,"Left Thumb",new Vector3(-.13f,-.34f,.085f),new Vector3(.045f,.09f,.045f),skin);

        var rightArmPivot=new GameObject("Right Arm Pivot");rightArmPivot.transform.SetParent(root,false);rightArmPivot.transform.localPosition=new Vector3(.44f,.57f,0);
        MakeOn(rightArmPivot.transform,"Right shoulder armor",new Vector3(-.01f,0,0),new Vector3(.31f,.29f,.34f),steel);
        MakeOn(rightArmPivot.transform,"Right Shoulder Crest",new Vector3(-.01f,0,.18f),new Vector3(.17f,.16f,.055f),cloth);
        MakeOn(rightArmPivot.transform,"Right Pauldron Outer Plate",new Vector3(.03f,.13f,.015f),new Vector3(.39f,.22f,.36f),armor,PrimitiveType.Sphere);
        MakeOn(rightArmPivot.transform,"Right Pauldron Raised Ridge",new Vector3(.03f,.23f,.035f),new Vector3(.25f,.055f,.27f),steel,PrimitiveType.Sphere);
        MakeOn(rightArmPivot.transform,"Right Pauldron Edge Trim",new Vector3(.03f,.195f,.02f),new Vector3(.29f,.035f,.28f),steel,PrimitiveType.Cube);
        MakeOn(rightArmPivot.transform,"Right Arm Leather Binding",new Vector3(0,-.27f,.02f),new Vector3(.22f,.065f,.23f),leather,PrimitiveType.Cube);
        MakeOn(rightArmPivot.transform,"Right Upper Arm",new Vector3(0,-.19f,0),new Vector3(.20f,.37f,.21f),armor,PrimitiveType.Capsule);
        MakeOn(rightArmPivot.transform,"Right Upper Arm Plate",new Vector3(.015f,-.20f,.105f),new Vector3(.17f,.24f,.08f),steel);
        var rightElbow=new GameObject("Right Elbow Pivot");rightElbow.transform.SetParent(rightArmPivot.transform,false);rightElbow.transform.localPosition=new Vector3(.025f,-.37f,.015f);
        MakeOn(rightElbow.transform,"Right Elbow Joint",Vector3.zero,new Vector3(.16f,.16f,.16f),leather);
        MakeOn(rightElbow.transform,"Right Forearm",new Vector3(0,-.15f,.01f),new Vector3(.17f,.30f,.18f),armor,PrimitiveType.Capsule);
        MakeOn(rightElbow.transform,"Right Forearm Guard",new Vector3(.01f,-.15f,.105f),new Vector3(.19f,.22f,.08f),steel);
        MakeOn(rightElbow.transform,"Right Bracer Upper Strap",new Vector3(.01f,-.065f,.025f),new Vector3(.19f,.045f,.20f),leather,PrimitiveType.Cube);
        MakeOn(rightElbow.transform,"Right Bracer Lower Strap",new Vector3(.01f,-.245f,.025f),new Vector3(.19f,.04f,.20f),leather,PrimitiveType.Cube);
        MakeOn(rightElbow.transform,"Right Bracer Crest",new Vector3(.01f,-.15f,.153f),new Vector3(.075f,.11f,.025f),brotherAccent,PrimitiveType.Cube);
        MakeOn(rightElbow.transform,"Right Glove",new Vector3(.01f,-.32f,.055f),new Vector3(.16f,.14f,.16f),leather);
        MakeOn(rightElbow.transform,"Right Glove Knuckle Plate",new Vector3(.01f,-.29f,.135f),new Vector3(.13f,.055f,.045f),steel,PrimitiveType.Cube);
        for(int finger=0;finger<4;finger++)
            MakeOn(rightElbow.transform,"Right Finger "+finger,new Vector3(-.025f+finger*.04f,-.43f,.09f),new Vector3(.032f,.12f,.035f),skin);
        MakeOn(rightElbow.transform,"Right Thumb",new Vector3(.13f,-.34f,.085f),new Vector3(.045f,.09f,.045f),skin);

        // Scarf tails and fitted legs with knee plates and boots.
        MakeClothRibbon(root,"Scarf Tail Left",new Vector3[]{new Vector3(-.25f,.70f,-.18f),new Vector3(-.35f,.43f,-.27f),new Vector3(-.46f,.12f,-.32f),new Vector3(-.58f,-.24f,-.34f),new Vector3(-.66f,-.53f,-.30f)},new float[]{.12f,.13f,.12f,.10f,.015f});
        MakeClothRibbon(root,"Scarf Tail Right",new Vector3[]{new Vector3(.20f,.70f,-.18f),new Vector3(.30f,.42f,-.28f),new Vector3(.40f,.10f,-.34f),new Vector3(.49f,-.25f,-.36f),new Vector3(.57f,castiel?-.62f:-.34f,-.31f)},new float[]{.12f,.14f,.12f,.10f,.012f});
        MakeClothRibbon(root,"Scarf Front Drape",new Vector3[]{new Vector3(-.26f,.76f,.18f),new Vector3(-.18f,.64f,.29f),new Vector3(.02f,.49f,.34f),new Vector3(.22f,.35f,.30f),new Vector3(.34f,.22f,.24f)},new float[]{.13f,.19f,.20f,.17f,.035f});
        // Rear coat panels, layered waist guards and boot hardware give the silhouette depth.
        Make("Back Coat Main",new Vector3(0,.10f,-.245f),new Vector3(.66f,.82f,.10f),cloth,PrimitiveType.Cube);
        Make("Back Coat Left Tail",new Vector3(-.20f,-.43f,-.255f),new Vector3(.22f,.55f,.09f),cloth,PrimitiveType.Cube);
        Make("Back Coat Right Tail",new Vector3(.20f,-.43f,-.255f),new Vector3(.22f,.55f,.09f),cloth,PrimitiveType.Cube);
        Make("Back Spine Armor",new Vector3(0,.35f,-.31f),new Vector3(.18f,.68f,.10f),steel,PrimitiveType.Cube);
        // Hip rings are attached to the thigh pivots so they move with each leg.
        // (The leg pivots are created immediately below; these details are added after both exist.)
        var rightLegPivot=new GameObject("Right Leg Pivot");rightLegPivot.transform.SetParent(root,false);rightLegPivot.transform.localPosition=new Vector3(.21f,-.02f,.02f);
        MakeOn(rightLegPivot.transform,"Right Upper Leg",new Vector3(0,-.24f,0),new Vector3(.20f,.48f,.22f),armor,PrimitiveType.Capsule);
        var rightKnee=new GameObject("Right Knee Pivot");rightKnee.transform.SetParent(rightLegPivot.transform,false);rightKnee.transform.localPosition=new Vector3(0,-.43f,0);
        MakeOn(rightKnee.transform,"Right Lower Leg",new Vector3(0,-.06f,.015f),new Vector3(.17f,.28f,.18f),armor,PrimitiveType.Capsule);
        MakeOn(rightKnee.transform,"Right Knee Guard",new Vector3(0,0,.10f),new Vector3(.21f,.16f,.10f),steel);
        MakeOn(rightKnee.transform,"Right Shin Plate",new Vector3(0,-.09f,.105f),new Vector3(.16f,.25f,.075f),steel,PrimitiveType.Cube);
        MakeOn(rightKnee.transform,"Right Boot",new Vector3(0,-.14f,.12f),new Vector3(.22f,.15f,.35f),armor,PrimitiveType.Cube);
        MakeOn(rightKnee.transform,"Right Boot Toe Cap",new Vector3(0,-.14f,.275f),new Vector3(.20f,.11f,.09f),steel,PrimitiveType.Cube);
        var leftLegPivot=new GameObject("Left Leg Pivot");leftLegPivot.transform.SetParent(root,false);leftLegPivot.transform.localPosition=new Vector3(-.21f,-.02f,.02f);
        MakeOn(leftLegPivot.transform,"Left Upper Leg",new Vector3(0,-.24f,0),new Vector3(.20f,.48f,.22f),armor,PrimitiveType.Capsule);
        var leftKnee=new GameObject("Left Knee Pivot");leftKnee.transform.SetParent(leftLegPivot.transform,false);leftKnee.transform.localPosition=new Vector3(0,-.43f,0);
        MakeOn(leftKnee.transform,"Left Lower Leg",new Vector3(0,-.06f,.015f),new Vector3(.17f,.28f,.18f),armor,PrimitiveType.Capsule);
        MakeOn(leftKnee.transform,"Left Knee Guard",new Vector3(0,0,.10f),new Vector3(.21f,.16f,.10f),steel);
        MakeOn(leftKnee.transform,"Left Shin Plate",new Vector3(0,-.09f,.105f),new Vector3(.16f,.25f,.075f),steel,PrimitiveType.Cube);
        MakeOn(leftKnee.transform,"Left Boot",new Vector3(0,-.14f,.12f),new Vector3(.22f,.15f,.35f),armor,PrimitiveType.Cube);
        MakeOn(leftKnee.transform,"Left Boot Toe Cap",new Vector3(0,-.14f,.275f),new Vector3(.20f,.11f,.09f),steel,PrimitiveType.Cube);
        // Armor trims stay attached to the moving thigh and shin bones.
        MakeOn(leftLegPivot.transform,"Left Thigh Guard",new Vector3(0,-.22f,.115f),new Vector3(.17f,.28f,.075f),steel,PrimitiveType.Cube);
        MakeOn(rightLegPivot.transform,"Right Thigh Guard",new Vector3(0,-.22f,.115f),new Vector3(.17f,.28f,.075f),steel,PrimitiveType.Cube);
        MakeOn(leftLegPivot.transform,"Left Thigh Crest",new Vector3(0,-.21f,.158f),new Vector3(.075f,.13f,.025f),cloth,PrimitiveType.Cube);
        MakeOn(rightLegPivot.transform,"Right Thigh Crest",new Vector3(0,-.21f,.158f),new Vector3(.075f,.13f,.025f),cloth,PrimitiveType.Cube);
        MakeOn(leftKnee.transform,"Left Boot Upper Strap",new Vector3(0,-.02f,.13f),new Vector3(.23f,.055f,.045f),leather,PrimitiveType.Cube);
        MakeOn(rightKnee.transform,"Right Boot Upper Strap",new Vector3(0,-.02f,.13f),new Vector3(.23f,.055f,.045f),leather,PrimitiveType.Cube);
        MakeOn(leftKnee.transform,"Left Boot Lower Strap",new Vector3(0,-.23f,.13f),new Vector3(.22f,.045f,.04f),leather,PrimitiveType.Cube);
        MakeOn(rightKnee.transform,"Right Boot Lower Strap",new Vector3(0,-.23f,.13f),new Vector3(.22f,.045f,.04f),leather,PrimitiveType.Cube);
        MakeOn(leftKnee.transform,"Left Boot Buckle",new Vector3(0,-.02f,.158f),new Vector3(.055f,.065f,.025f),steel,PrimitiveType.Cube);
        MakeOn(rightKnee.transform,"Right Boot Buckle",new Vector3(0,-.02f,.158f),new Vector3(.055f,.065f,.025f),steel,PrimitiveType.Cube);
        MakeOn(leftLegPivot.transform,"Left Waist Ring",new Vector3(-.16f,-.10f,.10f),new Vector3(.10f,.11f,.10f),steel,PrimitiveType.Cylinder);
        MakeOn(rightLegPivot.transform,"Right Waist Ring",new Vector3(.16f,-.10f,.10f),new Vector3(.10f,.11f,.10f),steel,PrimitiveType.Cylinder);
        MakeOn(leftLegPivot.transform,"Left Coat Side Panel",new Vector3(-.13f,-.36f,-.14f),new Vector3(.12f,.48f,.08f),cloth,PrimitiveType.Cube);
        MakeOn(rightLegPivot.transform,"Right Coat Side Panel",new Vector3(.13f,-.36f,-.14f),new Vector3(.12f,.48f,.08f),cloth,PrimitiveType.Cube);
        Make("Left Coat Hem Rivet",new Vector3(-.31f,-.67f,-.18f),new Vector3(.045f,.045f,.035f),steel);
        Make("Right Coat Hem Rivet",new Vector3(.31f,-.67f,-.18f),new Vector3(.045f,.045f,.035f),steel);
        // Narrow colored piping makes the coat panels readable against the dark armor.
        Color coatPiping=castiel?new Color(.34f,.035f,.045f):new Color(.055f,.19f,.38f);
        MakeOn(root.Find("Back Coat Left Tail"),"Left Coat Tail Piping",new Vector3(-.005f,0,.05f),new Vector3(.025f,.49f,.018f),coatPiping,PrimitiveType.Cube);
        MakeOn(root.Find("Back Coat Right Tail"),"Right Coat Tail Piping",new Vector3(.005f,0,.05f),new Vector3(.025f,.49f,.018f),coatPiping,PrimitiveType.Cube);
        Make("Tabard Left Stitch Edge",new Vector3(-.205f,-.19f,.278f),new Vector3(.018f,.24f,.018f),coatPiping,PrimitiveType.Cube);
        Make("Tabard Right Stitch Edge",new Vector3(.205f,-.19f,.278f),new Vector3(.018f,.24f,.018f),coatPiping,PrimitiveType.Cube);
        Make("Left Coat Shoulder Fastener",new Vector3(-.30f,.48f,-.305f),new Vector3(.055f,.055f,.035f),steel);
        Make("Right Coat Shoulder Fastener",new Vector3(.30f,.48f,-.305f),new Vector3(.055f,.055f,.035f),steel);
        MakeOn(leftKnee.transform,"Left Shin Plate Rivet",new Vector3(0,-.12f,.185f),new Vector3(.035f,.035f,.025f),new Color(.62f,.57f,.43f));
        MakeOn(rightKnee.transform,"Right Shin Plate Rivet",new Vector3(0,-.12f,.185f),new Vector3(.035f,.035f,.025f),new Color(.62f,.57f,.43f));

    }

    static GameObject CreateSword(Transform parent,string objectName,Vector3 localPosition,Quaternion localRotation,float scale)
    {
        var sword=new GameObject(objectName);
        sword.transform.SetParent(parent,false);
        sword.transform.localPosition=localPosition;
        sword.transform.localRotation=localRotation;
        sword.transform.localScale=Vector3.one*scale;

        var bladeMesh=new Mesh();
        bladeMesh.name=objectName+" Blade Mesh";
        bladeMesh.vertices=new Vector3[] {
            new Vector3(-.12f,-.022f,0),new Vector3(0,-.035f,0),
            new Vector3(.12f,-.022f,0),new Vector3(0,.035f,0),
            new Vector3(-.075f,-.016f,1.02f),new Vector3(0,-.024f,1.02f),
            new Vector3(.075f,-.016f,1.02f),new Vector3(0,.024f,1.02f),
            new Vector3(0,0,1.28f)
        };
        bladeMesh.triangles=new int[] {
            0,1,5,0,5,4, 1,2,6,1,6,5, 2,3,7,2,7,6, 3,0,4,3,4,7,
            4,5,8,5,6,8,6,7,8,7,4,8,
            0,3,2,0,2,1
        };
        bladeMesh.RecalculateNormals();
        var filter=sword.AddComponent<MeshFilter>();
        filter.sharedMesh=bladeMesh;
        var renderer=sword.AddComponent<MeshRenderer>();
        bool kayanSword=objectName.IndexOf("Kayan",System.StringComparison.OrdinalIgnoreCase)>=0;
        var bladeMaterial=new Material(Shader.Find("Standard"));
        bladeMaterial.color=kayanSword?new Color(.43f,.59f,.72f):new Color(.68f,.64f,.57f);
        bladeMaterial.SetFloat("_Metallic",.82f);
        bladeMaterial.SetFloat("_Glossiness",.78f);
        renderer.sharedMaterial=bladeMaterial;

        var guard=GameObject.CreatePrimitive(PrimitiveType.Cube);
        guard.name="Iron Crossguard";
        guard.transform.SetParent(sword.transform,false);
        guard.transform.localPosition=new Vector3(0,0,.045f);
        guard.transform.localScale=new Vector3(.56f,.075f,.13f);
        guard.transform.localRotation=Quaternion.Euler(0,0,-4f);
        SetOwnedMaterialColor(guard.GetComponent<Renderer>(),kayanSword?new Color(.12f,.22f,.34f):new Color(.24f,.20f,.17f));
        Object.DestroyImmediate(guard.GetComponent<Collider>());

        var swordGem=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        swordGem.name=kayanSword?"Blue Oath Gem":"Crimson Oath Gem";
        swordGem.transform.SetParent(sword.transform,false);
        swordGem.transform.localPosition=new Vector3(0,.047f,.045f);
        swordGem.transform.localScale=new Vector3(.105f,.045f,.09f);
        SetOwnedMaterialColor(swordGem.GetComponent<Renderer>(),kayanSword?new Color(.12f,.62f,.95f):new Color(.72f,.12f,.10f));
        Object.DestroyImmediate(swordGem.GetComponent<Collider>());

        var grip=GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        grip.name="Leather Sword Grip";
        grip.transform.SetParent(sword.transform,false);
        grip.transform.localPosition=new Vector3(0,0,-.17f);
        grip.transform.localRotation=Quaternion.Euler(90,0,0);
        grip.transform.localScale=new Vector3(.052f,.13f,.052f);
        SetOwnedMaterialColor(grip.GetComponent<Renderer>(),new Color(.12f,.075f,.05f));
        Object.DestroyImmediate(grip.GetComponent<Collider>());

        var pommel=GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pommel.name="Iron Pommel";
        pommel.transform.SetParent(sword.transform,false);
        pommel.transform.localPosition=new Vector3(0,0,-.31f);
        pommel.transform.localScale=new Vector3(.13f,.13f,.13f);
        SetOwnedMaterialColor(pommel.GetComponent<Renderer>(),new Color(.31f,.33f,.37f));
        Object.DestroyImmediate(pommel.GetComponent<Collider>());

        // A restrained central fuller and wrapped grip make the blade read as forged steel.
        var fuller=GameObject.CreatePrimitive(PrimitiveType.Cube);
        fuller.name="Blade Central Fuller";
        fuller.transform.SetParent(sword.transform,false);
        fuller.transform.localPosition=new Vector3(0,.027f,.63f);
        fuller.transform.localScale=new Vector3(.018f,.009f,.88f);
        SetOwnedMaterialColor(fuller.GetComponent<Renderer>(),new Color(.30f,.34f,.40f));
        Object.DestroyImmediate(fuller.GetComponent<Collider>());
        for(int wrap=0;wrap<4;wrap++)
        {
            var gripWrap=GameObject.CreatePrimitive(PrimitiveType.Cube);
            gripWrap.name="Leather Grip Wrap "+wrap;
            gripWrap.transform.SetParent(sword.transform,false);
            gripWrap.transform.localPosition=new Vector3(0,0,-.095f-wrap*.052f);
            gripWrap.transform.localScale=new Vector3(.075f,.075f,.018f);
            gripWrap.transform.localRotation=Quaternion.Euler(0,0,wrap%2==0?8f:-8f);
            SetOwnedMaterialColor(gripWrap.GetComponent<Renderer>(),new Color(.20f,.12f,.075f));
            Object.DestroyImmediate(gripWrap.GetComponent<Collider>());
        }
        for(int side=-1;side<=1;side+=2)
        {
            var guardTip=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            guardTip.name=side<0?"Left Guard End":"Right Guard End";
            guardTip.transform.SetParent(sword.transform,false);
            guardTip.transform.localPosition=new Vector3(side*.27f,0,.045f);
            guardTip.transform.localScale=new Vector3(.105f,.09f,.11f);
            SetOwnedMaterialColor(guardTip.GetComponent<Renderer>(),new Color(.34f,.37f,.42f));
            Object.DestroyImmediate(guardTip.GetComponent<Collider>());
        }

        var trailAnchor=new GameObject("Blade Trail Anchor");
        trailAnchor.transform.SetParent(sword.transform,false);
        trailAnchor.transform.localPosition=new Vector3(0,0,1.12f);
        var trail=trailAnchor.AddComponent<TrailRenderer>();
        trail.time=.14f;
        trail.startWidth=.075f;
        trail.endWidth=.005f;
        Color trailColor=kayanSword?new Color(.28f,.68f,1f):new Color(1f,.48f,.34f);
        trail.startColor=new Color(trailColor.r,trailColor.g,trailColor.b,.72f);
        trail.endColor=new Color(trailColor.r,trailColor.g,trailColor.b,0f);
        Shader trailShader=Shader.Find("Sprites/Default");
        if(trailShader)trail.sharedMaterial=new Material(trailShader);
        trail.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        trail.receiveShadows=false;
        return sword;
    }

    static void AttachSwordToHand(GameObject sword,Transform hand,float scale)
    {
        if(!sword||!hand)return;
        sword.transform.SetParent(hand,false);
        // The blade mesh is authored along local +Z. Rotate it upright so the
        // grip sits in the palm and the blade rises above the crossguard.
        sword.transform.localPosition=new Vector3(0,-.32f,.13f);
        sword.transform.localRotation=Quaternion.Euler(-90f,0f,0f);
        sword.transform.localScale=Vector3.one*scale;
    }

    static GameObject MenuProp(Transform parent,string name,PrimitiveType type,Vector3 position,Vector3 scale,Color color)
    {
        var obj=GameObject.CreatePrimitive(type);
        obj.name=name;
        obj.transform.SetParent(parent,false);
        obj.transform.localPosition=position;
        obj.transform.localScale=scale;
        var renderer=obj.GetComponent<Renderer>();
        if(renderer)
        {
            var material=new Material(Shader.Find("Standard"));
            material.color=color;
            material.SetFloat("_Glossiness",.12f);
            renderer.sharedMaterial=material;
        }
        var collider=obj.GetComponent<Collider>();
        if(collider)Object.DestroyImmediate(collider);
        return obj;
    }


    static void ConfigureAndroidPlayerSettings()
    {
        PlayerSettings.productName="DEAD INSIDE";
        PlayerSettings.bundleVersion="0.1.0";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.deadinside.stageone");
        PlayerSettings.Android.bundleVersionCode=1;
        PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.startInFullscreen=true;
        PlayerSettings.Android.optimizedFramePacing=true;
        PlayerSettings.Android.androidIsGame=true;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64|AndroidArchitecture.ARMv7;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait=false;
        PlayerSettings.allowedAutorotateToLandscapeLeft=true;
        PlayerSettings.allowedAutorotateToLandscapeRight=true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        PlayerSettings.colorSpace=ColorSpace.Gamma;
        PlayerSettings.stripEngineCode=true;
        PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android,ManagedStrippingLevel.Low);
    }

    static void CreateMainMenu(){

        var menu=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("MAIN MENU").AddComponent<DIMainMenu>();
        new GameObject("DISPLAY SETTINGS").AddComponent<DIAndroidDisplay>();
        new GameObject("ANDROID NARRATOR").AddComponent<DIAndroidNarrator>();
        new GameObject("MENU AMBIENT AUDIO").AddComponent<DISoundManager>();

        var backdrop=new GameObject("RUINED VILLAGE MENU BACKDROP");
        Color stone=new Color(.105f,.115f,.14f),wood=new Color(.075f,.052f,.04f);
        MenuProp(backdrop.transform,"Dark Ground",PrimitiveType.Cube,new Vector3(0,-1.1f,15),new Vector3(42,.8f,44),new Color(.055f,.065f,.08f));
        for(int side=-1;side<=1;side+=2)
        {
            float x=side*8f,z=17f+(side>0?3f:0f);
            MenuProp(backdrop.transform,"Ruined House Wall",PrimitiveType.Cube,new Vector3(x,1.2f,z),new Vector3(5.4f,4.6f,.5f),stone);
            MenuProp(backdrop.transform,"Broken Side Wall",PrimitiveType.Cube,new Vector3(x+side*2.45f,.7f,z-1.6f),new Vector3(.45f,3.2f,4.2f),stone);
            var beam=MenuProp(backdrop.transform,"Collapsed Roof Beam",PrimitiveType.Cube,new Vector3(x-side*.5f,3.7f,z-.5f),new Vector3(6f,.22f,.28f),wood);
            beam.transform.localRotation=Quaternion.Euler(0,0,side*13f);
            MenuProp(backdrop.transform,"Dark Window",PrimitiveType.Cube,new Vector3(x,1.9f,z-.27f),new Vector3(1.1f,1.4f,.06f),new Color(.018f,.022f,.032f));
        }
        var tree=MenuProp(backdrop.transform,"Old Dead Tree Trunk",PrimitiveType.Cylinder,new Vector3(-3.8f,2.4f,12f),new Vector3(.34f,2.5f,.34f),wood);
        tree.transform.localRotation=Quaternion.Euler(0,0,-8f);
        var branchA=MenuProp(backdrop.transform,"Dead Tree Branch A",PrimitiveType.Cube,new Vector3(-4.8f,4.1f,12f),new Vector3(2.5f,.18f,.2f),wood);
        branchA.transform.localRotation=Quaternion.Euler(0,0,-32f);
        var branchB=MenuProp(backdrop.transform,"Dead Tree Branch B",PrimitiveType.Cube,new Vector3(-2.8f,4.5f,12.2f),new Vector3(2.2f,.16f,.18f),wood);
        branchB.transform.localRotation=Quaternion.Euler(0,0,27f);
        var moon=MenuProp(backdrop.transform,"Pale Moon",PrimitiveType.Sphere,new Vector3(1.5f,8.2f,26f),new Vector3(4.5f,4.5f,.35f),new Color(.58f,.65f,.78f));
        var moonRenderer=moon.GetComponent<Renderer>();
        if(moonRenderer && moonRenderer.sharedMaterial.HasProperty("_EmissionColor"))
        {
            moonRenderer.sharedMaterial.EnableKeyword("_EMISSION");
            moonRenderer.sharedMaterial.SetColor("_EmissionColor",new Color(.34f,.42f,.62f)*.7f);
        }
        for(int i=0;i<5;i++)
        {
            float x=-12f+i*6f;
            var rubble=MenuProp(backdrop.transform,"Silhouette Rubble",PrimitiveType.Cube,new Vector3(x,-.45f,8f+(i%2)*2f),new Vector3(2.2f,.55f,1.4f),new Color(.09f,.095f,.11f));
            rubble.transform.localRotation=Quaternion.Euler(0,i*17f,(i%2==0)?8f:-7f);
        }

        // Present the two brothers in the title scene using the same locked
        // color language and procedural character parts as Stage One.
        var castielPreview=new GameObject("MENU PREVIEW - CASTIEL");
        castielPreview.transform.SetParent(backdrop.transform,false);
        castielPreview.transform.position=new Vector3(-1.35f,.05f,5.1f);
        castielPreview.transform.rotation=Quaternion.Euler(0,180f,0);
        AddHumanDetails(castielPreview.transform,true);
        var castielPreviewSword=CreateSword(castielPreview.transform,"Castiel - Iron Greatsword",Vector3.zero,Quaternion.identity,1f);
        var castielPreviewHand=castielPreview.transform.Find("Right Arm Pivot/Right Elbow Pivot");
        AttachSwordToHand(castielPreviewSword,castielPreviewHand,1f);
        castielPreview.AddComponent<DIProceduralAnimation>();

        var kayanPreview=new GameObject("MENU PREVIEW - KAYAN");
        kayanPreview.transform.SetParent(backdrop.transform,false);
        kayanPreview.transform.position=new Vector3(1.45f,.05f,5.65f);
        kayanPreview.transform.rotation=Quaternion.Euler(0,180f,0);
        kayanPreview.transform.localScale=Vector3.one*.88f;
        AddHumanDetails(kayanPreview.transform,false);
        var kayanPreviewSword=CreateSword(kayanPreview.transform,"Kayan - Fallen Sword",Vector3.zero,Quaternion.identity,.84f);
        var kayanPreviewHand=kayanPreview.transform.Find("Right Arm Pivot/Right Elbow Pivot");
        AttachSwordToHand(kayanPreviewSword,kayanPreviewHand,.84f);
        kayanPreview.AddComponent<DIProceduralAnimation>();

        var moonlight=new GameObject("MENU MOONLIGHT");
        var light=moonlight.AddComponent<Light>();
        light.type=LightType.Directional;
        light.intensity=.78f;
        light.color=new Color(.58f,.67f,.91f);
        light.shadows=LightShadows.Soft;
        light.shadowStrength=.68f;
        moonlight.transform.rotation=Quaternion.Euler(36f,-28f,0f);

        // Soft local rim lights separate the brothers from the dark village
        // backdrop while avoiding expensive real-time shadow maps in the menu.
        var warmRim=new GameObject("MENU WARM RIM LIGHT");
        var warmLight=warmRim.AddComponent<Light>();
        warmLight.type=LightType.Point;
        warmLight.color=new Color(1f,.48f,.25f);
        warmLight.intensity=.85f;
        warmLight.range=12f;
        warmLight.shadows=LightShadows.None;
        warmRim.transform.position=new Vector3(-4f,3.2f,3.4f);

        var coldFill=new GameObject("MENU COLD FILL LIGHT");
        var coldLight=coldFill.AddComponent<Light>();
        coldLight.type=LightType.Point;
        coldLight.color=new Color(.42f,.58f,1f);
        coldLight.intensity=.7f;
        coldLight.range=13f;
        coldLight.shadows=LightShadows.None;
        coldFill.transform.position=new Vector3(4f,3.6f,7f);

        RenderSettings.ambientLight=new Color(.12f,.13f,.18f);
        RenderSettings.fog=true;
        RenderSettings.fogColor=new Color(.035f,.045f,.07f);
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogStartDistance=16f;
        RenderSettings.fogEndDistance=42f;

        var cam=new GameObject("MENU CAMERA");
        cam.tag="MainCamera";
        cam.transform.position=new Vector3(0,2.2f,-8.5f);
        cam.transform.rotation=Quaternion.Euler(4f,0f,0f);
        var menuCamera=cam.AddComponent<Camera>();
        menuCamera.fieldOfView=54f;
        menuCamera.farClipPlane=100f;
        cam.AddComponent<AudioListener>();
        EditorSceneManager.SaveScene(menu,"Assets/Scenes/MainMenu.unity");
    }

    [MenuItem("DEAD INSIDE/CREATE ORIGINAL STAGE ONE")]
    public static void Create(){
        ConfigureAndroidPlayerSettings();
        if(!Directory.Exists("Assets/Scenes"))Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var manager=new GameObject("GAME SYSTEMS");manager.AddComponent<DIGameManager>();manager.AddComponent<DIHUD>();manager.AddComponent<DIBossBar>();manager.AddComponent<DIProgression>();manager.AddComponent<DIAndroidDisplay>();manager.AddComponent<DISoundManager>();
        var world=new GameObject("THE FORGOTTEN VILLAGE");world.AddComponent<DIVillageBuilder>();world.AddComponent<DIAtmosphere>();
        var player=GameObject.CreatePrimitive(PrimitiveType.Capsule);player.name="CASTIEL - PLAYER (TALLER / BROADER)";player.transform.position=new Vector3(0,.73f,0);player.transform.localScale=new Vector3(1.16f,1.22f,1.16f);
        SetOwnedMaterialColor(player.GetComponent<Renderer>(),new Color(.105f,.12f,.16f));Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        var cc=player.AddComponent<CharacterController>();cc.height=2.05f;cc.radius=.42f;cc.center=new Vector3(0,.36f,0);cc.stepOffset=.35f;cc.slopeLimit=48;
        player.AddComponent<DIHealth>();player.AddComponent<DIPlayer>();
        AddHumanDetails(player.transform,true);player.GetComponent<Renderer>().enabled=false;player.AddComponent<DIProceduralAnimation>();
        // Simple readable sword silhouette; replaceable by a rigged model later.
        var sword=CreateSword(player.transform,"Castiel - Iron Greatsword",Vector3.zero,Quaternion.identity,1f);
        var castielHand=player.transform.Find("Right Arm Pivot/Right Elbow Pivot");
        AttachSwordToHand(sword,castielHand,1f);
        var companion=GameObject.CreatePrimitive(PrimitiveType.Capsule);companion.name="KAYAN - COMPANION (SHORTER / SLIMMER)";companion.transform.position=new Vector3(-2,.58f,-2);companion.transform.localScale=new Vector3(.86f,.88f,.86f);SetOwnedMaterialColor(companion.GetComponent<Renderer>(),new Color(.18f,.23f,.31f));Object.DestroyImmediate(companion.GetComponent<CapsuleCollider>());var kayanController=companion.AddComponent<CharacterController>();kayanController.height=2.0f;kayanController.radius=.32f;kayanController.center=new Vector3(0,.34f,0);kayanController.stepOffset=.3f;kayanController.slopeLimit=45;companion.AddComponent<DIHealth>();companion.AddComponent<DIAICompanion>();AddHumanDetails(companion.transform,false);companion.GetComponent<Renderer>().enabled=false;companion.AddComponent<DIProceduralAnimation>();
        var kayanSword=CreateSword(companion.transform,"Kayan - Fallen Sword",Vector3.zero,Quaternion.identity,.84f);
        var kayanHand=companion.transform.Find("Right Arm Pivot/Right Elbow Pivot");
        AttachSwordToHand(kayanSword,kayanHand,.84f);
        var cam=new GameObject("MAIN CAMERA");cam.tag="MainCamera";cam.transform.position=new Vector3(0,5,-7);var camera=cam.AddComponent<Camera>();camera.fieldOfView=62;camera.nearClipPlane=.1f;camera.farClipPlane=320;cam.AddComponent<AudioListener>();var follow=cam.AddComponent<DICameraFollow>();follow.target=player.transform;
        var moon=new GameObject("COLD MOONLIGHT");var light=moon.AddComponent<Light>();light.type=LightType.Directional;light.intensity=.72f;light.color=new Color(.55f,.62f,.85f);moon.transform.rotation=Quaternion.Euler(45,-35,0);
        var gm=manager.GetComponent<DIGameManager>();gm.player=player.GetComponent<DIPlayer>();gm.companionHealth=companion.GetComponent<DIHealth>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/StageOne.unity");
        CreateMainMenu();
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[] {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/StageOne.unity", true)
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        if (!suppressBuildDialog) EditorUtility.DisplayDialog("DEAD INSIDE","Main Menu and Stage One scenes created. Open Assets/Scenes/MainMenu.unity to test the menu.","OK");
    }
}
