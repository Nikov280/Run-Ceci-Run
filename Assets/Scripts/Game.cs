using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour {
    enum S { Menu, Help, Options, Play, Exit, Pause, Done, Over }
    class Item { public string n; public float x, y; public bool off; }
    S state = S.Menu;
    Dictionary<string, Texture2D> tex = new Dictionary<string, Texture2D>();
    List<Item> deco = new List<Item>(), solid = new List<Item>(), loot = new List<Item>();
    int level, lives = 3, treats, fish, hits; float x, y, vy, jx, jy, inv, t;
    bool left, right, jump, ground, flip, tLeft, tRight;
    const float Floor = 200.5f, P = 495f / 1440;
    static readonly string[] Names = { "SITTING ROOM", "KITCHEN", "BEDROOM" };

    AudioSource music, sfx; float exitT, doneAt, hurtAt = -9, popAt = -9, popX, popY, startAt; string pop;
    void Sfx(string n) { sfx.PlayOneShot(Resources.Load<AudioClip>(n)); }
    void Start() {
        if (!FindObjectOfType<AudioListener>()) gameObject.AddComponent<AudioListener>();
        sfx = gameObject.AddComponent<AudioSource>(); music = gameObject.AddComponent<AudioSource>();
        music.clip = Resources.Load<AudioClip>("music"); music.loop = true; music.volume = .4f; music.Play();
    }

    [RuntimeInitializeOnLoadMethod]
    static void Boot() { new GameObject("Game").AddComponent<Game>(); }

    Texture2D T(string n) {
        if (!tex.ContainsKey(n)) {
            var a = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            a.LoadImage(Resources.Load<TextAsset>(n).bytes);
            a.filterMode = n == "ceci" || n == "jose" ? FilterMode.Point : FilterMode.Bilinear; a.wrapMode = TextureWrapMode.Clamp;
            tex[n] = a;
        }
        return tex[n];
    }
    static readonly Dictionary<string, float> Wide = new Dictionary<string, float> {{"tjump_d",56},{"tjump",56},{"tright_d",46},{"tright",46},{"tleft_d",46},{"tleft",46},{"mc2",75.00f},{"mc1",54.00f},{"mbtn",87.00f},{"howto",168.44f},{"logo",131.31f},{"bplay",21},{"bpause",21},{"fish3",19},{"fish2",19},{"exit",59},{"card2",100},{"card",60},{"btn",110},{"sq",19},{"menu",495.00f},{"help",495.00f},{"window",181.50f},{"lamp",38.16f},{"complete",244.06f},{"box2",92.47f},{"box1",42.62f},{"sofa",215.53f},{"tree",60.2f},{"shelf",91.09f},{"plant",42.28f},{"door",86.28f},{"poster",41.59f},{"title",150},{"fish",19},{"treat",10.5f},{"heart",13.75f},{"head",15.12f},{"paw",19.94f},{"hud",487},{"score",212},{"room0",495.00f},{"room1",495.00f},{"room2",495.00f},{"rug",269.84f},{"fridge",60.00f},{"counter",150.00f},{"stool",40.00f},{"table",66.00f},{"bed",190.00f},{"wardrobe",80.00f},{"night",42.00f}};
    Vector2 Sz(string n) { var a = T(n); float w = Wide.ContainsKey(n) ? Wide[n] : a.width; return new Vector2(w, w * a.height / a.width); }
    float end = 2300, cameraX; int[] levelPts = new int[3];
    int Pts() { return treats * 10 + fish * 25 + Mathf.Max(0, solid.Count - hits) * 12 + 18 * (level + 1); }
    void Div(float px, float py) { GUI.color = new Color(1, 1, 1, .14f); GUI.DrawTexture(new Rect(px, py + 5, .6f, 23), Texture2D.whiteTexture); GUI.color = Color.white; }
    void Add(List<Item> l, string n, float px, float py) { l.Add(new Item { n = n, x = px, y = py }); }

    void Load(int l) {
        if (l == 0) levelPts = new int[3];
        Build(l); More(); int k = 0;
        foreach (var f in loot) if (f.n == "fish") f.n = new[] { "fish", "fish2", "fish3" }[k++ % 3];
    }
    
    void More() {
        int group = 0;
        for (float p = 150; p < end - 120; p += 105, group++) {
            for (int j = 0; j < 3; j++) Free("treat", p + j * 22, group % 2 == 0 ? 170 : 125 - (j == 1 ? 14 : 0));
            if (group % 2 == 1) Free("fish", p + 70, 168);
        }
    }
    void Free(string n, float px, float py) {
        if (solid.Exists(b => px + 20 > b.x && px < b.x + Sz(b.n).x && py + 12 > b.y)) return;
        if (loot.Exists(o => Mathf.Abs(o.x - px) < 18 && Mathf.Abs(o.y - py) < 22)) return;
        Add(loot, n, px, py);
    }
    void Meow() { Sfx("meow"); }
    void Build(int l) {
        level = l; startAt = Time.time; exitT = 0; lives = 3; treats = fish = hits = 0; x = 90; jx = -60; y = jy = Floor; vy = inv = 0;
        deco.Clear(); solid.Clear(); loot.Clear(); left = right = jump = false; state = S.Play;
        end = l == 0 ? 1392 : 2300;
        if (l == 0) Sitting(); else {
        for (int i = 0; i < 6; i++) {
            float o = i * 400;
            Add(deco, "lamp", o + 110, 0);
            Add(deco, "window", o + 220, 26);
            if (l == 1) { Add(deco, "fridge", o + 60, 85); Add(deco, "counter", o + 230, 135); }
            if (l == 2) { Add(deco, "wardrobe", o + 40, 75); Add(deco, "bed", o + 220, 129); }
        }
        string[][] ob = { new[] { "box1", "box2", "tree" }, new[] { "stool", "table", "box2" }, new[] { "night", "box1", "tree" } };
        float gap = 300 - l * 35;
        for (float p = 330; p < end - 200; p += gap) {
            string n = ob[l][solid.Count % 3];
            Add(solid, n, p, Floor - Sz(n).y);
            for (int k = 0; k < 3; k++) Add(loot, "treat", p - 20 + k * 30, 90 + (k == 1 ? -15 : 0));
            if (solid.Count % 2 == 0) Add(loot, "fish", p + 140, 130);
        }
        Add(deco, "plant", end - 79, Floor - Sz("plant").y); Add(deco, "door", end, Floor - Sz("door").y);
        }
    }

    void At(List<Item> l, string n, float px, float py) { Add(l, n, px * P, py * P); }
    void Sitting() {
        foreach (float p in new[] { 323f, 1265, 3861 }) At(deco, "lamp", p, 0);
        foreach (float p in new[] { 629f, 1994, 3215 }) At(deco, "window", p, 69);
        At(deco, "tree", -32, 330); At(deco, "poster", 485, 144); At(deco, "rug", 605, 540); At(deco, "sofa", 735, 381); At(deco, "shelf", 1644, 129);
        foreach (float p in new[] { 0f, 1236 }) { At(solid, "box1", 1687 + p, 490); At(solid, "box2", 1811 + p, 383); }
        At(loot, "fish", 1140, 241);
        float[] ty = { 202, 191, 190, 205, 226 };
        for (int i = 0; i < 5; i++) { At(loot, "treat", 1209 + i * 52, ty[i]); At(loot, "treat", 2200 + i * 85, 280); }
        At(loot, "fish", 2700, 400); At(loot, "fish", 3500, 300);
        At(deco, "plant", 3792, 245); At(deco, "door", 4039, 136);
    }

    void FixedUpdate() {
        if (state == S.Exit) {
            exitT += Time.fixedDeltaTime; t += Time.fixedDeltaTime;
            if (exitT > .7f) { x = Mathf.MoveTowards(x, end + 43, 80 * Time.fixedDeltaTime); y = Mathf.MoveTowards(y, deco.Find(d => d.n == "door").y + 373 * P, 40 * Time.fixedDeltaTime); }
            if (exitT > 1.8f) { state = S.Done; doneAt = Time.time; levelPts[level] = Pts(); Sfx(level == 2 ? "final" : "win"); Invoke("Meow", level == 2 ? 2.4f : .9f); }
        }
        if (state != S.Play) return;
        float dt = Time.fixedDeltaTime; t += dt; inv -= dt;
        float dx = (((right || tRight) ? 150 : 0) - ((left || tLeft) ? 120 : 0)) * dt;
        if (dx != 0) flip = dx < 0;
        if (jump && ground) { vy = -390; Sfx("jump"); }
        jump = false;
        vy += 800 * dt; float old = y, nx = Mathf.Max(20, x + dx), ny = y + vy * dt; ground = false;
        foreach (var s in solid) {
            var a = Sz(s.n);
            if (nx + 20 <= s.x || nx - 20 >= s.x + a.x) continue;
            if (vy >= 0 && old <= s.y + 1 && ny >= s.y) { ny = s.y; vy = 0; ground = true; }
            else if (old > s.y + 1) { nx = x; if (!s.off) { s.off = true; hits++; } }
        }
        if (ny >= Floor) { ny = Floor; vy = 0; ground = true; }
        x = nx; y = ny;
        jx += new[] { 70f, 95f, 120f }[level] * dt; jx = Mathf.Max(jx, x - (270 - level * 45)); jx = Mathf.Min(jx, x - (inv > 0 ? 70 : 25));
        jy = Mathf.MoveTowards(jy, y, 170 * dt);
        foreach (var c in loot)
            if (!c.off && Mathf.Abs(c.x - x) < 24 && Mathf.Abs(c.y - (y - 22)) < 30) { c.off = true; if (c.n != "treat") fish++; else treats++; Sfx(c.n == "treat" ? "treat" : "fish"); pop = c.n != "treat" ? "+25" : "+10"; popAt = Time.time; popX = c.x; popY = c.y; }
        if (inv <= 0 && Mathf.Abs(x - jx) < 45 && Mathf.Abs(y - jy) < 35) {
            lives--; Sfx("hurt"); hurtAt = Time.time; inv = 2; jx = x - 160;
            if (lives <= 0) { state = S.Over; Sfx("lose"); }
        }
        if (x >= end + 5 && ground) { state = S.Exit; flip = false; Sfx("door"); }
    }

    void Img(string n, float px, float py) { var z = Sz(n); GUI.DrawTexture(new Rect(px, py, z.x, z.y), T(n)); }
    void Icon(string n, float px, float py, float h) { var z = Sz(n); GUI.DrawTexture(new Rect(px, py, h * z.x / z.y, h), T(n)); }
    
    void Blob(float cx, float feet, float w, float alpha) {
        var old = GUI.color; GUI.color = new Color(1, 1, 1, alpha * old.a);
        GUI.DrawTexture(new Rect(cx - w / 2 + 3, feet - 5, w, 11), T("blob")); GUI.color = old;
    }
    void Cast(string n, float px, float py) {
        if (n == "rug" || n == "lamp") return;
        var z = Sz(n);
        if ("sofa plant tree box1 box2 fridge counter wardrobe bed stool table night".Contains(n)) Blob(px + z.x / 2, py + z.y, z.x * 1.15f, .35f);
        GUI.color = new Color(0, 0, 0, .16f);
        GUI.DrawTexture(new Rect(px + 4, py + 3, z.x, z.y), T(n)); GUI.color = Color.white;
    }
    
    void Mini(string n, Rect cell, float px, float py, float w, float h, bool fl) {
        if (fl) { cell.x += cell.width; cell.width = -cell.width; }
        GUI.DrawTextureWithTexCoords(new Rect(px, py, w, h), T(n), cell);
    }
    void Box(float px, float py, float w, float h, int rgb) {
        GUI.color = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        GUI.DrawTexture(new Rect(px, py, w, h), Texture2D.whiteTexture); GUI.color = Color.white;
    }
    void Text(float px, float py, string s, float size = 8, int rgb = 0xffffff, string font = "body", float max = 400) {
        var m = GUI.matrix; var p = m.MultiplyPoint3x4(new Vector3(px, py)); GUI.matrix = Matrix4x4.identity;
        var st = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(size * m.m00), font = Resources.Load<Font>("body"), fontStyle = FontStyle.Bold, wordWrap = false, padding = new RectOffset() };
        st.normal.textColor = st.hover.textColor = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        while (st.fontSize > 6 && st.CalcSize(new GUIContent(s)).x > max * m.m00) st.fontSize--;
        GUI.Label(new Rect(Mathf.Round(p.x), Mathf.Round(p.y), 400 * m.m00, size * 2 * m.m00), s, st); GUI.matrix = m;
    }
    void Num(float px, float py, int v) { Text(px, py - 3, v.ToString("0000"), 10, 0xf7cf58, "body", 29); }
    
    void Cat(string n, int f, float px, float feet, bool fl) {
        var a = T(n); var cell = new Rect((f % 3) / 3f, 1 - (f / 3 + 1) / 3f, 1 / 3f, 1 / 3f);
        
        int bottom = 0;
        for (; bottom < 63; bottom++) {
            bool any = false;
            for (int i = 0; i < 64 && !any; i++) any = a.GetPixel((f % 3) * 64 + i, 192 - (f / 3 + 1) * 64 + bottom).a > 0;
            if (any) break;
        }
        if (fl) { cell.x += cell.width; cell.width = -cell.width; }
        var r = new Rect(px - 70, feet - 141 + bottom * 2.2f, 141, 141);
        float ground = state == S.Menu || state == S.Exit ? feet : Floor;
        if (state != S.Menu) foreach (var s in solid) if (px + cameraX > s.x && px + cameraX < s.x + Sz(s.n).x && s.y >= feet - 1) ground = Mathf.Min(ground, s.y);
        Blob(px, ground, 62, Mathf.Clamp(.45f - (ground - feet) / 300, .12f, .45f));
        var old = GUI.color; GUI.color = new Color(0, 0, 0, .18f * old.a);
        GUI.DrawTextureWithTexCoords(new Rect(r.x + 4, r.y + 2, r.width, r.height), a, cell); GUI.color = old;
        GUI.DrawTextureWithTexCoords(r, a, cell);
    }
    bool Hit(float px, float py, float w, float h) { if (!GUI.Button(new Rect(px, py, w, h), GUIContent.none, GUIStyle.none)) return false; Sfx("click"); return true; }
    bool Btn(float px, float py, string s) { Img("btn", px, py); Text(px + 14, py + 4, s, 10); return Hit(px, py, 110, 22); }

    
    void F(float px, float py, float size, string s, int rgb = 0x27403b, float max = 1300) { Text(px * P, py * P, s, size * .92f * P, rgb, "body", max * P); }
    void MenuText() {
        Img("logo", 18 * P, 92 * P);
        F(28, 64, 17, "FAST LITTLE PAWS. BIG MISCHIEF.", max: 294);
        F(24, 248, 19, "The house is your playground. Jump, collect", max: 379); F(24, 277, 19, "rewards, and escape from Jose before he catches", max: 425); F(24, 306, 19, "you.");
        string[] b = { "LET'S RUN!  →", "OPTIONS", "INSTRUCTIONS" };
        for (int i = 0; i < 3; i++) { Img("mbtn", 18, 129 + i * 24.8f); Text(i == 0 ? 33 : i == 1 ? 44 : 32, 135 + i * 24.8f, b[i], 8); }
        Img("mc1", 126.5f, 119); F(385, 356, 18, "JOSE", 0x222222); F(385, 379, 14, "Grumpy boy.", 0x444444, max: 135);
        Img("mc2", 295.5f, 179.5f); F(875, 530, 18, "CECI", 0x222222); F(875, 553, 12, "Agile, curious, and a bit mischievous.", 0x444444, max: 188);
        Img("hud", 4, 215); Div(98, 215); Div(206, 215); Div(350, 215);
        Text(13, 220, "Level-01", 7.5f, 0x9dbf9a); Text(13, 233, "SITTING ROOM", 7.5f, 0xfdf3dc); Text(104, 219, "Points", 7.5f, 0x9dbf9a);
        Num(104, 235, 0); Icon("treat", 139, 234, 9); Num(155, 235, 0); Icon("fish", 189, 234, 9);
        Text(218, 219, "Progress", 7.5f, 0x9dbf9a); Box(218, 233, 120, 7, 0x31594f); Box(218, 230, 6, 13, 0xf7cf58);
        Text(355, 217.5f, "Start running and jump!", 7.5f, 0xf0a090, "body", 98); Text(355, 227, "Jose is waiting to see", 7f, 0xfdf3dc, "body", 98); Text(355, 235, "what happens..", 7f, 0xfdf3dc);
        Img("bpause", 461, 221);
    }
    void HelpText() {
        Img("howto", 440 * P, 30 * P);
        Mini("jose", new Rect(79 / 192f, 1 - 41 / 192f, 24 / 192f, 22 / 192f), 32 * P, 694 * P, 39.75f, 106 * P, false);
        Mini("ceci", new Rect(18 / 192f, 1 - 41 / 192f, 27 / 192f, 20 / 192f), 1272 * P, 697 * P, 47.33f, 102 * P, true);
        F(292, 155, 24, "The house is your playground. Jump, collect rewards, and escape from Jose"); F(585, 191, 24, "before he catches you.");
        F(32, 309, 18, "← →"); F(100, 309, 19, "Run around the house", max: 214); F(388, 309, 18, "Space"); F(465, 309, 19, "Jump over the obstacles", max: 246);
        F(824, 309, 19, "Each treat is worth 10 points.", max: 298); F(1185, 309, 19, "Go to the next room →", 0xb95734, max: 222);
        F(122, 428, 28, "01", 0xe8793f); F(656, 424, 28, "02", 0xe8793f); F(1206, 428, 28, "03", 0xe8793f);
        F(59, 466, 22, "Jump and chain"); F(580, 466, 22, "Keep the snacks"); F(580, 495, 22, "coming"); F(1138, 466, 22, "Gain distance");
        F(59, 503, 20, "Boxes → scratcher", 0x111111); F(59, 527, 20, "→ sofa", 0x111111); F(580, 535, 20, "+10 points per prize", 0x111111); F(580, 559, 20, "collected", 0x111111);
        F(1138, 503, 20, "Cross the room without", 0x111111); F(1138, 527, 20, "Jose touching you.", 0x111111);
        F(175, 667, 30, "• Go through the room without Jose touching you. Treats earn you points,", 0x111111);
        F(449, 715, 30, "but they aren't required for escaping.", 0x111111); F(512, 776, 23, "• If Jose catches up to you, you lose one life.", 0x111111);
    }

    void OnGUI() {
        Draw();
        GUI.matrix = Matrix4x4.identity;
        float k = Mathf.Min(Screen.width / 495f, Screen.height / 330f);
        float mx = (Screen.width - 495 * k) / 2, my = (Screen.height - 330 * k) / 2;
        Box(0, 0, mx, Screen.height, 0x1e1e1e); Box(Screen.width - mx, 0, mx, Screen.height, 0x1e1e1e);
        Box(0, 0, Screen.width, my, 0x1e1e1e); Box(0, Screen.height - my, Screen.width, my, 0x1e1e1e);
    }

    void Draw() {
        var e = Event.current;
        if (e.isKey && e.keyCode != KeyCode.None) {
            bool d = e.type == EventType.KeyDown;
            if (e.keyCode == KeyCode.LeftArrow) left = d;
            if (e.keyCode == KeyCode.RightArrow) right = d;
            if (e.keyCode == KeyCode.Space && d) jump = true;
            e.Use();
        }
        float k = Mathf.Min(Screen.width / 495f, Screen.height / 330f);
        GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 495 * k) / 2, (Screen.height - 330 * k) / 2), Quaternion.identity, new Vector3(k, k, 1));
        if (state == S.Menu) {
            Img("menu", 0, 0); MenuText(); Cat("jose", 1, 150, 196, false); Cat("ceci", 1, 250, 200, true);
            if (Hit(18, 129, 87, 21)) Load(0);
            if (Hit(18, 154, 87, 21)) state = S.Options;
            if (Hit(18, 179, 87, 21)) state = S.Help;
            return;
        }
        if (state == S.Help) { Img("help", 0, 0); HelpText(); if (Hit(14, 10, 28, 28)) state = S.Menu; return; }
        if (state == S.Options) {
            Box(0, 0, 495, 330, 0x8676a0); Text(190, 60, "OPTIONS", 22);
            for (int i = 0; i < 3; i++) if (Btn(192, 120 + i * 30, Names[i])) Load(i);
            if (Btn(192, 210, music.mute ? "Sound: OFF" : "Sound: ON")) { music.mute = !music.mute; sfx.mute = music.mute; }
            if (Btn(192, 240, "← Back")) state = S.Menu;
            return;
        }
        float cam = Mathf.Clamp(x - 200, 0, end - 392);
        float done = state == S.Done ? Mathf.Clamp01((Time.time - doneAt) * 1.5f) : 0;
        cam = Mathf.Lerp(cam, end - 63, done); cameraX = cam;
        Img("room" + level, -(cam % 495), 0); Img("room" + level, 495 - cam % 495, 0);
        foreach (var l in new[] { deco, solid, loot })
            foreach (var i in l) if (!(l == deco && level > 0 && i.n != "door" && i.n != "plant" && i.n != "lamp" && i.x + Sz(i.n).x > end - 90) && !(l == loot && i.off) && i.x - cam > -220 && i.x - cam < 500) {
            Cast(i.n, i.x - cam, i.y + (l == loot ? Mathf.Sin(Time.time * 4 + i.x) * 2 : 0));
            Img(i.n, i.x - cam, i.y + (l == loot ? Mathf.Sin(Time.time * 4 + i.x) * 2 : 0));
        }
        
        float open = state == S.Done ? 1 : state == S.Exit ? Mathf.SmoothStep(0, 1, exitT / .9f) : 0;
        if (open > 0) {
            float dx = end - cam + 47 * P, dy = deco.Find(d => d.n == "door").y + 47 * P, w = 160 * P, h = 326 * P;
            Box(dx, dy, w, h, 0xe8b96a); Box(dx + 4, dy + 4, w - 8, h - 4, 0xffe3a0); Box(dx + 10, dy + 10, w - 20, h - 10, 0xfff4cf);
            Box(dx, dy + h - 8, w, 8, 0xd9a66a);
            float width = w * Mathf.Cos(open * 1.35f), shade = 1 - .35f * open;
            for (int j = 0; j < 40; j++) {
                float inset = open * 7 * (j + .5f) / 40;
                GUI.color = new Color(shade, shade, shade, 1);
                GUI.DrawTextureWithTexCoords(new Rect(dx + width * j / 40, dy + inset, width / 40 + .3f, h - inset * 1.6f), T("door"),
                    new Rect((47 + 4f * j) / 251, 1 - 373f / 391, 4f / 251, 326f / 391));
            }
            GUI.color = Color.white;
        }
        bool moving = left || right || tLeft || tRight; int step = (int)(t * 8) % 2 == 0 ? 0 : 6;
        if (state != S.Done) {
            Cat("jose", Mathf.Abs(jy - Floor) > 2 ? 4 : (int)(t * 9) % 3 + 3, jx - cam, jy, false);
            GUI.color = new Color(1, 1, 1, state == S.Exit ? Mathf.Clamp01((1.8f - exitT) * 2) : 1);
            int run = 3 + (int)(t * 10) % 3, idle = 1 + (int)(Time.time * 2) % 2;
            if (inv <= 0 || (int)(t * 10) % 2 == 0) Cat("ceci", state == S.Exit ? (exitT < .7f ? idle : step) : !ground ? (vy < 0 ? 4 : 5) : moving ? run : idle, x - cam, y, flip);
            GUI.color = Color.white;
        } else { Img("complete", 460 * P, 42 * P - 200 * Mathf.Pow(1 - done, 3));
            for (int i = 0; i < 40; i++) Box((i * 97) % 495, (i * 53 + Time.time * (30 + i % 5 * 9)) % 210, 3, 5, new[] { 0xe94b4b, 0x4a9cf0, 0x7be04a, 0xf0c93f, 0xc04ae0 }[i % 5]); Cat("ceci", 7, 247, Floor, false); }

        if (Time.time - popAt < .6f) Text(popX - cam, popY - 10 - (Time.time - popAt) * 40, pop, 11, 0xb95734);
        float red = .4f - (Time.time - hurtAt), fade = 1 - (Time.time - startAt) * 2;
        if (red > 0) { GUI.color = new Color(1, 0, 0, red); GUI.DrawTexture(new Rect(0, 0, 495, 213), Texture2D.whiteTexture); }
        if (fade > 0) { GUI.color = new Color(0, 0, 0, fade); GUI.DrawTexture(new Rect(0, 0, 495, 330), Texture2D.whiteTexture); }
        GUI.color = Color.white;
        Img("title", 12, 14); Text(18, 18, "0" + (level + 1), 7, 0xb95734); Text(31, 18, "An afternoon in the " + Names[level].ToLower(), 7, 0x27403b, "body");
        for (int i = 0; i < lives; i++) Img("heart", (1245 + i * 38) * P, 16 * P);
        Mini("ceci", new Rect(18 / 192f, 1 - 41 / 192f, 27 / 192f, 20 / 192f), 473, 5, 16.20f, 12, false);
        if (end - cam < 450 && state != S.Done) { Img("exit", end - cam + 16, 6); Text(end - cam + 26, 15, "EXIT →", 10, 0x26423c); }
        Box(0, 213, 495, 117, 0x8676a0);
        for (int i = 0; i < 28; i++) Img("paw", (31 + i % 14 * 108 + i / 14 * 1440) * P - cam % 495, (i % 2 == 0 ? 760 + i % 14 * 2 : 820 + i % 14 * 4) * P);
        float hy = 215; Img("hud", 4, hy);
        Div(98, hy); Div(206, hy); Div(350, hy);
        Text(13, hy + 5, "Level-0" + (level + 1), 7.5f, 0x9dbf9a); Text(13, hy + 18, Names[level], 7.5f, 0xfdf3dc);
        Text(107, hy + 4, "Points", 7.5f, 0x9dbf9a); Num(104, hy + 20, treats); Icon("treat", 139, hy + 19, 9); Num(155, hy + 20, fish); Icon("fish", 189, hy + 19, 9);
        float prog = Mathf.Clamp01((x - 90) / (end - 50));
        Text(218, hy + 4, "Progress", 7.5f, 0x9dbf9a);
        Box(218, hy + 18, 120, 7, 0x111c19); Box(219, hy + 19, 118, 5, 0x31594f); Box(219, hy + 19, prog * 118, 5, 0xa5c3a4);
        Box(217 + prog * 116, hy + 15, 6, 13, 0x111c19); Box(218 + prog * 116, hy + 16, 4, 11, 0xf7cf58);
        Text(357, hy + 5, state == S.Done ? (level == 2 ? "You won the game!" : "You escaped!") : prog > .85f ? "You're almost there!" : "You're being followed!", 7.5f, 0xf0a090, "body", 100);
        Text(357, hy + 18, state == S.Done ? "Jose couldn't reach you." : "Jose's at " + (Mathf.Abs(x - jx) / 100).ToString("0.0") + " mts.", 7f, 0xfdf3dc, "body", 100);
        Img(state == S.Done || state == S.Pause ? "bplay" : "bpause", 461, 221);

        if (state == S.Play) {
            if (Hit(461, 221, 21, 21)) state = S.Pause;

            tLeft = tRight = false; bool tJump = false;
            var touches = new List<Vector2>();
            if (Input.touchCount > 0) {
                for (int i = 0; i < Input.touchCount; i++) {
                    var tc = Input.GetTouch(i);
                    Vector2 gp = new Vector2(tc.position.x, Screen.height - tc.position.y);
                    touches.Add(GUI.matrix.inverse.MultiplyPoint3x4(gp));
                    if (tc.phase == TouchPhase.Began && touches[touches.Count - 1].x > 250 && touches[touches.Count - 1].y > 245) jump = true;
                }
            } else if (Input.GetMouseButton(0)) {
                Vector2 mp = e.mousePosition;   
                touches.Add(mp);
                if (Input.GetMouseButtonDown(0) && mp.x > 250 && mp.y > 245) jump = true;
            }

            Rect rLeft = new Rect(14, 256, 46, 56), rRight = new Rect(68, 256, 46, 56), rJump = new Rect(405, 256, 76, 56);
            foreach (var p in touches) {
                if (rLeft.Contains(p)) tLeft = true;
                if (rRight.Contains(p)) tRight = true;
                if (rJump.Contains(p)) tJump = true;
            }
            Img(tLeft ? "tleft_d" : "tleft", 14, 257);
            Img(tRight ? "tright_d" : "tright", 68, 257);
            Img(tJump ? "tjump_d" : "tjump", 415, 256);
            Text(433, 256 + (tJump ? 39 : 37), "JUMP", 7);
        }
        else if (state == S.Pause) {
            if (Hit(461, 221, 21, 21) || Btn(192, 90, "Resume")) { state = S.Play; left = right = false; }
            if (Btn(192, 118, "Main menu")) state = S.Menu;
        } else if (state == S.Over) {
            Text(180, 70, "Jose got you!", 20, 0x26423c);
            if (Btn(192, 110, "Try again")) Load(level);
            if (Btn(192, 138, "Main menu")) state = S.Menu;
        } else if (state == S.Done) {
            int esc = treats * 10 + fish * 25, avoid = Mathf.Max(0, solid.Count - hits) * 12, dist = 18 * (level + 1);
            Img("score", 143, 249);
            bool fin = level == 2;
            string[] label = fin ? new[] { "Level 01", "Level 02", "Level 03", "Total" } : new[] { "Escaping", "Avoiding obstacles", "Distance", "Total" };
            int[] v = fin ? new[] { levelPts[0], levelPts[1], levelPts[2], levelPts[0] + levelPts[1] + levelPts[2] } : new[] { esc, avoid, dist, esc + avoid + dist };
            Text(153, 253, fin ? "Game complete" : "Level 0" + (level + 1), 8, 0x9dbf9a); Text(245, 253, "Points", 8, 0x9dbf9a); Box(149, 309, 200, .7f, 0x4c7a6c);
            for (int i = 0; i < 4; i++) {
                float ry = i == 3 ? 312 : 265 + i * 14;
                Text(153, ry, label[i], 8, 0xfdf3dc, "body", 84);
                Num(245, ry + 2, !fin && i == 0 ? treats * 10 : v[i]); Icon("treat", 276, ry + 2, 8);
                if (!fin && i == 0) { Num(290, ry + 2, fish * 25); Icon("fish", 321, ry + 2, 8); }   
                Text(340, ry, "✓", 9, 0x7be04a, "body");
            }
            if (Hit(461, 221, 21, 21) || Btn(370, 270, level < 2 ? "Next room →" : "Main menu")) { if (level < 2) Load(level + 1); else state = S.Menu; }
        }
    }
}
