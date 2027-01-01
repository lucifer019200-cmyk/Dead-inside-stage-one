using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour {
    class Actor { public Transform t; public float hp, max, cool, hurt; public bool boss; }
    Actor hero, kayan; readonly List<Actor> foes = new List<Actor>();
    readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
    readonly Dictionary<string, Quaternion> rest = new Dictionary<string, Quaternion>();
    Transform pivot, cam; Vector2 stick, origin; int stickId = -1; float swing, walk, dodge; int potions = 3; Material baseMat;

    Transform Box(PrimitiveType type, Vector3 p, Vector3 s, Color c, Transform parent = null) {
        var g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false); g.transform.localPosition = p; g.transform.localScale = s;
        var m = new Material(baseMat); m.color = c; g.GetComponent<Renderer>().material = m;
        return g.transform;
    }

    Actor Make(string name, Vector3 p, float hp, Color c, float size) {
        var root = new GameObject(name).transform; root.position = p;
        Box(PrimitiveType.Capsule, new Vector3(0, size, 0), new Vector3(.6f, 1, .6f) * size, c, root);
        Box(PrimitiveType.Cube, new Vector3(.4f, 1, .4f) * size, new Vector3(.08f, .08f, 1) * size, Color.gray, root);
        return new Actor { t = root, hp = hp, max = hp };
    }

    void Start() {
        Application.targetFrameRate = 30;
        baseMat = Resources.Load<Material>("Base");
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(.08f, .09f, .16f);
        RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 12; RenderSettings.fogEndDistance = 45;
        RenderSettings.ambientLight = new Color(.35f, .37f, .5f);
        var sun = new GameObject("moon").AddComponent<Light>(); sun.type = LightType.Directional;
        sun.color = new Color(.75f, .8f, 1); sun.intensity = 1.1f; sun.transform.rotation = Quaternion.Euler(45, -30, 0); sun.shadows = LightShadows.Hard;
        cam = Camera.main.transform; Camera.main.backgroundColor = RenderSettings.fogColor; Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Box(PrimitiveType.Cube, new Vector3(0, -.5f, 30), new Vector3(30, 1, 90), new Color(.16f, .14f, .12f));
        for (int i = 0; i < 9; i++) foreach (int s in new[] { -1, 1 }) {
            float h = 3 + (i * 7 + s + 5) % 3;
            var house = Box(PrimitiveType.Cube, new Vector3(s * 10, h / 2, i * 8), new Vector3(4, h, 5), new Color(.22f, .2f, .22f));
            Box(PrimitiveType.Cube, new Vector3(-s * .52f, -.25f, 0), new Vector3(.05f, .4f, .25f), new Color(.05f, .03f, .02f), house);
            Box(PrimitiveType.Cube, new Vector3(s * 10, h + .3f, i * 8), new Vector3(3, 1.4f, 5.2f), new Color(.12f, .07f, .07f)).rotation = Quaternion.Euler(0, 0, s * 25);
        }
        hero = new Actor { t = new GameObject("Castiel").transform, hp = 200, max = 200 };
        pivot = new GameObject("pivot").transform; pivot.SetParent(hero.t, false);
        var model = Instantiate(Resources.Load<GameObject>("Castiel"), pivot, false);
        var rends = model.GetComponentsInChildren<Renderer>();
        var skin = new Material(baseMat); skin.mainTexture = Resources.Load<Texture2D>("castiel_tex");
        foreach (var r in rends) r.material = skin;
        var b = rends[0].bounds; float k = 1.85f / b.size.y; model.transform.localScale *= k;
        foreach (var t in model.GetComponentsInChildren<Transform>()) { bones[t.name] = t; rest[t.name] = t.localRotation; }
        var sword = Box(PrimitiveType.Cube, Vector3.zero, Vector3.one, new Color(.75f, .78f, .85f));
        sword.name = "sword"; sword.localScale = new Vector3(.09f, .03f, 1.2f); bones["sword"] = sword;
        kayan = Make("Kayan", new Vector3(1.5f, 0, -1), 120, new Color(.1f, .2f, .7f), .8f);
        for (int i = 0; i < 5; i++) foes.Add(Make("Hollow", new Vector3((i % 3 - 1) * 3, 0, 10 + i * 8), 60, new Color(.3f, .35f, .25f), .9f));
        var boss = Make("Fallen Knight", new Vector3(0, 0, 58), 400, new Color(.25f, .05f, .05f), 1.5f); boss.boss = true; foes.Add(boss);
    }

    Rect Btn(int i) { float s = Screen.height * .17f; float[] x = { 1.3f, 2.5f, 1.3f, 2.5f }, y = { 1.3f, 1.2f, 2.5f, 2.4f }; return new Rect(Screen.width - x[i] * s, y[i] * s - s, s, s); }
    string[] names = { "SWORD", "HEAVY", "STOMP", "DODGE" };

    void Act(int i) {
        if (hero.hp <= 0) return;
        if (i == 3) { dodge = .3f; return; }
        if (hero.cool > 0) return;
        hero.cool = i == 0 ? .45f : 1.2f; swing = .35f;
        float dmg = i == 0 ? 22 : i == 1 ? 45 : 30, range = i == 2 ? 3.5f : 2.4f;
        foreach (var f in foes) {
            var d = f.t.position - hero.t.position;
            if (f.hp > 0 && d.magnitude < range && (i == 2 || Vector3.Angle(hero.t.forward, d) < 80)) { f.hp -= dmg; f.t.position += d.normalized * (f.boss ? .1f : .5f); }
        }
    }

    void Press(Vector2 p, int id) {
        var g = new Vector2(p.x, Screen.height - p.y);
        for (int i = 0; i < 4; i++) if (Btn(i).Contains(g)) { Act(i); return; }
        if (p.x < Screen.width * .45f) { stickId = id; origin = p; }
    }

    void Update() {
        float dt = Time.deltaTime;
        foreach (var t in Input.touches) {
            if (t.phase == TouchPhase.Began) Press(t.position, t.fingerId);
            if (t.fingerId == stickId) stick = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled ? Vector2.zero : Vector2.ClampMagnitude((t.position - origin) / (Screen.height * .12f), 1);
        }
        if (Application.isEditor) { stick = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")); if (Input.GetKeyDown(KeyCode.Space)) Act(0); }
        hero.cool -= dt; swing -= dt; dodge -= dt;
        var move = hero.hp > 0 ? new Vector3(stick.x, 0, stick.y) : Vector3.zero;
        if (move.sqrMagnitude > .01f) hero.t.rotation = Quaternion.Slerp(hero.t.rotation, Quaternion.LookRotation(move), 12 * dt);
        var pos = hero.t.position + move * 5 * dt + (dodge > 0 ? hero.t.forward * 10 * dt : Vector3.zero);
        pos.x = Mathf.Clamp(pos.x, -7, 7); pos.z = Mathf.Clamp(pos.z, -3, 66); hero.t.position = pos;
        if (kayan.hp > 0) Ally(dt);
        foreach (var f in foes) {
            if (f.hp <= 0) { f.t.gameObject.SetActive(false); continue; }
            var target = kayan.hp > 0 && Vector3.Distance(f.t.position, kayan.t.position) < Vector3.Distance(f.t.position, hero.t.position) ? kayan : hero;
            var d = target.t.position - f.t.position; f.cool -= dt;
            if (d.magnitude > 14 || target.hp <= 0) continue;
            f.t.rotation = Quaternion.LookRotation(new Vector3(d.x, 0, d.z));
            if (d.magnitude > 1.8f) f.t.position += d.normalized * (f.boss ? 2.4f : 2) * dt;
            else if (f.cool <= 0) { f.cool = f.boss ? 1.6f : 1.4f; if (target != hero || dodge <= 0) target.hp -= f.boss ? 28 : 10; }
        }
    }

    void Ally(float dt) {
        Actor near = null; float best = 6;
        foreach (var f in foes) { float d = Vector3.Distance(f.t.position, kayan.t.position); if (f.hp > 0 && d < best) { best = d; near = f; } }
        var goal = near != null ? near.t.position : hero.t.position - hero.t.forward * 1.5f + hero.t.right * 1.2f;
        var to = goal - kayan.t.position; kayan.cool -= dt;
        if (to.magnitude > (near != null ? 1.6f : .3f)) { kayan.t.position += to.normalized * 4.5f * dt; kayan.t.rotation = Quaternion.LookRotation(to); }
        else if (near != null && kayan.cool <= 0) { kayan.cool = .9f; near.hp -= 10; }
    }

    void Turn(string n, float x, float z = 0) { Transform t; if (!bones.TryGetValue(n, out t)) return; t.Rotate(pivot.right, x, Space.World); if (z != 0) t.Rotate(pivot.forward, z, Space.World); }

    void LateUpdate() {
        foreach (var r in rest) bones[r.Key].localRotation = r.Value;
        float speed = hero.hp > 0 ? stick.magnitude : 0; walk += Time.deltaTime * 10 * speed;
        float s = Mathf.Sin(walk) * speed, attack = swing > 0 ? Mathf.Sin((.35f - swing) / .35f * Mathf.PI) : 0;
        Turn("spine", speed * 8 + Mathf.Sin(Time.time * 2) + attack * 12);
        foreach (var side in new[] { "L", "R" }) {
            if (!bones.ContainsKey("arm" + side)) continue;
            float sx = Mathf.Sign(pivot.InverseTransformPoint(bones["arm" + side].position).x), p = side == "L" ? 1 : -1;
            Turn("arm" + side, -s * p * 30 - (sx > 0 ? attack * 100 : 0), -sx * 18);
            Turn("fore" + side, -15 - speed * 20);
            Turn("leg" + side, s * p * 35);
            Turn("shin" + side, Mathf.Max(0, -Mathf.Cos(walk) * p) * speed * 50);
        }
        pivot.localRotation = Quaternion.Euler(hero.hp > 0 ? 0 : -85, 0, 0);
        Transform hand;
        if (bones.TryGetValue("foreR", out hand)) bones["sword"].position = hand.position + hero.t.forward * .55f + Vector3.down * (.25f - attack * .5f);
        bones["sword"].rotation = hero.t.rotation * Quaternion.Euler(25 - attack * 70, -attack * 60, 0);
        cam.position = Vector3.Lerp(cam.position, hero.t.position + new Vector3(0, 3.2f, -5), 6 * Time.deltaTime);
        cam.LookAt(hero.t.position + new Vector3(0, 1.3f, 2));
    }

    void Bar(float x, float y, float w, Actor a, string label, Color c) {
        GUI.color = Color.black; GUI.DrawTexture(new Rect(x, y, w, 24), Texture2D.whiteTexture);
        GUI.color = c; GUI.DrawTexture(new Rect(x, y, w * Mathf.Clamp01(a.hp / a.max), 24), Texture2D.whiteTexture);
        GUI.color = Color.white; GUI.Label(new Rect(x + 6, y, w, 30), label);
    }

    void OnGUI() {
        GUI.skin.label.fontSize = GUI.skin.button.fontSize = Screen.height / 36;
        float w = Screen.width * .3f;
        Bar(20, 20, w, hero, "Castiel", new Color(.7f, .1f, .15f)); Bar(20, 50, w * .7f, kayan, "Kayan", new Color(.15f, .3f, .8f));
        var boss = foes[foes.Count - 1];
        if (boss.hp > 0 && boss.t.position.z - hero.t.position.z < 14) Bar(Screen.width * .3f, 90, Screen.width * .4f, boss, "The Fallen Knight", new Color(.6f, .3f, .1f));
        for (int i = 0; i < 4; i++) GUI.Box(Btn(i), "\n" + names[i]);
        if (potions > 0 && hero.hp > 0 && GUI.Button(new Rect(20, 85, w * .5f, 50), "Potion x" + potions)) { potions--; hero.hp = Mathf.Min(hero.max, hero.hp + 80); }
        if ((hero.hp <= 0 || boss.hp <= 0) && GUI.Button(new Rect(Screen.width * .35f, Screen.height * .4f, Screen.width * .3f, 90), hero.hp <= 0 ? "Respawn" : "Victory! Play again"))
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
