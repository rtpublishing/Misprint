// Held guns for the printshop. DrawGun takes a pixel center and an aim angle (Y down).
// Misprint.slot is the index of the gun in hand. Clip and load are the Dead Ringer magazine.
using System.Collections.Generic;
using UnityEngine;

public partial class Misprint
{
    List<Gun> pack = new List<Gun>();
    int slot;

    public class Gun
    {
        public int id;
        public int ammo;
        public int max;
        public string name;
        public Color color;
        public int slot;
        public int clip, hammer;
        public float load;
    }

    struct Kind
    {
        public string name;
        public string hex;
        public string trim;
        public int ammo;
        public int mag;
        public float gap;
        public float dmg;
        public float speed;
        public float life;
        public float radius;
        public float reload;
    }

    // Base hit is `dmg`. Patterns fan, echo, or detonate that number.
    // Dead Ringer is the only belt-fed gun: 12 in the clip, then 0.7s from the belt.
    static readonly Kind[] Book =
    {
        K("Dead Ringer", 310, 0.17f, 14f, 1120f, 1.20f, 7f, "ffbf26", "ef384f", 12, 0.70f),
        K("Air Mail", 190, 0.30f, 21f, 760f, 1.80f, 11f, "63f1de", "8c61d8"),
        K("Nine Lives", 110, 0.50f, 4f, 900f, 0.36f, 8f, "ffad59", "e4512b"),
        K("Rush Hour", 40, 0.42f, 18f, 1320f, 1.20f, 7f, "90e1bf", "ffac51"),
        K("Bank Shot", 64, 0.26f, 32f, 920f, 2.00f, 11f, "4dffa4", "ffe147"),
        K("Lockjaw", 60, 0.27f, 17f, 1240f, 1.15f, 6f, "ffca45", "e9e4cc"),
        K("Double Shot", 24, 0.66f, 84f, 660f, 1.40f, 15f, "ff8134", "bd3444"),
        K("Last Exposure", 44, 0.36f, 46f, 2200f, 0.85f, 8f, "99e9ff", "f55667"),
        K("Half Moon", 42, 0.36f, 24f, 1000f, 1.90f, 16f, "cb86fa", "fff8a6"),
        K("Last Brass", 50, 0.34f, 42f, 840f, 0.75f, 22f, "fabd45", "f85b74"),
        K("Redline", 260, 0.080f, 8f, 1400f, 0.80f, 5f, "75ceff", "e5553d"),
        K("Duet", 50, 0.32f, 20f, 980f, 1.30f, 8f, "fb78ce", "55e3fe"),
        K("Depth Charge", 26, 0.64f, 80f, 900f, 3.40f, 12f, "97e394", "ffb92e"),
        K("High Tension", 52, 0.32f, 40f, 1700f, 0.95f, 8f, "ffc836", "84faff"),
        K("Road Tar", 40, 0.42f, 52f, 980f, 1.30f, 11f, "bbf751", "6cd5aa"),
        K("Lodestone", 108, 0.16f, 6.5f, 820f, 1.60f, 7f, "f04b58", "72bbfa"),
        K("Roman Candle", 24, 0.69f, 30f, 980f, 0.90f, 12f, "ff694e", "ffe87e"),
        K("Tilt", 60, 0.26f, 33f, 1040f, 1.40f, 10f, "f667cc", "53dbf4"),
        K("Pilot Light", 210, 0.080f, 10f, 780f, 0.50f, 16f, "ffac18", "eb333e"),
        K("Streetlight", 28, 0.60f, 20f, 1240f, 0.42f, 9f, "f2e346", "70edc0"),
        K("Saturn", 44, 0.36f, 23f, 900f, 1.60f, 12f, "bf80eb", "ffc17a"),
        K("Surprise Party", 64, 0.25f, 32f, 840f, 1.05f, 8f, "38dafa", "fe578d"),
        K("Cold Cut", 42, 0.38f, 16f, 1000f, 1.20f, 16f, "b8fcff", "f8b655"),
        K("Eclipse", 16, 0.98f, 60f, 780f, 1.40f, 16f, "ffe733", "ed51af")
    };

    static Kind K(string name, int ammo, float gap, float dmg, float speed, float life, float radius, string hex, string trim, int mag = 0, float reload = 0f)
    {
        Kind k = new Kind();
        k.name = name;
        k.ammo = ammo;
        k.gap = gap;
        k.dmg = dmg;
        k.speed = speed;
        k.life = life;
        k.radius = radius;
        k.hex = hex;
        k.trim = trim;
        k.mag = mag;
        k.reload = reload;
        return k;
    }

    sealed class Round
    {
        public Plate print;
        public bool on;
        public bool child;
        public char payload;
        public bool seek;
        public bool returning;
        public bool released;
        public bool placed;
        public bool locked;
        public int id;
        public int element;
        public int side;
        public int pierce;
        public int banks;
        public int memN;
        public int form;
        public float x, y, vx, vy, a, start, life, age, dmg, radius, speed, next, ax, ay, arm;
        public float x0, y0, x1, y1, x2, y2;
        public Foe stuck;
        public Foe[] mem;
    }

    struct Echo
    {
        public bool on;
        public float delay;
        public float dmg;
        public int element;
        public int room;
    }

    struct Shock
    {
        public bool on;
        public float x, y, r, life, max;
        public Color color;
    }

    struct Arc
    {
        public bool on;
        public float x, y, x2, y2, life;
        public Color color;
    }

    Round[] rounds;
    Echo[] echoes;
    Shock[] shocks;
    Arc[] arcs;
    Color[] inkBody;
    Color[] inkTrim;
    Color[] confetti;
    Foe[] near;
    float[] nearD;
    Color steel;
    Color bone;
    Color coal;
    bool booted;
    int cursor;
    int alt;
    int lastElement;
    float cycle;
    float spin;
    float muzzle;
    float flash;
    float slash;
    float slashCd;
    float slashAim;
    int slashEl;
    float lastAim;
    Vector2 pen;
    float yaw;
    float inkScale;

    void Boot()
    {
        if (booted) return;
        booted = true;
        if (pack == null) pack = new List<Gun>();
        rounds = new Round[192];
        for (int i = 0; i < rounds.Length; i++)
        {
            rounds[i] = new Round();
            rounds[i].mem = new Foe[16];
        }
        echoes = new Echo[8];
        shocks = new Shock[18];
        arcs = new Arc[24];
        inkBody = new Color[Book.Length];
        inkTrim = new Color[Book.Length];
        for (int i = 0; i < Book.Length; i++)
        {
            inkBody[i] = Hex(Book[i].hex);
            inkTrim[i] = Hex(Book[i].trim);
        }
        confetti = new Color[6];
        confetti[0] = red;
        confetti[1] = gold;
        confetti[2] = mint;
        confetti[3] = cyan;
        confetti[4] = cream;
        confetti[5] = Hex("ff7ad9");
        near = new Foe[5];
        nearD = new float[5];
        steel = Hex("c5d0de");
        bone = Hex("fff6df");
        coal = Hex("262337");
    }

    public void Loadout(int starterID)
    {
        Boot();
        pack.Clear();
        slot = 0;
        cycle = 0f;
        spin = 0f;
        alt = 0;
        muzzle = 0f;
        flash = 0f;
        slash = 0f;
        slashCd = 0f;
        ClearFire();
        if (starterID < 0 || starterID >= Book.Length) starterID = 0;
        GiveGun(starterID);
    }

    public bool GiveGun(int id)
    {
        Boot();
        if (id < 0 || id >= Book.Length || pack.Count >= 3) return false;
        for (int i = 0; i < pack.Count; i++)
        {
            if (pack[i].id == id) return false;
        }
        Gun g = Make(id);
        g.slot = pack.Count;
        pack.Add(g);
        slot = g.slot;
        spin = 0f;
        cycle = 0f;
        if (pack.Count > 1){Sound("bell");if(InRun){foundArms|=1<<id;Bank(0);}}
        return true;
    }

    public void ClearFire()
    {
        Boot();
        for (int i = 0; i < rounds.Length; i++)
        {
            rounds[i].on = false;
            rounds[i].locked = false;
            rounds[i].stuck = null;
            rounds[i].print = null;
        }
        for (int i = 0; i < echoes.Length; i++) echoes[i].on = false;
        for (int i = 0; i < shocks.Length; i++) shocks[i].on = false;
        for (int i = 0; i < arcs.Length; i++) arcs[i].on = false;
        ClearAftermath();
        slash = 0f;
        flash = 0f;
        muzzle = 0f;
    }

    public void TickFire(bool trigger, int element)
    {
        Boot();
        float step = dt > 0f ? dt : 1f / 120f;
        if (cycle > 0f) cycle -= step;
        if (slashCd > 0f) slashCd -= step;
        if (muzzle > 0f) muzzle = Mathf.Max(0f, muzzle - step * 7.5f);
        if (flash > 0f) flash -= step;
        if (slash > 0f) slash -= step;
        if (spin > 0f && (!trigger || roll >= 0f)) spin = Mathf.Max(0f, spin - step * 2.2f);
        Maintain(step);
        TickEchoes(step);
        Gun g = Held();
        if (trigger && g != null)
        {
            if (g.ammo <= 0)
            {
                if (slashCd <= 0f) Slash(element);
            }
            else if (cycle <= 0f && g.load <= 0f && (Book[g.id].mag <= 0 || g.clip > 0))
            {
                Shoot(g, element);
            }
        }
        TickAftermath(step);
        TickRounds(step);
        TickShocks(step);
        TickArcs(step);
    }

    public void DrawFire()
    {
        Boot();
        float sc = Zoom();
        DrawAftermath(sc);
        for (int i = 0; i < shocks.Length; i++)
        {
            if (!shocks[i].on) continue;
            float u = 1f - shocks[i].life / Mathf.Max(0.01f, shocks[i].max);
            Vector2 p = P(new Vector2(shocks[i].x, shocks[i].y));
            float r = shocks[i].r * sc * (0.28f + u * 0.95f);
            float thick = (3.2f + (1f - u) * 7f) * sc;
            Ring(p, r, r * 0.78f, thick + 2.4f * sc, night, 0f, 6.283185f);
            Ring(p, r, r * 0.78f, thick, Fade(shocks[i].color, 1f - u), 0f, 6.283185f);
            if (!reduced && u < 0.45f) Glow(p, r * 0.7f, r * 0.5f, Fade(shocks[i].color, 0.45f * (1f - u)));
        }
        for (int i = 0; i < rounds.Length; i++)
        {
            if (rounds[i].on) DrawRound(rounds[i], sc);
        }
        for (int i = 0; i < arcs.Length; i++)
        {
            if (!arcs[i].on) continue;
            Vector2 a = P(new Vector2(arcs[i].x, arcs[i].y)) - Y*29*sc;
            Vector2 b = P(new Vector2(arcs[i].x2, arcs[i].y2)) - Y*29*sc;
            float w = (2.2f + arcs[i].life * 18f) * sc;
            Line(a, b, w + 2.4f * sc, night);
            Line(a, b, w, arcs[i].color);
            if (!reduced) Glow(b, 12f * sc, 8f * sc, Fade(arcs[i].color, 0.65f));
        }
        if (slash > 0f)
        {
            Vector2 c = P(hero);
            float u = 1f - slash / 0.20f;
            float span = 2.35f * Mathf.Clamp01(u * 1.35f);
            float rx = 118f * sc;
            float ry = 86f * sc;
            Color ink = slashEl < 0 ? cyan : slashEl > 0 ? gold : bone;
            Ring(c, rx, ry, 11f * sc, night, slashAim - 1.18f, span);
            Ring(c, rx, ry, 5.5f * sc, Fade(ink, 1f - u * 0.85f), slashAim - 1.18f, span);
            Ring(c, rx * 0.72f, ry * 0.72f, 2.2f * sc, Fade(cream, 1f - u), slashAim - 1.05f, span * 0.92f);
        }
    }

    public void DrawGun(Vector2 center, float radians)
    {
        Boot();
        Gun g = Held();
        if (g == null) return;
        inkScale = Zoom();
        yaw = radians;
        if (g.ammo <= 0 && slash > 0f) yaw += (slash / 0.20f) * 1.35f - 0.55f;
        else if (!reduced) yaw -= Mathf.Sign(Mathf.Cos(radians)) * muzzle * muzzle * (g.id == 10 || g.id == 18 ? .042f : g.id == 2 || chargedShot ? .32f : .145f);
        float back = muzzle * Recoil(g.id) * (reduced ? .24f : chargedShot ? 1.5f : 1f);
        float cs = Mathf.Cos(yaw);
        float sn = Mathf.Sin(yaw);
        pen = new Vector2(center.x - cs * back * inkScale, center.y - sn * back * inkScale);
        if (ReprintActive)
        {
            inkScale = Mathf.Max(.68f,inkScale);
            float side=aim.x<0?-1:1;
            // Keep the sleeve rooted even while the barrel kicks or crosses vertical.
            float reach=6+17*Mathf.Clamp01(-Mathf.Sin(radians));
            pen=center+new Vector2(side*reach-cs*back*.34f, -sn*back*.34f)*inkScale;
            Line(center,pen,10*inkScale,night);
            Line(center,pen,6*inkScale,Hex("554435"));
            Line(center-Y*3*inkScale,pen-Y*3*inkScale,1.5f*inkScale,Hex("ba8c59"));
        }
        else if (!reduced)
        {
            float bob = Mathf.Sin(t * 2.3f) * 1.15f * inkScale;
            pen.y += bob;
        }
        if (g.ammo <= 0) DrawCutter();
        else DrawIron(g);
        if (flash > 0f && g.ammo > 0) DrawFlash(g.id, g.color);
    }

    public string GunName(int id)
    {
        if (id < 0 || id >= Book.Length) return "";
        return Book[id].name;
    }

    Gun Held()
    {
        if (pack == null || pack.Count == 0) return null;
        if (slot < 0 || slot >= pack.Count) slot = 0;
        return pack[slot];
    }

    Gun Make(int id)
    {
        Kind k = Book[id];
        Gun g = new Gun();
        g.id = id;
        g.max = k.ammo;
        g.ammo = k.ammo;
        g.name = k.name;
        g.color = inkBody[id];
        g.clip = k.mag > 0 ? (k.ammo < k.mag ? k.ammo : k.mag) : 0;
        g.load = 0f;
        return g;
    }

    void Maintain(float step)
    {
        if (pack == null) return;
        for (int i = 0; i < pack.Count; i++)
        {
            Gun g = pack[i];
            if (Book[g.id].mag <= 0) continue;
            if (g.load <= 0 && g.ammo > 0 && g.clip <= 0) g.load = Book[g.id].reload;
            if (g.load > 0f)
            {
                g.load -= step*(InRun&&station[3]>=1?1.19f:1);
                if (g.load <= 0f)
                {
                    g.load = 0f;
                    int mag = Book[g.id].mag;
                    g.clip = g.ammo < mag ? g.ammo : mag;
                    if (i == slot) Sound("snap");
                }
            }
        }
    }

    void Shoot(Gun g, int element)
    {
        int id = g.id;
        Kind k = Book[id];
        int el = Elem(!tryingGun&&hotChamber?1:element);
        if(!tryingGun)hotChamber=false;
        float n = k.dmg * Power(el)*(InRun&&station[3]>=2&&id<3?1.14f:1f);
        float a = Aim();
        if(!Has(1)||++hammerCount%5!=0)g.ammo--;
        if (g.ammo < 0) g.ammo = 0;
        if (k.mag > 0)
        {
            g.clip--;
            if (g.clip < 0) g.clip = 0;
        }
        if (k.mag > 0 && g.clip <= 0 && g.ammo > 0)
        {
            g.load = k.reload;
            cycle = 0f;
        }
        else cycle = Wait(id, el)*(Has(2)?.86f:1);
        kick = 1f;
        muzzle = 1f;
        flash = 0.06f;
        lastElement = el;
        chargedShot = id == 0 && ++g.hammer == 6;
        if (chargedShot) g.hammer = 0;
        Sound("shoot");
        LensFire(id,a,g.color);
        if (chargedShot) Sound("alarm");
        if (el != 0) Sound(el < 0 ? "ice" : "fire");
        Eject(id, a);
        if (!reduced)
        {
            if (id == 23) Shake(6f);
            else if (id == 6 || id == 16) Shake(3.4f);
            else if (id == 2 || id == 12 || chargedShot) Shake(2.45f);
        }
        Burst(hero + Dir(a) * 30f, el < 0 ? cyan : el > 0 ? gold : g.color, 4, 80f);
        if(id==7&&move.sqrMagnitude<.025f)n*=1.24f;
        Pattern(id, el, a, n, k);
        if(!tryingGun&&power[5]&&++octave>=7){
            octave=0;
            Shot(0,0,a,21,1600,10,1.2f,12,29);
            AddShock(hero.x,hero.y,78,gold);
        }
        if(id==6||id==12||id==16||id==23){
            AddShock(hero.x,hero.y,id==23?140:85,g.color);
        }
    }

    float Wait(int id, int el)
    {
        float gap = Book[id].gap * Rate(el);
        if (id != 10) return gap;
        float before = spin;
        spin = Mathf.Min(1f, spin + 0.093f);
        gap *= 1.41f - spin * 0.65f;
        if (before < 1f && spin >= 1f) Sound("charge");
        else if (before < 0.5f && spin >= 0.5f) Sound("charge");
        return gap;
    }

    void Pattern(int id, int el, float a, float n, Kind k)
    {
        Round s=null;
        switch (id)
        {
            case 0:
                if (chargedShot)
                {
                    s = Shot(id, el, a, n * 1.5f, 1610f, 13f, k.life, 0f, 34f);
                    if (s != null) { s.pierce = 2; s.side = 1; }
                    AddShock(hero.x, hero.y, 69f, gold);
                }
                else Shot(id, el, a, n, k.speed, k.radius, k.life, (alt & 1) == 0 ? -5f : 5f, 34f);
                alt++;
                break;
            case 1:
                s = Shot(id, el, a + ((alt & 1) == 0 ? -0.24f : 0.24f), n, k.speed, k.radius, k.life, 0f, 30f);
                if (s != null) s.side = (alt & 1) == 0 ? -1 : 1;
                alt++;
                break;
            case 2:
                for (int j = -4; j <= 4; j++)
                {
                    float sp = k.speed + 18f * (4 - (j < 0 ? -j : j));
                    float life = Mathf.Abs(j) <= 1 ? .68f : Mathf.Abs(j) == 2 ? .51f : k.life;
                    s = Shot(id, el, a + j * 0.045f, n, sp, k.radius, life, 0f, 26f);
                    if (s != null) s.side = j;
                }
                break;
            case 3:
                Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 36f);
                Queue(0.070f, n, el);
                Queue(0.140f, n, el);
                break;
            case 4:
                s = Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 32f);
                if (s != null) s.banks = 3;
                break;
            case 5:
                s = Shot(id, el, a, n, k.speed, k.radius, k.life, -13f, 32f);
                if (s != null) s.side = 1;
                s = Shot(id, el, a, n, k.speed, k.radius, k.life, 13f, 32f);
                if (s != null) s.side = 0;
                break;
            case 6:
                s=Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 36f);
                break;
            case 7:
                s = Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 40f);
                if (s != null) s.pierce = 10;
                break;
            case 8:
                s = Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 28f);
                if (s != null) s.pierce = 12;
                break;
            case 9:
                s = Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 30f);
                if (s != null) s.pierce = 8;
                break;
            case 10:
                Shot(id, el, a + Mathf.Sin(alt * 17f) * spin * 0.07f, n, k.speed, k.radius, k.life, (alt & 1) == 0 ? -2f : 2f, 30f);
                alt++;
                break;
            case 11:
                for (int side = -1; side <= 1; side += 2)
                {
                    s = Shot(id, el, a, n, k.speed, k.radius, k.life, side * 12f, 30f);
                    if (s != null) s.side = side;
                }
                break;
            case 12:
                s=Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 30f);
                break;
            case 13:
                s=Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 34f);
                break;
            case 14:
                s=Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 30f);
                break;
            case 15:
                for (int j = -1; j <= 1; j++)
                {
                    s = Shot(id, el, a - j * 0.09f, n, k.speed, k.radius, k.life, j * 16f, 24f);
                    if (s != null) s.side = j;
                }
                break;
            case 16:
                s=Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 28f);
                break;
            case 17:
                s = Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 30f);
                if (s != null) s.pierce = 5;
                break;
            case 18:
                s = Shot(id, el, a + Mathf.Sin(alt * 18f) * 0.09f, n, k.speed, 16f, k.life, 0f, 30f);
                if (s != null) s.pierce = 4;
                alt++;
                break;
            case 19:
                s=Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 34f);
                break;
            case 20:
                for (int j = 0; j < 2; j++)
                {
                    s = Shot(id, el, a + j * Mathf.PI, n, 420f, k.radius, k.life, 0f, 8f);
                    if (s == null) continue;
                    s.pierce = 4;
                    s.side = j == 0 ? 0 : 1;
                }
                break;
            case 21:
                for (int j = 0; j < 12; j++)
                {
                    s = Shot(id, el, a + j * (Mathf.PI / 6f), j == 0 ? n : n * 0.52f, k.speed, k.radius, k.life, 0f, 18f);
                    if (s != null) s.side = j;
                }
                break;
            case 22:
                for (int j = -1; j <= 1; j++)
                {
                    s = Shot(id, el, a + j * 0.11f, n, k.speed, k.radius, k.life, j * 14f, 26f);
                    if (s == null) continue;
                    s.side = j;
                    s.pierce = 6;
                }
                break;
            default:
                s=Shot(id, el, a, n, k.speed, k.radius, k.life, 0f, 34f);
                break;
        }
        FireCopy(a,s);
    }

    void Queue(float delay, float dmg, int el)
    {
        for (int i = 0; i < echoes.Length; i++)
        {
            if (echoes[i].on) continue;
            echoes[i].on = true;
            echoes[i].delay = delay;
            echoes[i].dmg = dmg;
            echoes[i].element = el;
            echoes[i].room = room;
            return;
        }
    }

    void TickEchoes(float step)
    {
        for (int i = 0; i < echoes.Length; i++)
        {
            if (!echoes[i].on) continue;
            if (echoes[i].room != room || roll >= 0f || Held()?.id != 3)
            {
                echoes[i].on = false;
                continue;
            }
            echoes[i].delay -= step;
            if (echoes[i].delay > 0f) continue;
            echoes[i].on = false;
            int el = echoes[i].element;
            Shot(3, el, Aim(), echoes[i].dmg, 1380f, 7f, 1.15f, 0f, 36f);
            kick = 1f;
            muzzle = 1f;
            flash = 0.04f;
            Sound("shot3");
            Eject(3, Aim());
        }
    }

    Round Shot(int id, int el, float angle, float dmg, float speed, float radius, float life, float offset, float origin)
    {
        Vector2 fwd = Dir(angle);
        Vector2 wing = Dir(angle + 1.5707963f);
        Vector2 p = hero + fwd * origin + wing * offset;
        return Emit(id, el, p.x, p.y, angle, dmg, speed, radius, life);
    }

    Round Emit(int id, int el, float x, float y, float angle, float dmg, float speed, float radius, float life)
    {
        Round s = null;
        int n = rounds.Length;
        for (int i = 0; i < n; i++)
        {
            cursor++;
            if (cursor >= n) cursor = 0;
            if (!rounds[cursor].on && !rounds[cursor].locked)
            {
                s = rounds[cursor];
                break;
            }
        }
        if (s == null) return null;
        s.on = true;
        s.child = false;
        s.print = null;
        s.payload = default;
        s.seek = false;
        s.returning = false;
        s.released = false;
        s.placed = false;
        s.locked = false;
        s.id = id;
        s.element = el;
        s.side = 0;
        s.pierce = 0;
        s.banks = 0;
        s.memN = 0;
        s.form = 0;
        s.x = x;
        s.y = y;
        s.x0 = x;
        s.y0 = y;
        s.x1 = x;
        s.y1 = y;
        s.x2 = x;
        s.y2 = y;
        s.a = angle;
        s.start = angle;
        s.vx = Mathf.Cos(angle) * speed;
        s.vy = Mathf.Sin(angle) * speed;
        s.dmg = dmg;
        s.speed = speed;
        s.radius = radius;
        s.life = life;
        s.age = 0f;
        s.next = 0f;
        s.arm = 0f;
        s.ax = x;
        s.ay = y;
        s.stuck = null;
        return s;
    }

    void TickRounds(float step)
    {
        for (int i = 0; i < rounds.Length; i++)
        {
            Round s = rounds[i];
            if (!s.on) continue;
            s.age += step;
            if (s.age > 8f)
            {
                s.on = false;
                continue;
            }
            if (s.form == 1)
            {
                Stuck(s, step);
                continue;
            }
            if (s.form == 2)
            {
                Fence(s, step);
                continue;
            }
            s.x2 = s.x1;
            s.y2 = s.y1;
            s.x1 = s.x0;
            s.y1 = s.y0;
            s.x0 = s.x;
            s.y0 = s.y;
            if (s.arm > 0f) s.arm -= step;
            Fly(s, step);
        }
    }

    void Fly(Round s, float step)
    {
        s.life -= step;
        s.placed = false;
        if (!SteerPattern(s, step)) return;
        float ox = s.x;
        float oy = s.y;
        if (!s.placed)
        {
            s.x += s.vx * step;
            s.y += s.vy * step;
        }
        if (!s.on) return;
        Touch(s, ox, oy, step);
        if (!s.on || s.form != 0) return;
        Walls(s, ox, oy);
        if (s.on && s.form == 0 && s.life <= 0f) Expire(s);
    }

    bool SteerPattern(Round s, float step)
    {
        int id = s.id;
        if (id == 9) s.radius = Mathf.Min(96f, 20f + s.age * 110f);
        if (id == 18) s.radius = 14f + s.age * 64f;
        if (id == 1 || id == 15 || s.seek)
        {
            float range = s.seek ? 820f : id == 15 ? 540f : 780f;
            float cone = s.seek ? 3.2f : id == 15 ? 1.6f : 2.35f;
            float rate = s.seek ? 13f : id == 15 ? 5.1f : 7.2f;
            Foe goal = Acquire(s, range, cone);
            float want;
            if (goal != null) want = Mathf.Atan2(goal.pos.y - s.y, goal.pos.x - s.x);
            else if (id == 15) want = s.start - s.side * 0.16f;
            else want = s.start;
            float spd = s.seek ? 460f : s.speed;
            Steer(s, want, rate, spd, step);
        }
        else if (id == 8 && !s.child)
        {
            if (!s.returning && s.age > 0.46f) BeginReturn(s);
            if (s.returning)
            {
                float dx = hero.x - s.x;
                float dy = hero.y - s.y;
                if (dx * dx + dy * dy < 36f * 36f)
                {
                    s.on = false;
                    return false;
                }
                Steer(s, Mathf.Atan2(dy, dx), 40f, 1140f, step);
            }
        }
        else if (id == 11)
        {
            s.a = s.start + Mathf.Cos(s.age * 22f) * 0.34f * s.side;
            s.vx = Mathf.Cos(s.a) * s.speed;
            s.vy = Mathf.Sin(s.a) * s.speed;
        }
        else if (id == 12 && !s.child)
        {
            float u = Mathf.Clamp01(1f - s.age * 1.74f);
            float v = s.speed * u * u;
            s.vx = Mathf.Cos(s.a) * v;
            s.vy = Mathf.Sin(s.a) * v;
            if (u <= 0.02f && Acquire(s, 118f, 4f) != null)
            {
                Blast(s, BlastRadius(12), true);
                return false;
            }
        }
        else if (id == 16 && !s.child && s.age > 0.16f)
        {
            Split(s);
            return false;
        }
        else if (id == 20 && !s.child && !s.released)
        {
            if (s.age < 0.63f)
            {
                float ang = s.start + s.age * 9.97f;
                float rad = Mathf.Clamp01(s.age * 9f) * 112f;
                float nx = hero.x + Mathf.Cos(ang) * rad;
                float ny = hero.y + Mathf.Sin(ang) * rad;
                s.a = ang + 1.5707963f;
                float denom = step > 0.00001f ? step : 0.00001f;
                s.vx = (nx - s.x) / denom;
                s.vy = (ny - s.y) / denom;
                s.x = nx;
                s.y = ny;
                s.placed = true;
            }
            else
            {
                s.released = true;
                s.memN = 0;
                float aim = Aim();
                s.a = aim + (Mathf.Cos(s.start - aim) > 0f ? -0.04f : 0.04f);
                s.speed = 1120f;
                s.vx = Mathf.Cos(s.a) * s.speed;
                s.vy = Mathf.Sin(s.a) * s.speed;
                if (s.life < 0.95f) s.life = 0.95f;
            }
        }
        return s.on;
    }

    void Steer(Round s, float want, float rate, float speed, float step)
    {
        float max = rate * step;
        s.a += Mathf.Clamp(Turn(s.a, want), -max, max);
        s.vx = Mathf.Cos(s.a) * speed;
        s.vy = Mathf.Sin(s.a) * speed;
    }

    void Touch(Round s, float ox, float oy, float step)
    {
        if (!s.on || s.form != 0) return;
        if (s.arm > 0f) return;
        if (foes == null) return;
        for (int i = 0; i < foes.Count; i++)
        {
            if (!s.on || s.form != 0) return;
            Foe f = foes[i];
            if (f == null || f.dead || f.hp <= 0f) continue;
            if (Remembered(s, f)) continue;
            if (!Segment(ox, oy, s.x, s.y, f, s.radius)) continue;
            OnFoe(s, f, step);
        }
    }

    void OnFoe(Round s, Foe f, float step)
    {
        if (!s.on || f == null) return;
        int id = s.child ? -1 : s.id;
        if (id == 16)
        {
            Split(s);
            return;
        }
        if (id == 6 || id == 12 || id == 23)
        {
            Blast(s, BlastRadius(id), true);
            return;
        }
        if (id == 14)
        {
            Stick(s, f);
            return;
        }
        if (id == 19)
        {
            Hit(f, s.dmg * 0.69f, s.element);
            Sound("hit");
            Plant(s);
            return;
        }
        if(id!=17)UnpackRound(s,f);
        Hit(f, s.dmg, s.element);
        if (f.dead && !f.boss && id >= 0) FinishRound(s, f);
        if (id == 5 && !f.boss && !f.dead && f.guard <= 0)
        {
            f.vel = Vector2.zero;
            f.state = Stun;
            f.timer = .19f;
        }
        if (id == 13) Chain(s, f);
        bool fan = s.id == 2 || s.id == 15 || s.id == 21;
        bool quiet = s.child || s.id == 10 || s.id == 18;
        if (!quiet && (!fan || s.side == 0))
        {
            Sound("hit");
            Burst(f.pos, Tone(s), 4, 120f);
        }
        if (s.id == 7) AddArc(s.x, s.y, f.pos.x, f.pos.y, Tone(s));
        if (s.pierce > 0)
        {
            s.pierce--;
            Remember(s, f);
            if (s.id == 17)
            {
                Foe next = Acquire(s, 540f, 3.4f);
                if (next == null) s.on = false;
                else Steer(s, Mathf.Atan2(next.pos.y - s.y, next.pos.x - s.x), 80f, 1160f, step);
                UnpackRound(s,f);
            }
        }
        else s.on = false;
    }

    void Chain(Round s, Foe first)
    {
        for (int i = 0; i < near.Length; i++)
        {
            near[i] = null;
            nearD[i] = 1e9f;
        }
        if (foes == null) return;
        for (int i = 0; i < foes.Count; i++)
        {
            Foe f = foes[i];
            if (f == null || f == first || f.dead || f.hp <= 0f) continue;
            float dx = f.pos.x - first.pos.x;
            float dy = f.pos.y - first.pos.y;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > 390f + f.r) continue;
            for (int k = 0; k < near.Length; k++)
            {
                if (dist >= nearD[k]) continue;
                for (int j = near.Length - 1; j > k; j--)
                {
                    near[j] = near[j - 1];
                    nearD[j] = nearD[j - 1];
                }
                near[k] = f;
                nearD[k] = dist;
                break;
            }
        }
        float px = first.pos.x;
        float py = first.pos.y;
        Color c = Tone(s);
        for (int k = 0; k < near.Length; k++)
        {
            if (near[k] == null) break;
            Remember(s, near[k]);
            Hit(near[k], s.dmg * 0.88f, s.element);
            AddArc(px, py, near[k].pos.x, near[k].pos.y, c);
            px = near[k].pos.x;
            py = near[k].pos.y;
        }
    }

    void Walls(Round s, float ox, float oy)
    {
        if (!s.on || s.form != 0 || s.locked) return;
        if (s.id == 20 && !s.released) return;
        if (s.arm > 0f) return;
        Vector2 p = new Vector2(s.x, s.y);
        bool edge = !Floor(p, 1f);
        bool box = ShotWall(p, s.banks > 0 ? s.dmg * 0.45f : s.dmg);
        if (!edge && !box) return;
        bool boom = !s.child && (s.id == 6 || s.id == 12 || s.id == 14 || s.id == 23);
        if (boom)
        {
            Blast(s, BlastRadius(s.id), !box);
            return;
        }
        if (!s.child && s.id == 19)
        {
            Plant(s);
            return;
        }
        if (!s.child && s.id == 8 && !s.returning && edge && !box)
        {
            s.x = ox;
            s.y = oy;
            BeginReturn(s);
            return;
        }
        if (!s.child && s.id == 4 && s.banks > 0 && s.life > 0f)
        {
            Bounce(s, edge, ox, oy);
            UnpackRound(s);
            return;
        }
        if (!s.child && s.id == 16)
        {
            Split(s);
            return;
        }
        UnpackRound(s);
        s.on = false;
    }

    void Bounce(Round s, bool edge, float ox, float oy)
    {
        s.banks--;
        s.dmg *= 1.55f;
        if (!edge) s.a += Mathf.PI;
        else
        {
            bool outX = !Floor(new Vector2(s.x, oy), 1f);
            bool outY = !Floor(new Vector2(ox, s.y), 1f);
            if (outX && !outY) s.a = Mathf.PI - s.a;
            else if (outY && !outX) s.a = -s.a;
            else s.a += Mathf.PI;
        }
        Foe goal = Acquire(s, 460f, 1.15f);
        if (goal != null) s.a = Mathf.Atan2(goal.pos.y - s.y, goal.pos.x - s.x);
        s.vx = Mathf.Cos(s.a) * s.speed;
        s.vy = Mathf.Sin(s.a) * s.speed;
        s.x = ox + Mathf.Cos(s.a) * 10f;
        s.y = oy + Mathf.Sin(s.a) * 10f;
        s.arm = 0.07f;
        Sound("clang");
        AddShock(s.x, s.y, 30f, Tone(s));
        Burst(new Vector2(s.x, s.y), Tone(s), 5, 90f);
    }

    void Expire(Round s)
    {
        if (!s.on || s.form != 0) return;
        if (s.child)
        {
            s.on = false;
            return;
        }
        if (s.id == 6 || s.id == 12 || s.id == 14 || s.id == 23)
        {
            Blast(s, BlastRadius(s.id), true);
            return;
        }
        if (s.id == 19)
        {
            Plant(s);
            return;
        }
        if (s.id == 16)
        {
            Split(s);
            return;
        }
        UnpackRound(s);
        s.on = false;
    }

    void Blast(Round s, float radius, bool punchWall)
    {
        if (!s.on && s.locked) return;
        UnpackRound(s);
        LightPulse(new Vector2(s.x,s.y),Tone(s),radius*2.35f,.29f);
        s.on = false;
        s.locked = true;
        float scale = s.element > 0 ? 1.08f : s.element < 0 ? 0.92f : 1f;
        float r = radius * scale;
        Vector2 p = new Vector2(s.x, s.y);
        Color c = Tone(s);
        Boom(p, c, r);
        Burst(p, c, 14, 260f);
        if (!reduced) Shake(Mathf.Clamp(r * 0.028f, 2f, 8f));
        Sound(s.id == 14 ? "snap" : "blast");
        AddShock(s.x, s.y, r, c);
        bool fatal = false;
        if (foes != null)
        {
            for (int i = 0; i < foes.Count; i++)
            {
                Foe f = foes[i];
                if (f == null || f.dead || f.hp <= 0f) continue;
                float dx = f.pos.x - s.x;
                float dy = f.pos.y - s.y;
                float reach = r + f.r;
                if (dx * dx + dy * dy <= reach * reach)
                {
                    Hit(f, s.dmg, s.element);
                    if (f.dead && !f.boss) fatal = true;
                }
            }
        }
        if (fatal && s.id == 6) SpillCoffee(p, s.element);
        if (fatal && s.id == 14) { Sweep(p, r); AddShock(p.x, p.y, r * .65f, cyan); }
        if (punchWall) ShotWall(p, s.dmg);
        if (s.id == 6 || s.id == 12 || s.id == 23) Sweep(p, r);
        if (s.id == 23 && !s.child) SeedNova(s);
        s.locked = false;
    }

    void SeedNova(Round s)
    {
        for (int i = 0; i < 8; i++)
        {
            float ang = s.a + (i - 3.5f) * 0.62f;
            Round c = Emit(s.id, s.element, s.x, s.y, ang, s.dmg * 0.14f, 460f, 8f, 1.45f);
            if (c == null) return;
            c.child = true;
            c.seek = true;
            c.arm = 0.06f;
            c.side = i;
        }
    }

    void Split(Round s)
    {
        if (!s.on) return;
        UnpackRound(s);
        s.on = false;
        s.locked = true;
        Color c = Tone(s);
        Burst(new Vector2(s.x, s.y), c, 8, 150f);
        AddShock(s.x, s.y, 42f, c);
        Sound("blast");
        for (int i = 0; i < 7; i++)
        {
            float ang = s.a + (i - 3) * 0.05f;
            Round c1 = Emit(s.id, s.element, s.x, s.y, ang, s.dmg * 0.42f, 1000f, 8f, 1.05f);
            if (c1 == null) break;
            c1.child = true;
            c1.side = i - 3;
        }
        s.locked = false;
    }

    void Stick(Round s, Foe f)
    {
        s.form = 1;
        s.stuck = f;
        s.life = 0.46f;
        s.vx = 0f;
        s.vy = 0f;
        s.x = f.pos.x;
        s.y = f.pos.y;
        Sound("snap");
    }

    void Stuck(Round s, float step)
    {
        s.life -= step;
        Foe f = s.stuck;
        if (f != null && !f.dead && f.hp > 0f)
        {
            s.x = f.pos.x;
            s.y = f.pos.y;
        }
        bool gone = f == null || f.dead || f.hp <= 0f;
        if (s.life <= 0f || gone) Blast(s, BlastRadius(14), true);
    }

    void Plant(Round s)
    {
        UnpackRound(s);
        s.form = 2;
        s.ax = hero.x;
        s.ay = hero.y;
        s.life = 1.30f;
        s.next = 0.02f;
        s.vx = 0f;
        s.vy = 0f;
        Sound("laser");
        Burst(new Vector2(s.x, s.y), Tone(s), 6, 90f);
    }

    void Fence(Round s, float step)
    {
        s.life -= step;
        s.next -= step;
        int guard = 0;
        while (s.next <= 0f && s.on && guard < 4)
        {
            guard++;
            s.next += 0.18f;
            ZapLine(s);
        }
        if (s.life <= 0f) s.on = false;
    }

    void ZapLine(Round s)
    {
        if (foes == null) return;
        float dx = s.x - s.ax;
        float dy = s.y - s.ay;
        float len2 = dx * dx + dy * dy;
        for (int i = 0; i < foes.Count; i++)
        {
            Foe f = foes[i];
            if (f == null || f.dead || f.hp <= 0f) continue;
            float u = 0f;
            if (len2 > 1f)
            {
                u = ((f.pos.x - s.ax) * dx + (f.pos.y - s.ay) * dy) / len2;
                if (u < 0f) u = 0f;
                else if (u > 1f) u = 1f;
            }
            float px = s.ax + dx * u;
            float py = s.ay + dy * u;
            float ex = f.pos.x - px;
            float ey = f.pos.y - py;
            float reach = f.r + 12f;
            if (ex * ex + ey * ey <= reach * reach) Hit(f, s.dmg * 0.39f, s.element);
        }
    }

    void BeginReturn(Round s)
    {
        if (s.returning) return;
        s.returning = true;
        s.memN = 0;
        if (s.life < 0.9f) s.life = 0.9f;
    }

    void Slash(int element)
    {
        int el = Elem(!tryingGun&&hotChamber?1:element);
        if(!tryingGun)hotChamber=false;
        slash = 0.20f;
        slashCd = 0.38f;
        slashAim = Aim();
        slashEl = el;
        kick = 1f;
        muzzle = 1f;
        Sound("snap");
        if (!reduced) Shake(3.2f);
        int caught = 0;
        if (foes != null)
        {
            for (int i = 0; i < foes.Count; i++)
            {
                Foe f = foes[i];
                if (f == null || f.dead || f.hp <= 0f) continue;
                float dx = f.pos.x - hero.x;
                float dy = f.pos.y - hero.y;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist > 128f + f.r) continue;
                float ang = dist < 0.001f ? slashAim : Mathf.Atan2(dy, dx);
                if (Mathf.Abs(Turn(slashAim, ang)) > 1.15f) continue;
                Hit(f, 28f * Power(el), el);
                f.vel += Dir(slashAim) * 220f;
                caught++;
            }
        }
        Vector2 mid = hero + Dir(slashAim) * 96f;
        Sweep(mid, 74f);
        Sweep(hero + Dir(slashAim + 0.55f) * 80f, 48f);
        Sweep(hero + Dir(slashAim - 0.55f) * 80f, 48f);
        if (ShotWall(mid, 34f)) caught++;
        Burst(mid, el < 0 ? cyan : el > 0 ? gold : bone, 7, 140f);
        if (caught > 0) Sound("hit");
    }

    Foe Acquire(Round s, float range, float cone)
    {
        Foe best = null;
        float score = 1e12f;
        if (foes == null) return null;
        for (int i = 0; i < foes.Count; i++)
        {
            Foe f = foes[i];
            if (f == null || f.dead || f.hp <= 0f) continue;
            if (Remembered(s, f)) continue;
            float dx = f.pos.x - s.x;
            float dy = f.pos.y - s.y;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > range + f.r) continue;
            float off = Mathf.Abs(Turn(s.a, Mathf.Atan2(dy, dx)));
            if (off > cone) continue;
            float sc = dist + off * 43f;
            if (sc < score)
            {
                score = sc;
                best = f;
            }
        }
        return best;
    }

    bool Remembered(Round s, Foe f)
    {
        for (int i = 0; i < s.memN; i++) if (s.mem[i] == f) return true;
        return false;
    }

    void Remember(Round s, Foe f)
    {
        if (Remembered(s, f)) return;
        if (s.memN >= s.mem.Length)
        {
            s.on = false;
            return;
        }
        s.mem[s.memN++] = f;
    }

    static bool Segment(float x0, float y0, float x1, float y1, Foe f, float radius)
    {
        float dx = x1 - x0;
        float dy = y1 - y0;
        float fx = f.pos.x - x0;
        float fy = f.pos.y - y0;
        float len2 = dx * dx + dy * dy;
        float u = len2 < 0.0001f ? 0f : (fx * dx + fy * dy) / len2;
        if (u < 0f) u = 0f;
        else if (u > 1f) u = 1f;
        float px = x0 + dx * u;
        float py = y0 + dy * u;
        float ex = f.pos.x - px;
        float ey = f.pos.y - py;
        float reach = f.r + radius;
        return ex * ex + ey * ey <= reach * reach;
    }

    void AddShock(float x, float y, float r, Color c)
    {
        int slot = 0;
        float life = 999f;
        for (int i = 0; i < shocks.Length; i++)
        {
            if (!shocks[i].on)
            {
                slot = i;
                break;
            }
            if (shocks[i].life < life)
            {
                life = shocks[i].life;
                slot = i;
            }
        }
        shocks[slot].on = true;
        shocks[slot].x = x;
        shocks[slot].y = y;
        shocks[slot].r = r;
        shocks[slot].life = 0.36f;
        shocks[slot].max = 0.36f;
        shocks[slot].color = c;
    }

    void AddArc(float x, float y, float x2, float y2, Color c)
    {
        int slot = 0;
        float life = 999f;
        for (int i = 0; i < arcs.Length; i++)
        {
            if (!arcs[i].on)
            {
                slot = i;
                break;
            }
            if (arcs[i].life < life)
            {
                life = arcs[i].life;
                slot = i;
            }
        }
        arcs[slot].on = true;
        arcs[slot].x = x;
        arcs[slot].y = y;
        arcs[slot].x2 = x2;
        arcs[slot].y2 = y2;
        arcs[slot].life = 0.12f;
        arcs[slot].color = c;
    }

    void TickShocks(float step)
    {
        for (int i = 0; i < shocks.Length; i++)
        {
            if (!shocks[i].on) continue;
            shocks[i].life -= step;
            if (shocks[i].life <= 0f) shocks[i].on = false;
        }
    }

    void TickArcs(float step)
    {
        for (int i = 0; i < arcs.Length; i++)
        {
            if (!arcs[i].on) continue;
            arcs[i].life -= step;
            if (arcs[i].life <= 0f) arcs[i].on = false;
        }
    }

    float Aim()
    {
        if (aim.sqrMagnitude > 0.0001f) lastAim = Angle(aim);
        return lastAim;
    }

    static int Elem(int element)
    {
        if (element < 0) return -1;
        if (element > 0) return 1;
        return 0;
    }

    static float Power(int element)
    {
        if (element < 0) return 0.88f;
        if (element > 0) return 1.14f;
        return 1f;
    }

    static float Rate(int element)
    {
        if (element < 0) return 1.15f;
        if (element > 0) return 1.10f;
        return 1f;
    }

    static float BlastRadius(int id)
    {
        if (id == 6) return 152f;
        if (id == 12) return 170f;
        if (id == 14) return 114f;
        if (id == 23) return 190f;
        return 120f;
    }

    static float Recoil(int id)
    {
        if (id == 6 || id == 23 || id == 12) return 16f;
        if (id == 2 || id == 16 || id == 20) return 11f;
        if (id == 10 || id == 18) return 3.5f;
        return 8f;
    }

    float Zoom()
    {
        return zoom > 0.05f ? zoom : 1f;
    }

    Color Tone(Round s)
    {
        if (s.element < 0) return Mix(inkBody[s.id], cyan, 0.75f);
        if (s.element > 0) return Mix(inkBody[s.id], (s.side & 1) == 0 ? gold : red, 0.72f);
        if (s.id == 21) return confetti[s.side % 6];
        return inkBody[s.id];
    }

    Color TrimOf(Round s)
    {
        if (s.element < 0) return mint;
        if (s.element > 0) return gold;
        return inkTrim[s.id];
    }

    static Color Mix(Color a, Color b, float t)
    {
        return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, 1f);
    }

    static float Turn(float from, float to)
    {
        float d = (to - from + Mathf.PI) % (Mathf.PI * 2f);
        if (d < 0f) d += Mathf.PI * 2f;
        return d - Mathf.PI;
    }

    void DrawRound(Round s, float sc)
    {
        if (s.form == 2)
        {
            DrawFence(s, sc);
            return;
        }
        Color c = Tone(s);
        Color e = TrimOf(s);
        // Contacts stay in the street plane. Paint the whole tracer at wrist
        // height, dropping only the mines to the ground as they come to rest.
        Vector2 height = Y * (s.payload != default ? 0 : s.id == 12 ? 29f*Mathf.Clamp01(1-s.age/.48f) : 29f) * sc;
        Vector2 head = P(new Vector2(s.x, s.y)) - height;
        if(s.print!=null){
            Glow(head,61*sc,56*sc,Fade(cyan,.44f));
            float r=(s.id==12?32:25)*sc,turn=reduced?0:s.age*3;
            for(int j=0;j<3;j++)Ring(head,r,r*.83f,2,cyan,turn+j*2*Mathf.PI/3,1.05f);
        }
        if (s.form == 0)
        {
            Vector2 tail = P(new Vector2(s.x2, s.y2)) - height;
            Vector2 mid = P(new Vector2(s.x0, s.y0)) - height;
            Line(tail, head, (s.radius > 12f ? 7f : 4.5f) * sc, night);
            Line(mid, head, 2.1f * sc, Fade(c, 0.82f));
        }
        pen = head;
        yaw = Mathf.Atan2(.645f * Mathf.Sin(s.a), Mathf.Cos(s.a));
        inkScale = sc;
        if (s.payload != default) DrawBody(s, head, sc);
        else if (s.form == 1 || s.id == 12) DrawLiveMine(s, c, e);
        else DrawHead(s, c, e);
    }

    void DrawFence(Round s, float sc)
    {
        inkScale = sc;
        Vector2 a = P(new Vector2(s.ax, s.ay));
        Vector2 b = P(new Vector2(s.x, s.y));
        Color c = Tone(s);
        Line(a, b, 9f * sc, night);
        Line(a, b, 3.6f * sc, c);
        float wob = Mathf.Sin(t * 42f + s.x) * 7f * sc;
        Vector2 m = new Vector2((a.x + b.x) * 0.5f + wob, (a.y + b.y) * 0.5f + Mathf.Cos(t * 35f) * 5f * sc);
        Line(a, m, 1.8f * sc, bone);
        Line(m, b, 1.8f * sc, bone);
        BeadScreen(a, 5f * sc, gold);
        BeadScreen(b, 7f * sc, c);
        if (!reduced) Glow(b, 16f * sc, 12f * sc, Fade(c, 0.75f));
    }

    void DrawHead(Round s, Color c, Color e)
    {
        if (s.id == 0 && s.side == 1)
        {
            Stroke(-54, 0, 3, 0, 7, gold);
            Stroke(-33, 0, 5, 0, 3, bone);
            ArcRing(0, 0, 7, 14, 3, gold, 0, Mathf.PI * 2);
            return;
        }
        switch (s.id)
        {
            case 1:
                Wedge(-16f, -12f, 14f, 0f, -12f, 10f, bone);
                Wedge(-6f, -4f, 16f, 0f, -2f, 8f, c);
                break;
            case 2:
            case 10:
                Block(-14f, 0f, 22f, s.id == 10 ? 3f : 5f, c);
                Stroke(-12f, 0f, 8f, 0f, 1.3f, bone);
                break;
            case 4:
            case 17:
                Bead(0f, 0f, s.radius * 0.85f, c);
                Bead(0f, 0f, s.radius * 0.4f, bone);
                Spark(0f, 0f, s.radius * 0.55f, e);
                break;
            case 5:
                Block(-12f, 0f, 20f, 5f, bone);
                Stroke(-14f, -4f, -14f, 4f, 2.4f, c);
                break;
            case 6:
                // A flying demitasse, saucer and all.
                if (!reduced) Glow(pen, 31*inkScale, 24*inkScale, Fade(c,.52f));
                Stroke(-31, 0, -7, 0, 5, c);
                yaw += reduced ? 0 : s.age*10;
                ArcRing(10, -2, 8, 7, 3, bone, -2, 4);
                Block(0, 0, 21, 17, bone);
                Block(0, -8, 24, 6, coal);
                Stroke(-7, -8, 7, -8, 2, c);
                Block(0, 10, 32, 3, bone);
                break;
            case 7:
                Stroke(-70f, 0f, 8f, 0f, 5f, c);
                Stroke(-40f, 0f, 6f, 0f, 1.6f, bone);
                if (!reduced) Glow(pen, 12f * inkScale, 6f * inkScale, Fade(c, 0.7f));
                break;
            case 8:
                ArcRing(0f, 0f, 16f, 16f, 5f, c, yaw + t * 8f, 3.4f);
                break;
            case 9:
                for (int i = 0; i < 3; i++)
                {
                    float reach = s.radius * (.86f - i * .13f);
                    ArcRing(-reach - 16*i, 0, reach, reach, i==0?5:3, i==0?bone:gold, yaw-1.06f, 2.12f);
                }
                break;
            case 13:
                Stroke(-28f, -3f, 4f, 2f, 2.4f, c);
                Stroke(-20f, 4f, 6f, -2f, 1.6f, bone);
                Spark(2f, 0f, 7f, e);
                break;
            case 16:
                Spark(0f, 0f, s.child ? 6f : 9f, c);
                break;
            case 18:
                if (!reduced) Glow(pen, (10f + s.radius) * inkScale, (8f + s.radius * 0.6f) * inkScale, Fade(c, 0.55f));
                Bead(0f, 0f, 6f + s.age * 10f, Fade(bone, 0.9f));
                break;
            case 20:
                Bead(0f, 0f, 8f, c);
                Oval(pen, 16f * inkScale, 5f * inkScale, night, yaw + s.age * 6f);
                Oval(pen, 14f * inkScale, 3.4f * inkScale, e, yaw + s.age * 6f);
                break;
            case 21:
                Block(-6f, 0f, 14f, 9f, c);
                Stroke(-4f, 2f, 5f, -2f, 1.3f, bone);
                break;
            case 22:
                Bead(0,0,15,bone);
                for(int i=0;i<8;i++){
                    float a=i*Mathf.PI/4+(reduced?0:s.age*15);
                    Wedge(12*Mathf.Cos(a),12*Mathf.Sin(a),20*Mathf.Cos(a+.58f),20*Mathf.Sin(a+.58f),11*Mathf.Cos(a+.82f),11*Mathf.Sin(a+.82f),bone);
                }
                Bead(0,0,8,steel);Bead(0,0,3,gold);
                break;
            case 23:
                if (!reduced && !s.child) Glow(pen, 28f * inkScale, 22f * inkScale, Fade(c, 0.55f));
                if (s.child) Spark(0,0,7,bone);
                else {
                    for (int i=0;i<12;i++) {
                        float a=i*Mathf.PI/6+(reduced?0:s.age*3);
                        Wedge(16*Mathf.Cos(a),16*Mathf.Sin(a),29*Mathf.Cos(a+.31f),29*Mathf.Sin(a+.31f),16*Mathf.Cos(a+.42f),16*Mathf.Sin(a+.42f),c);
                    }
                    Bead(0,0,18,bone);Bead(0,0,14,night);
                }
                break;
            default:
                Block(-10f, 0f, 18f, 6f, c);
                Bead(6f, 0f, 3.2f, bone);
                break;
        }
    }

    void DrawLiveMine(Round s, Color c, Color e)
    {
        float arm = s.form == 1 ? 1f - Mathf.Clamp01(s.life / 0.46f) : Mathf.Clamp01(s.age / 0.58f);
        if (s.id == 12 && s.age > 0.5f && !reduced) Glow(pen, 18f * inkScale, 14f * inkScale, Fade(c, 0.45f));
        Bead(0f, 0f, 11f, coal);
        Bead(0f, 0f, 8f, c);
        ArcRing(0f, 0f, 12f, 12f, 2f, bone, yaw, 6.283185f * arm);
        for (int i = 0; i < 4; i++)
        {
            float ang = i * 1.5708f;
            float ox = Mathf.Cos(ang) * 12f;
            float oy = Mathf.Sin(ang) * 12f;
            Block(ox, oy, 4f, 5f, e);
        }
    }

    void DrawCutter()
    {
        Block(16f, 2f, 46f, 10f, steel);
        Block(6f, 14f, 16f, 22f, coal);
        Wedge(36f, -8f, 64f, 1f, 36f, 10f, bone);
        Glint(10f, -2f, 22f);
        Bead(18f, 2f, 3f, red);
    }

    void Block(float x, float y, float w, float h, Color c)
    {
        RectFill(At(x, y), (w + 3.2f) * inkScale, (h + 3.2f) * inkScale, night, yaw);
        RectFill(At(x, y), w * inkScale, h * inkScale, c, yaw);
    }

    void Bead(float x, float y, float r, Color c)
    {
        Oval(At(x, y), (r + 1.8f) * inkScale, (r + 1.8f) * inkScale, night, yaw);
        Oval(At(x, y), r * inkScale, r * inkScale, c, yaw);
    }

    void BeadScreen(Vector2 p, float r, Color c)
    {
        Oval(p, r + 1.8f * inkScale, r + 1.8f * inkScale, night, 0f);
        Oval(p, r, r, c, 0f);
    }

    void Stroke(float x0, float y0, float x1, float y1, float w, Color c)
    {
        Line(At(x0, y0), At(x1, y1), (w + 2.3f) * inkScale, night);
        Line(At(x0, y0), At(x1, y1), w * inkScale, c);
    }

    void Wedge(float x0, float y0, float x1, float y1, float x2, float y2, Color c)
    {
        float cx = (x0 + x1 + x2) / 3f;
        float cy = (y0 + y1 + y2) / 3f;
        const float k = 1.2f;
        Tri(At(cx + (x0 - cx) * k, cy + (y0 - cy) * k), At(cx + (x1 - cx) * k, cy + (y1 - cy) * k), At(cx + (x2 - cx) * k, cy + (y2 - cy) * k), night);
        Tri(At(x0, y0), At(x1, y1), At(x2, y2), c);
    }

    void Glint(float x, float y, float w)
    {
        Line(At(x, y), At(x + w, y), 1.5f * inkScale, Fade(bone, 0.92f));
    }

    void Spark(float x, float y, float r, Color c)
    {
        Star(At(x, y), (r + 2f) * inkScale, night, yaw);
        Star(At(x, y), r * inkScale, c, yaw);
    }

    void ArcRing(float x, float y, float rx, float ry, float thick, Color c, float start, float span)
    {
        Vector2 p = At(x, y);
        Ring(p, (rx + 2f) * inkScale, (ry + 2f) * inkScale, (thick + 3f) * inkScale, night, start, span);
        Ring(p, rx * inkScale, ry * inkScale, thick * inkScale, c, start, span);
    }

    Vector2 At(float x, float y)
    {
        float c = Mathf.Cos(yaw);
        float s = Mathf.Sin(yaw);
        return new Vector2(pen.x + (x * c - y * s) * inkScale, pen.y + (x * s + y * c) * inkScale);
    }
}
