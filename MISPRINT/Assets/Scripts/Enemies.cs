using UnityEngine;

// Foes and both bosses. plates == 3 eases patterns. A rolling hero who crosses a glider
// gains one ink and nothing else. Boss phase 0/1/2 follows health thirds for the host Hit gate.
public partial class Misprint
{
    const float Tau = 6.2831853f;
    const float HeroSpeed = 366f;
    const float HeroR = 18f;
    const int Idle = 0, Wind = 1, Act = 2, Recover = 3, Stun = 4, Tool = 5;
    const int Slots = 40;

    struct Brain
    {
        public bool boot, walled;
        public float side, wind, traveled, length, run, life;
        public float aim, aim2, dueA, dueB, dueC;
        public float half, radius, speed, spread, curve, notch;
        public int attack, beat, mask, lanes, cycle, locked;
        public Vector2 from, to, dir;
    }

    struct Ribbon
    {
        public Vector2 a, b;
        public float until;
        public bool on;
    }

    static readonly int[] Hound0 = { 0, 1, 2 };
    static readonly int[] Hound1 = { 2, 0, 3, 1 };
    static readonly int[] Hound2 = { 0, 3, 5, 2 };
    static readonly int[] Edit0 = { 0, 3, 1, 2 };
    static readonly int[] Edit1 = { 4, 3, 1, 2 };
    static readonly int[] Edit2 = { 6, 2, 0, 1 };

    static Foe[] mindFoe = new Foe[Slots];
    static Brain[] minds = new Brain[Slots];
    static Ribbon[] ribbons = new Ribbon[14];
    static int ribbonRoom = -9999;
    static float swept = -999f;

    bool Dual() { return plates == 3; }

    int Stage(Foe f)
    {
        float m = f.max > 1f ? f.max : 1f;
        float u = f.hp / m;
        if (u > 0.66f) return 0;
        if (u > 0.33f) return 1;
        return 2;
    }

    void FreshRoom()
    {
        if (ribbonRoom != room)
        {
            ribbonRoom = room;
            for (int i = 0; i < ribbons.Length; i++) ribbons[i].on = false;
        }
        if (swept == t) return;
        swept = t;
        int n = foes == null ? 0 : foes.Count;
        for (int i = 0; i < mindFoe.Length; i++)
        {
            Foe s = mindFoe[i];
            if (s == null) continue;
            bool live = false;
            for (int k = 0; k < n; k++) if (foes[k] == s) { live = true; break; }
            if (!live) mindFoe[i] = null;
        }
    }

    int Slot(Foe f)
    {
        int free = -1;
        for (int i = 0; i < mindFoe.Length; i++)
        {
            if (mindFoe[i] == f) return i;
            if (free < 0 && mindFoe[i] == null) free = i;
        }
        if (free < 0) free = 0;
        mindFoe[free] = f;
        minds[free] = default;
        return free;
    }

    void Boot(Foe f, ref Brain b)
    {
        FreshRoom();
        if (b.boot) return;
        b.boot = true;
        b.side = Rand(0f, 1f) < 0.5f ? -1f : 1f;
        if (f.pins == null) f.pins = new System.Collections.Generic.List<Vector2>(16);
        else if (f.pins.Capacity < 16) f.pins.Capacity = 16;
        if (f.r < 1f)
        {
            if (f.kind == 'c') f.r = 24f;
            else if (f.kind == 'j') f.r = 30f;
            else if (f.kind == 'b') f.r = 23f;
            else if (f.kind == 'r') f.r = 36f;
            else if (f.kind == 's') f.r = 28f;
            else if (f.kind == 'm') f.r = 30f;
            else if (f.kind == 'q') { f.r = 162f; f.boss = true; }
            else if (f.kind == 'k') { f.r = 208f; f.boss = true; }
        }
        if (f.hp < 1f && f.max < 1f)
        {
            if (f.kind == 'c') f.hp = f.max = 54f;
            else if (f.kind == 'j') f.hp = f.max = 76f;
            else if (f.kind == 'b') f.hp = f.max = 32f;
            else if (f.kind == 'r') f.hp = f.max = 108f;
            else if (f.kind == 's') f.hp = f.max = 70f;
            else if (f.kind == 'm') f.hp = f.max = 74f;
            else if (f.kind == 'q') f.hp = f.max = 1850f;
            else if (f.kind == 'k') f.hp = f.max = 2700f;
        }
        if (f.max < f.hp) f.max = f.hp;
        if (f.kind == 'j' && f.guard == 0) f.guard = 1;
        if (f.kind == 'r' && f.guard == 0) f.guard = 2;
        if (f.kind == 'q' || f.kind == 'k') f.boss = true;
        if (f.boss) f.phase = Stage(f);
    }

    static bool Bit(int mask, int i) { return (mask & (1 << i)) != 0; }
    static int SetBit(int mask, int i) { return mask | (1 << i); }

    float Wrap(float a) { return Mathf.Repeat(a + Mathf.PI, Tau) - Mathf.PI; }

    bool InNotch(float a, float center, float half) { return Mathf.Abs(Wrap(a - center)) < half; }

    float Ang(Vector2 v)
    {
        if (v.sqrMagnitude < 0.0001f) return 0f;
        return Angle(v);
    }

    Vector2 Unit(Vector2 v)
    {
        float m = v.magnitude;
        if (m < 0.0001f) return Vector2.right;
        return v / m;
    }

    Vector2 Perp(Vector2 d) { return new Vector2(-d.y, d.x); }

    float DistSeg(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float d2 = ab.sqrMagnitude;
        if (d2 < 0.001f) return Vector2.Distance(p, a);
        float u = Mathf.Clamp(Vector2.Dot(p - a, ab) / d2, 0f, 1f);
        return Vector2.Distance(p, a + ab * u);
    }

    bool ClearLine(Vector2 a, Vector2 b, float radius)
    {
        Vector2 d = b - a;
        float len = d.magnitude;
        if (len < 1f) return Floor(a, radius);
        int n = Mathf.CeilToInt(len / 24f);
        if (n > 56) n = 56;
        for (int i = 1; i <= n; i++)
        {
            if (!Floor(a + d * (i / (float)n), radius)) return false;
        }
        return true;
    }

    bool InsideArena(Vector2 p)
    {
        return p.x >= -1400f && p.x <= 1400f && p.y >= -1040f && p.y <= 1040f;
    }

    Vector2 ArenaClamp(Vector2 p, float pad)
    {
        p.x = Mathf.Clamp(p.x, -1400f + pad, 1400f - pad);
        p.y = Mathf.Clamp(p.y, -1040f + pad, 1040f - pad);
        return p;
    }

    Vector2 HeroVel()
    {
        if (roll >= 0f) return ScreenStep(rollDir) * HeroSpeed;
        return ScreenStep(move) * HeroSpeed;
    }

    Vector2 Lead(float seconds)
    {
        Vector2 p = hero + HeroVel() * seconds;
        if (!Floor(p, 6f)) return hero;
        return p;
    }

    float AimLead(Vector2 from, float speed)
    {
        Vector2 v = HeroVel();
        Vector2 target = hero;
        float spd = Mathf.Max(40f, speed);
        for (int i = 0; i < 2; i++)
        {
            float dist = Vector2.Distance(from, target);
            Vector2 guess = hero + v * (dist / spd);
            if (Floor(guess, 4f)) target = guess;
        }
        return Ang(target - from);
    }

    void Face(Foe f, float aim, float rate)
    {
        float d = Wrap(aim - f.angle);
        f.angle += d * (1f - Mathf.Exp(-rate * Mathf.Max(0f, dt)));
    }

    bool Push(Foe f, Vector2 delta, bool crush)
    {
        if (delta.sqrMagnitude < 1e-6f) return false;
        if (f.cold > 0f) delta *= 0.45f;
        return MoveBody(ref f.pos, delta, f.r, crush);
    }

    bool HazardAt(Vector2 p, float pad)
    {
        for (int i = 0; i < ribbons.Length; i++)
        {
            if (!ribbons[i].on || ribbons[i].until <= t) continue;
            if (DistSeg(p, ribbons[i].a, ribbons[i].b) <= pad) return true;
        }
        return false;
    }

    Vector2 HazardPush(Vector2 p)
    {
        Vector2 push = Vector2.zero;
        for (int i = 0; i < ribbons.Length; i++)
        {
            if (!ribbons[i].on || ribbons[i].until <= t) continue;
            Vector2 ab = ribbons[i].b - ribbons[i].a;
            float d2 = ab.sqrMagnitude;
            float u = d2 < 0.001f ? 0f : Mathf.Clamp(Vector2.Dot(p - ribbons[i].a, ab) / d2, 0f, 1f);
            Vector2 closest = ribbons[i].a + ab * u;
            Vector2 away = p - closest;
            float d = away.magnitude;
            if (d < 78f && d > 0.001f) push += away / d * (78f - d);
        }
        return push;
    }

    void Lay(Vector2 a, Vector2 b)
    {
        if ((a - b).sqrMagnitude < 16f) return;
        Strip(a, b);
        int use = 0;
        float oldest = float.MaxValue;
        for (int i = 0; i < ribbons.Length; i++)
        {
            if (!ribbons[i].on || ribbons[i].until <= t) { use = i; oldest = -1f; break; }
            if (ribbons[i].until < oldest) { oldest = ribbons[i].until; use = i; }
        }
        ribbons[use].a = a;
        ribbons[use].b = b;
        ribbons[use].until = t + 3f;
        ribbons[use].on = true;
    }

    void AddSpan(Foe f, Vector2 point, float ang, float reach, bool arena)
    {
        Vector2 d = Dir(ang);
        Vector2 a = point;
        Vector2 b = point;
        for (float s = 14f; s <= reach; s += 14f)
        {
            Vector2 q = point + d * s;
            if (arena && !InsideArena(q)) break;
            if (!Floor(q, 4f)) break;
            b = q;
        }
        for (float s = 14f; s <= reach; s += 14f)
        {
            Vector2 q = point - d * s;
            if (arena && !InsideArena(q)) break;
            if (!Floor(q, 4f)) break;
            a = q;
        }
        if ((b - a).sqrMagnitude < 80f * 80f)
        {
            float keep = Mathf.Min(140f, reach);
            a = point - d * keep;
            b = point + d * keep;
        }
        f.pins.Add(a);
        f.pins.Add(b);
    }

    void Strike(Vector2 source)
    {
        if (safe) return;
        Hurt(source);
    }

    void Shot(Vector2 p, float ang, float speed, float rad, float curve)
    {
        if ((hero - p).sqrMagnitude < 62f * 62f) return;
        Hostile(p, ang, speed, rad, curve, 0f);
    }

    void Puff(Vector2 p, Color c, int n, float power)
    {
        Burst(p, c, reduced ? Mathf.Min(4, n) : n, power);
    }

    void FireFan(Vector2 p, float aim, float speed, int n, float step, bool hole)
    {
        if (n <= 0) return;
        float mid = (n - 1) * 0.5f;
        bool any = false;
        for (int i = 0; i < n; i++)
        {
            if (hole && Mathf.Abs(i - mid) < 0.6f) continue;
            Shot(p, aim + (i - mid) * step, speed, 11f, 0f);
            any = true;
        }
        if (any) Sound("enemy");
    }

    void FireRing(Vector2 origin, float gap, int count, float speed, float notch, bool bend)
    {
        bool any = false;
        if (count < 3) count = 3;
        for (int i = 0; i < count; i++)
        {
            float a = Tau * i / count;
            if (notch > 0f && InNotch(a, gap, notch)) continue;
            float curve = 0f;
            if (bend)
            {
                float s = Wrap(a - gap);
                curve = Mathf.Abs(s) < 0.001f ? 0f : Mathf.Sign(s) * 0.55f;
            }
            Shot(origin, a, speed, 11f, curve);
            any = true;
        }
        if (any) Sound("enemy");
    }

    Color PhaseColor(Foe f)
    {
        if (f.phase == 1) return cyan;
        if (f.phase == 2) return gold;
        return f.kind == 'q' ? Hex("ff4384") : Hex("ff4238");
    }

    float SteppedAim(float baseAim, float side, float perWave, int beat, float dist, float interval)
    {
        float cap = 270f * Mathf.Max(0.28f, interval) / Mathf.Max(140f, dist);
        float shift = Mathf.Min(Mathf.Abs(perWave), cap);
        return baseAim + side * shift * beat;
    }

    void Think(Foe f)
    {
        if (f == null) return;
        FreshRoom();
        if (f.dead || f.hp <= 0f) { f.dead = true; return; }
        if (f.cold > 0f) f.cold = Mathf.Max(0f, f.cold - dt);
        Vector2 previous = f.pos;
        int before = f.state;
        if(InRun&&f.boss)ThinkJudge(f);
        else if (StudioFoe(f)) { FeedThink(f); Touch(f); }
        else if (f.boss || f.kind == 'q' || f.kind == 'k') ThinkBoss(f);
        else ThinkMob(f);
        f.stride += Mathf.Min(24f, (f.pos-previous).magnitude);
        if (before != Act && f.state == Act) f.performed=f.age;
    }

    void ThinkMob(Foe f)
    {
        ref Brain b = ref minds[Slot(f)];
        Boot(f, ref b);
        Vector2 before = f.pos;
        switch (f.state)
        {
            case Idle: IdleMob(f, ref b); break;
            case Wind: WindMob(f, ref b); break;
            case Act: ActMob(f, ref b); break;
            case Stun:
                f.timer -= dt;
                if (f.timer <= 0f) { f.state = Recover; f.timer = 0.22f; }
                break;
            default:
                f.timer -= dt;
                Face(f, Ang(hero - f.pos), 6f);
                if (f.timer <= 0f) { f.state = Idle; f.timer = Rest(f); }
                break;
        }
        if (f.kind == 'b' && RollKill(f, before, f.pos)) return;
        if (f.kind == 'r' && f.state == Act) TouchSweep(f, before, f.pos);
        Touch(f);
    }

    float Rest(Foe f)
    {
        float w = 1.1f;
        if (f.kind == 'j') w = 1.65f;
        else if (f.kind == 'c') w = 1.15f;
        else if (f.kind == 'r') w = 1.28f;
        else if (f.kind == 's') w = 1.02f;
        else if (f.kind == 'm') w = 1.22f;
        else if (f.kind == 'b') w = 0.92f;
        if (room <= 1) w += 0.28f;
        if (Dual()) w += 0.12f;
        return w;
    }

    float Prefer(Foe f)
    {
        if (f.kind == 'c') return 400f;
        if (f.kind == 'j') return 460f;
        if (f.kind == 'b') return 300f;
        if (f.kind == 'r') return 168f;
        if (f.kind == 's') return 188f;
        return 360f;
    }

    float Cruise(Foe f)
    {
        float s = 120f;
        if (f.kind == 'c') s = 128f;
        else if (f.kind == 'j') s = 104f;
        else if (f.kind == 'b') s = 176f;
        else if (f.kind == 'r') s = 146f;
        else if (f.kind == 's') s = 154f;
        else if (f.kind == 'm') s = 112f;
        if (room <= 1) s *= 0.86f;
        return s;
    }

    void Patrol(Foe f, ref Brain b)
    {
        Footing(f,Prefer(f),Cruise(f),dt*(f.cold>0?.45f:1));
        Face(f, Ang(hero-f.pos), f.kind=='b'?10f:7f);
    }

    void IdleMob(Foe f, ref Brain b)
    {
        f.timer -= dt;
        Patrol(f, ref b);
        if (f.age < 0.42f) return;
        if (f.timer > 0f) return;
        if (!CanSignal(f)||!TryBegin(f, ref b)) f.timer=.075f;
        else Signal(f);
    }

    bool TryBegin(Foe f, ref Brain b)
    {
        float dist = Vector2.Distance(hero, f.pos);
        if ((f.kind=='c'||f.kind=='m'||f.kind=='s')&&!OpenShot(f.pos,hero))return false;
        if (f.kind == 'c')
        {
            if (dist < 110f || dist > 560f || !ClearLine(f.pos, hero, 4f)) return false;
            BeginSnap(f, ref b);
            return true;
        }
        if (f.kind == 'j')
        {
            if (dist > 720f) return false;
            BeginStamp(f, ref b);
            return true;
        }
        if (f.kind == 'b')
        {
            if (f.cold > 0.05f || dist < 70f || dist > 640f) return false;
            BeginGlide(f, ref b, dist);
            return f.state == Wind;
        }
        if (f.kind == 'r')
        {
            if (dist > 520f) return false;
            BeginRoll(f, ref b, dist);
            return f.state == Wind;
        }
        if (f.kind == 's')
        {
            if (dist > 500f || dist < 36f) return false;
            BeginSnip(f, ref b);
            return true;
        }
        if (dist > 680f) return false;
        BeginMagnet(f, ref b);
        return true;
    }

    void Arm(Foe f, ref Brain b, float wind, float life)
    {
        b.wind = wind;
        b.life = life;
        b.traveled = 0f;
        b.run = 0f;
        b.curve = 0f;
        b.beat = 0;
        b.mask = 0;
        b.locked = 0;
        b.walled = false;
        f.state = Wind;
        f.pins.Clear();
        Sound("warn");
    }

    void BeginSnap(Foe f, ref Brain b)
    {
        float wind = (room <= 1 ? 0.62f : 0.5f) + (Dual() ? 0.08f : 0f);
        Arm(f, ref b, wind, wind + 0.08f);
        b.attack = 1;
        b.aim = Ang(hero + (InRun&&room!=1?approach*.35f:Vector2.zero) - f.pos);
        b.lanes = room <= 1 || Dual() ? 3 : 5;
        b.spread = b.lanes >= 5 ? 0.18f : 0.24f;
        b.speed = room <= 1 ? 250f : 300f;
        b.length = Mathf.Clamp(Vector2.Distance(hero,f.pos)+54,210,618);
        f.angle = b.aim;
    }

    void BeginStamp(Foe f, ref Brain b)
    {
        float wind = 0.98f + (Dual() ? 0.12f : 0f);
        Arm(f, ref b, wind, wind + 0.06f);
        b.attack = 2;
        Vector2 mark = Lead(0.2f);
        if (HazardAt(mark, 20f)) mark = hero;
        if (!Floor(mark, 12f)) mark = hero;
        b.to = mark;
        b.radius = Dual() ? 90f : 104f;
        b.aim = Ang(mark - f.pos);
        b.notch = 0.78f;
        b.lanes = Dual() ? 5 : 7;
        b.spread = 0.42f;
        b.speed = 195f;
        f.angle = b.aim;
        f.pins.Add(mark);
    }

    void BeginGlide(Foe f, ref Brain b, float dist)
    {
        float ang = Ang(hero - f.pos);
        float limit = Mathf.Clamp(dist + 137f, 160f, 690f);
        float want=0;
        for(float x=limit;x>=dist-36;x-=7f){
            if(x>=82&&Allowed(f.pos+Dir(ang)*x,f.r,false)){want=x;break;}
        }
        if(want<82)return;
        Arm(f, ref b, 0.56f + (Dual() ? 0.08f : 0f), 4f);
        b.attack = 3;
        b.aim = ang;
        b.dir = Dir(ang);
        b.from = f.pos;
        b.length = want;
        b.half = f.r + 10f;
        b.speed = 760f;
        f.angle = ang;
        f.target = f.pos + b.dir * want;
    }

    void BeginRoll(Foe f, ref Brain b, float dist)
    {
        float ang = Ang(hero - f.pos);
        Vector2 dir = Dir(ang);
        float want = Mathf.Clamp(dist + 120f, 140f, 560f);
        float len = 0f;
        for (float s = 12f; s <= want; s += 12f)
        {
            Vector2 q = f.pos + dir * s;
            if (!Floor(q, f.r)) break;
            len = s;
        }
        if (len < Mathf.Max(64f,dist-48f)) { f.timer = 0.16f; return; }
        Arm(f, ref b, 0.8f + (Dual() ? 0.1f : 0f), 5f);
        b.attack = 4;
        b.aim = ang;
        b.dir = dir;
        b.from = f.pos;
        b.to = f.pos;
        b.length = len;
        b.half = f.r;
        b.speed = 630f;
        f.angle = ang;
        f.target = f.pos + dir * len;
    }

    void BeginSnip(Foe f, ref Brain b)
    {
        float wind = 0.7f + (Dual() ? 0.1f : 0f);
        Arm(f, ref b, wind, wind + 0.62f);
        b.attack = 5;
        b.aim = Ang(hero - f.pos);
        b.aim2 = b.aim + Mathf.PI * 0.5f;
        b.half = Dual() ? 40f : 52f;
        b.dueA = wind;
        b.dueB = wind + 0.5f;
        b.to = hero;
        f.angle = b.aim;
        AddSpan(f, b.to, b.aim, 230f, false);
        AddSpan(f, b.to, b.aim2, 230f, false);
        b.lanes = 2;
    }

    void BeginMagnet(Foe f, ref Brain b)
    {
        float wind = 0.68f + (Dual() ? 0.1f : 0f);
        Arm(f, ref b, wind, wind + 0.85f);
        b.attack = 6;
        b.aim = Ang(hero - f.pos);
        b.notch = Dual() ? 0.62f : 0.46f;
        b.lanes = Dual() ? 7 : 9;
        b.speed = Dual() ? 210f : 240f;
        b.curve = 1.15f;
        b.dueA = wind;
        b.dueB = wind + 0.48f;
        b.radius = 150f;
        f.angle = b.aim;
    }

    void WindMob(Foe f, ref Brain b)
    {
        b.traveled += dt;
        Face(f, b.aim, 12f);
        if (f.kind == 'm') Tug(f, 90f);
        if (f.kind == 'b' && f.cold > 0.2f)
        {
            FinishMob(f, ref b, 0.35f);
            return;
        }
        if (b.traveled >= b.wind) f.state = Act;
    }

    void ActMob(Foe f, ref Brain b)
    {
        b.traveled += dt;
        if (f.kind == 'c')
        {
            FireFan(f.pos, b.aim, b.speed, b.lanes, b.spread, false);
            Sound("snap");
            FinishMob(f, ref b, 0.38f);
            return;
        }
        if (f.kind == 'j')
        {
            StampImpact(f, ref b);
            FinishMob(f, ref b, 0.62f);
            return;
        }
        if (f.kind == 'b') { StepGlide(f, ref b); return; }
        if (f.kind == 'r') { StepRoll(f, ref b); return; }
        if (f.kind == 's')
        {
            ResolveLanes(f, ref b, 2, b.half, true);
            if (b.traveled >= b.life) FinishMob(f, ref b, 0.4f);
            return;
        }
        StepMagnet(f, ref b);
    }

    void StampImpact(Foe f, ref Brain b)
    {
        Vector2 p = b.to;
        Sound("slam");
        Shake(4.2f);
        Boom(p, red, b.radius);
        Puff(p, cream, 12, 180f);
        if ((hero - p).sqrMagnitude <= (b.radius) * (b.radius)) Strike(p);
        int n = foes == null ? 0 : foes.Count;
        for (int i = 0; i < n; i++)
        {
            Foe o = foes[i];
            if (o == null || o == f || o.dead || o.hp <= 0f || o.flash > 0f) continue;
            if ((o.pos - p).sqrMagnitude <= (b.radius + o.r) * (b.radius + o.r)) Hit(o, 34f, 0);
        }
        float gap = b.aim + Mathf.PI;
        for (int i = 0; i < b.lanes; i++)
        {
            float a = gap + Tau * i / b.lanes;
            if (InNotch(a, gap, b.notch)) continue;
            Shot(p, a, b.speed, 11f, 0f);
        }
        Sound("enemy");
    }

    void StepGlide(Foe f, ref Brain b)
    {
        float step = b.speed * dt;
        float left = b.length - b.run;
        if (step > left) step = left;
        if (step < 0f) step = 0f;
        Vector2 prev = f.pos;
        f.pos = b.from + b.dir * (b.run + step);
        b.run += step;
        if (b.run >= 42f && !Bit(b.mask, 0))
        {
            b.mask = SetBit(b.mask, 0);
            Shot(f.pos, b.aim + 0.32f, 310f, 10f, 0f);
            Shot(f.pos, b.aim - 0.32f, 310f, 10f, 0f);
            Sound("enemy");
        }
        if (!reduced && Rand(0f, 1f) < dt * 12f) Puff(f.pos, cyan, 1, 40f);
        if (b.run >= b.length - 0.5f || (f.pos - prev).sqrMagnitude < 0.01f && left > 1f && step <= 0f)
        {
            if (!Floor(f.pos, 4f))
            {
                Vector2 back = Chase(f.pos);
                f.pos += back * 160f * dt;
            }
            FinishMob(f, ref b, 0.34f);
        }
    }

    void StepRoll(Foe f, ref Brain b)
    {
        float step = b.speed * dt;
        float left = b.length - b.run;
        if (step > left) step = left;
        Vector2 prev = f.pos;
        Vector2 delta = b.dir * step;
        Vector2 next = prev + delta;
        if (!Floor(next, f.r * 0.45f))
        {
            Sound("crash");
            f.state = Stun;
            f.timer = 0.48f;
            return;
        }
        bool blocked = Push(f, delta, true);
        float moved = Vector2.Distance(prev, f.pos);
        if (blocked && moved < step * 0.45f)
        {
            Sound("crash");
            Shake(3f);
            f.state = Stun;
            f.timer = 0.55f;
            return;
        }
        b.run += moved;
        if ((f.pos - b.to).sqrMagnitude >= 16f * 16f)
        {
            Lay(b.to, f.pos);
            b.to = f.pos;
        }
        int n = foes == null ? 0 : foes.Count;
        for (int i = 0; i < n; i++)
        {
            Foe o = foes[i];
            if (o == null || o == f || o.dead || o.hp <= 0f || o.boss || o.flash > 0f) continue;
            float rr = o.r + f.r - 2f;
            if ((o.pos - f.pos).sqrMagnitude <= rr * rr)
            {
                Hit(o, 40f, 0);
                o.vel += b.dir * 80f;
            }
        }
        if (!Bit(b.mask, 1)) { b.mask = SetBit(b.mask, 1); Sound("roll"); }
        if (b.run >= b.length - 1f)
        {
            Sound("slam");
            Boom(f.pos, gold, 70f);
            f.state = Stun;
            f.timer = 0.5f;
        }
    }

    void StepMagnet(Foe f, ref Brain b)
    {
        Tug(f, 50f);
        if (!Bit(b.mask, 0) && b.traveled >= b.dueA)
        {
            b.mask = SetBit(b.mask, 0);
            int n = b.lanes;
            for (int i = 0; i < n; i++)
            {
                float a = Tau * i / n;
                if (InNotch(a, b.aim, b.notch)) continue;
                float s = Wrap(a - b.aim);
                float curve = Mathf.Abs(s) < 0.001f ? 0f : Mathf.Sign(s) * b.curve;
                Shot(f.pos, a, b.speed, 11f, curve);
            }
            Sound("enemy");
            Sound("charge");
        }
        if (!Bit(b.mask, 1) && b.traveled >= b.dueB)
        {
            b.mask = SetBit(b.mask, 1);
            Shot(f.pos, b.aim, Dual() ? 200f : 235f, 12f, 0f);
            Sound("laser");
        }
        if (b.traveled >= b.life) FinishMob(f, ref b, 0.4f);
    }

    void Tug(Foe f, float speed)
    {
        int n = foes == null ? 0 : foes.Count;
        for (int i = 0; i < n; i++)
        {
            Foe o = foes[i];
            if (o == null || o == f || o.dead || o.hp <= 0f || o.boss) continue;
            if (o.state != Idle) continue;
            Vector2 d = f.pos - o.pos;
            float m = d.magnitude;
            if (m > 300f || m < f.r+o.r+26f) continue;
            Push(o, d / m * speed * dt, false);
        }
    }

    void FinishMob(Foe f, ref Brain b, float recover)
    {
        f.state = Recover;
        f.timer = recover;
        b.beat = 0;
        b.run = 0f;
        f.flank=-f.flank;f.rethink=0;
    }

    bool RollKill(Foe f, Vector2 from, Vector2 to)
    {
        if (f.kind != 'b' || !safe) return false;
        float reach = f.r + HeroR + 14f;
        if (DistSeg(hero, from, to) > reach) return false;
        f.hp = 0f;
        CancelWorker(f);f.dead = true;kills++;
        f.vel = Vector2.zero;
        if (ink < 6) ink += 1;
        Puff(f.pos, cyan, 12, 170f);
        Boom(f.pos, cyan, 64f);
        Sound("roll");
        return true;
    }

    void Touch(Foe f)
    {
        if (f.dead || f.hp <= 0f) return;
        if (f.age < 0.38f) return;
        if (safe) return;
        if (f.state == Stun || f.state == Tool) return;
        float rr = HeroR + f.r - 5f;
        if ((hero - f.pos).sqrMagnitude <= rr * rr) Hurt(f.pos);
    }

    void TouchSweep(Foe f, Vector2 from, Vector2 to)
    {
        if (safe || f.state == Stun || f.state == Tool || f.age < 0.38f) return;
        float rr = HeroR + f.r - 5f;
        if (DistSeg(hero, from, to) <= rr) Hurt(f.pos);
    }

    void ThinkBoss(Foe f)
    {
        ref Brain b = ref minds[Slot(f)];
        Boot(f, ref b);
        int stage = Stage(f);
        if (stage != f.phase && f.state != Tool && f.age > 0.7f)
        {
            f.phase = stage;
            BeginTool(f, ref b);
        }
        else f.phase = stage;
        switch (f.state)
        {
            case Idle: IdleBoss(f, ref b); break;
            case Wind:
            case Act: ActiveBoss(f, ref b); break;
            case Stun: StunBoss(f, ref b); break;
            case Tool: ToolBoss(f, ref b); break;
            default: RecoverBoss(f, ref b); break;
        }
        Touch(f);
    }

    void IdleBoss(Foe f, ref Brain b)
    {
        f.timer -= dt;
        Orbit(f, ref b, 1f);
        if (f.age < 0.9f) return;
        if (f.timer > 0f) return;
        int[] deck = Deck(f);
        int id = deck[Mathf.Abs(b.cycle) % deck.Length];
        b.cycle++;
        b.side = -b.side;
        if (b.side == 0f) b.side = 1f;
        StartBoss(f, ref b, id);
    }

    int[] Deck(Foe f)
    {
        if (f.kind == 'q')
        {
            if (f.phase == 1) return Hound1;
            if (f.phase >= 2) return Hound2;
            return Hound0;
        }
        if (f.phase == 1) return Edit1;
        if (f.phase >= 2) return Edit2;
        return Edit0;
    }

    void Orbit(Foe f, ref Brain b, float scale)
    {
        Vector2 to = hero - f.pos;
        float dist = to.magnitude;
        float prefer = f.kind == 'q' ? 560f : 680f;
        Vector2 fwd = dist > 1f ? to / dist : Dir(f.angle);
        float side = b.side == 0f ? 1f : b.side;
        float push = Mathf.Clamp((dist - prefer) / 220f, -1f, 1f);
        if (dist < f.r + 70f) push = -1.2f;
        Vector2 wish = fwd * push + Perp(fwd) * side * 0.8f;
        if (Mathf.Abs(f.pos.x) > 1160f && Mathf.Sign(wish.x) == Mathf.Sign(f.pos.x)) wish.x *= -1f;
        if (Mathf.Abs(f.pos.y) > 840f && Mathf.Sign(wish.y) == Mathf.Sign(f.pos.y)) wish.y *= -1f;
        if (wish.sqrMagnitude > 0.0001f)
        {
            float sp = (f.kind == 'q' ? 170f : 122f) * scale;
            if (Dual()) sp *= 0.9f;
            Push(f, Unit(wish) * sp * dt, false);
        }
        f.pos = ArenaClamp(f.pos, 48f);
        if (dist > 1f) Face(f, Ang(to), 3.5f);
    }

    void StartBoss(Foe f, ref Brain b, int id)
    {
        if (f.kind == 'q' && id == 0) BeginCrash(f, ref b);
        else if (id == 0) BeginGuillotine(f, ref b, 1);
        else if (id == 1 && f.kind == 'q') BeginBark(f, ref b);
        else if (id == 1) BeginBarrage(f, ref b);
        else if (id == 2 && f.kind == 'q') BeginPins(f, ref b);
        else if (id == 2) BeginCrown(f, ref b);
        else if (id == 3 && f.kind == 'q') BeginHowl(f, ref b);
        else if (id == 3) BeginProof(f, ref b);
        else if (id == 4) BeginGuillotine(f, ref b, Dual() ? 1 : 2);
        else if (id == 5) BeginJaw(f, ref b);
        else if (id == 6) BeginTriple(f, ref b);
        else BeginBark(f, ref b);
    }

    void BeginCrash(Foe f, ref Brain b)
    {
        float ang = Ang(hero - f.pos);
        float dist = Vector2.Distance(hero, f.pos);
        float want = Mathf.Clamp(dist + 180f, 460f, 1180f);
        if (dist < f.r + 30f) want = 520f;
        Vector2 dir = Dir(ang);
        float len = 0f;
        for (float s = 20f; s <= want; s += 20f)
        {
            Vector2 q = f.pos + dir * s;
            if (!InsideArena(q) || !Floor(q, 20f)) break;
            len = s;
        }
        if (len < 200f)
        {
            BeginBark(f, ref b);
            return;
        }
        float wind = (f.phase == 2 ? 0.88f : 1.02f) + (Dual() ? 0.16f : 0f);
        float travel = len / 1000f;
        float pause = f.phase == 2 && !Dual() ? 0.32f : 0f;
        Arm(f, ref b, wind, wind + travel + pause + 1.4f);
        b.attack = 0;
        b.aim = ang;
        b.dir = dir;
        b.from = f.pos;
        b.length = len;
        b.half = f.r;
        b.speed = 1000f;
        b.walled = len < want - 40f;
        b.dueC = 0f;
        f.angle = ang;
        f.origin = f.pos;
        f.target = f.pos + dir * len;
        Sound("charge");
    }

    void BeginBark(Foe f, ref Brain b)
    {
        float wind = 0.52f + (Dual() ? 0.1f : 0f);
        int waves = Dual() ? 2 : 3;
        float interval = Dual() ? 0.48f : 0.4f;
        Arm(f, ref b, wind, wind + waves * interval + 0.25f);
        b.attack = 1;
        b.aim = Ang(hero + (InRun&&room!=1?approach*.35f:Vector2.zero) - f.pos);
        b.lanes = Dual() ? 5 : 7;
        b.spread = 0.16f;
        b.speed = Dual() ? 230f : 265f;
        b.dueB = interval;
        b.notch = 1f;
        f.angle = b.aim;
        Sound("roar");
    }

    void BeginPins(Foe f, ref Brain b)
    {
        float wind = 0.35f;
        int n = f.phase == 0 ? 2 : 3;
        float gap = Dual() ? 340f : 300f;
        float radius = Dual() ? 92f : 104f;
        Vector2 aim = Dir(Ang(hero - f.pos));
        Vector2 side = Perp(aim) * (b.side == 0f ? 1f : b.side);
        Arm(f, ref b, wind, 0.7f + n * 0.46f + 0.35f);
        b.attack = 2;
        b.radius = radius;
        b.dueA = 0.78f + (Dual() ? 0.12f : 0f);
        b.dueB = 0.44f;
        b.aim = Ang(aim);
        f.angle = b.aim;
        int added = 0;
        for (int i = 0; i < n; i++)
        {
            float o = n == 2 ? i * gap : (i - (n - 1) * 0.5f) * gap;
            Vector2 c = hero + side * o;
            if (!Floor(c, 16f)) c = ArenaClamp(hero + side * o * 0.65f, 30f);
            if (!Floor(c, 8f)) continue;
            f.pins.Add(c);
            added++;
        }
        if (added == 0)
        {
            BeginBark(f, ref b);
            return;
        }
        b.lanes = added;
        Sound("warn");
    }

    void BeginHowl(Foe f, ref Brain b)
    {
        float wind = 0.48f + (Dual() ? 0.12f : 0f);
        int waves = Dual() ? 3 : 4;
        float interval = Dual() ? 0.55f : 0.5f;
        Arm(f, ref b, wind, wind + waves * interval + 0.3f);
        b.attack = 3;
        b.aim = Ang(hero - f.pos);
        b.aim2 = b.aim;
        b.lanes = Dual() ? 10 : (f.phase >= 2 ? 14 : 12);
        b.notch = Dual() ? 0.55f : 0.24f;
        b.spread = Dual() ? 0.08f : 0.2f;
        b.speed = Dual() ? 200f : 228f;
        b.dueB = interval;
        b.curve = f.phase >= 1 ? 1f : 0f;
        f.angle = b.aim;
        Sound("roar");
    }

    void BeginJaw(Foe f, ref Brain b)
    {
        float ang = Ang(hero - f.pos);
        float wind = 0.74f + (Dual() ? 0.12f : 0f);
        Arm(f, ref b, wind, wind + 0.7f);
        b.attack = 5;
        b.aim = ang;
        b.dir = Dir(ang);
        b.from = f.pos;
        b.length = Dual() ? 200f : 250f;
        b.half = f.r;
        b.dueA = wind;
        b.speed = 820f;
        f.angle = ang;
        Sound("charge");
    }

    void BeginGuillotine(Foe f, ref Brain b, int lanes)
    {
        float ang = Ang(hero - f.pos);
        float wind = 1.08f + (Dual() ? 0.18f : 0f);
        float half = Dual() ? 64f : 78f;
        Arm(f, ref b, wind, wind + (lanes > 1 ? 0.7f : 0.35f));
        b.attack = lanes > 1 ? 4 : 0;
        b.aim = ang;
        b.aim2 = ang + Mathf.PI * 0.5f;
        b.half = half;
        b.dueA = wind;
        b.dueB = wind + 0.46f;
        b.lanes = lanes;
        b.to = hero;
        f.angle = ang;
        AddSpan(f, hero, ang, 1700f, true);
        if (lanes > 1) AddSpan(f, hero, b.aim2, 1700f, true);
        Sound("charge");
    }

    void BeginTriple(Foe f, ref Brain b)
    {
        float ang = Ang(hero - f.pos) + Mathf.PI * 0.5f;
        float wind = 1.16f + (Dual() ? 0.16f : 0f);
        float half = Dual() ? 60f : 74f;
        float spacing = Dual() ? 360f : 300f;
        int lanes = Dual() ? 2 : 3;
        Vector2 n = Perp(Dir(ang));
        Arm(f, ref b, wind, wind + 0.4f);
        b.attack = 6;
        b.aim = ang;
        b.half = half;
        b.dueA = wind;
        b.dueB = wind;
        b.dueC = wind;
        b.lanes = lanes;
        b.radius = spacing;
        b.to = hero;
        f.angle = Ang(hero - f.pos);
        if (lanes == 2)
        {
            AddSpan(f, hero + n * spacing, ang, 1700f, true);
            AddSpan(f, hero - n * spacing, ang, 1700f, true);
        }
        else
        {
            AddSpan(f, hero - n * spacing, ang, 1700f, true);
            AddSpan(f, hero, ang, 1700f, true);
            AddSpan(f, hero + n * spacing, ang, 1700f, true);
        }
        Sound("charge");
    }

    void BeginBarrage(Foe f, ref Brain b)
    {
        float wind = 0.36f + (Dual() ? 0.1f : 0f);
        int shots = Dual() ? 6 : (f.phase >= 2 ? 10 : 8);
        float interval = Dual() ? 0.36f : 0.28f;
        Arm(f, ref b, wind, wind + shots * interval + 0.2f);
        b.attack = 1;
        b.aim = Ang(hero + (InRun&&room!=1?approach*.35f:Vector2.zero) - f.pos);
        b.lanes = shots;
        b.dueB = interval;
        b.speed = Dual() ? 245f : 285f;
        f.angle = b.aim;
    }

    void BeginCrown(Foe f, ref Brain b)
    {
        float wind = 0.5f + (Dual() ? 0.12f : 0f);
        int waves = Dual() ? 2 : (f.phase >= 2 ? 4 : 3);
        float interval = Dual() ? 0.6f : (f.phase >= 2 ? 0.48f : 0.52f);
        Arm(f, ref b, wind, wind + waves * interval + 0.25f);
        b.attack = 2;
        b.aim = Ang(hero - f.pos);
        b.lanes = Dual() ? 12 : (f.phase >= 2 ? 16 : 14);
        b.notch = Dual() ? 0.5f : (f.phase >= 2 ? 0.24f : 0.34f);
        b.spread = Dual() ? 0.1f : (f.phase >= 2 ? 0.22f : 0.16f);
        b.speed = Dual() ? 190f : (f.phase >= 2 ? 236f : 214f);
        b.dueB = interval;
        f.angle = b.aim;
    }

    void BeginProof(Foe f, ref Brain b)
    {
        float wind = 0.4f;
        int n = Dual() ? 5 : 7;
        float spacing = Dual() ? 300f : 270f;
        float step = Dual() ? 0.2f : 0.16f;
        Vector2 side = Perp(Dir(Ang(hero - f.pos)));
        float sign = b.side == 0f ? 1f : b.side;
        Arm(f, ref b, wind, 0.85f + n * step + 0.45f);
        b.attack = 3;
        b.radius = Dual() ? 70f : 76f;
        b.dueA = 0.9f + (Dual() ? 0.12f : 0f);
        b.dueB = step;
        b.aim = Ang(hero - f.pos);
        f.angle = b.aim;
        int added = 0;
        for (int i = 0; i < n; i++)
        {
            float o = (i - (n - 1) * 0.5f) * spacing;
            Vector2 c = hero + side * o;
            if (!InsideArena(c) || !Floor(c, 12f)) continue;
            f.pins.Add(c);
            added++;
        }
        if (added < 3)
        {
            BeginCrown(f, ref b);
            return;
        }
        b.lanes = added;
        b.curve = sign;
    }

    void BeginTool(Foe f, ref Brain b)
    {
        Arm(f, ref b, 0.2f, Dual() ? 1.15f : 0.92f);
        f.state = Tool;
        b.attack = 9;
        b.aim = Ang(hero - f.pos);
        f.timer = b.life;
        Sound("bell");
        if (f.phase == 1) Sound("ice");
        if (f.phase >= 2) Sound("fire");
        Puff(f.pos, PhaseColor(f), 18, 260f);
        Boom(f.pos, PhaseColor(f), 220f);
        Shake(5f);
    }

    void ActiveBoss(Foe f, ref Brain b)
    {
        if (f.state >= Recover) return;
        b.traveled += dt;
        if (f.state == Wind && b.traveled >= b.wind) f.state = Act;
        switch (b.attack)
        {
            case 0: if (f.kind == 'q') StepCrash(f, ref b); else StepBlades(f, ref b); break;
            case 1: if (f.kind == 'q') StepBark(f, ref b); else StepBarrage(f, ref b); break;
            case 2: if (f.kind == 'q') StepPins(f, ref b); else StepCrown(f, ref b); break;
            case 3: if (f.kind == 'q') StepHowl(f, ref b); else StepProof(f, ref b); break;
            case 4: StepBlades(f, ref b); break;
            case 5: StepJaw(f, ref b); break;
            case 6: StepBlades(f, ref b); break;
        }
        if (f.state >= Recover) return;
        if (b.life > 0f && b.traveled >= b.life) FinishBoss(f, ref b, Dual() ? 0.48f : 0.3f);
    }

    void StepCrash(Foe f, ref Brain b)
    {
        if (f.state == Wind) return;
        bool two = f.phase >= 2 && !Dual();
        float first = two ? b.length * 0.46f : b.length;
        if (b.beat == 0)
        {
            if (Advance(f, ref b, first)) return;
            if (b.run >= first - 0.8f) b.beat = two ? 1 : 2;
            return;
        }
        if (b.beat == 1)
        {
            b.dueC += dt;
            if (b.dueC >= 0.32f) b.beat = 2;
            return;
        }
        if (Advance(f, ref b, b.length)) return;
        if (b.run >= b.length - 0.8f) ImpactCrash(f, ref b);
    }

    bool Advance(Foe f, ref Brain b, float goal)
    {
        float step = b.speed * dt;
        if (b.run + step > goal) step = goal - b.run;
        if (step <= 0f)
        {
            ImpactCrash(f, ref b);
            return true;
        }
        Vector2 prev = f.pos;
        Vector2 next = b.from + b.dir * (b.run + step);
        if (!InsideArena(next) || !Floor(next, 12f))
        {
            b.walled = true;
            ImpactCrash(f, ref b);
            return true;
        }
        bool blocked = Push(f, b.dir * step, true);
        float moved = Vector2.Distance(prev, f.pos);
        if (blocked && moved < step * 0.5f)
        {
            b.walled = true;
            ImpactCrash(f, ref b);
            return true;
        }
        if (moved < step * 0.5f)
        {
            f.pos = next;
            moved = step;
        }
        else
        {
            float prog = Mathf.Clamp(Vector2.Dot(f.pos - b.from, b.dir), 0f, b.length);
            f.pos = b.from + b.dir * prog;
            moved = Mathf.Max(0f, prog - b.run);
        }
        b.run += moved;
        f.angle = b.aim;
        if (!Bit(b.mask, 30))
        {
            b.mask = SetBit(b.mask, 30);
            Sound("roll");
        }
        TouchSweep(f, prev, f.pos);
        return false;
    }

    void ImpactCrash(Foe f, ref Brain b)
    {
        float prog = Mathf.Clamp(b.run, 0f, b.length);
        Vector2 at = b.from + b.dir * prog;
        if (Floor(at, 8f) && InsideArena(at)) f.pos = at;
        float body = HeroR + f.r - 5f;
        if ((hero - f.pos).sqrMagnitude <= body * body) Strike(f.pos);
        float stun = Dual() ? 1.2f : 0.82f;
        if (f.phase >= 2 && !Dual()) stun = 0.6f;
        if (b.walled) stun += 0.45f;
        f.state = Stun;
        f.timer = stun;
        Sound("crash");
        Shake(8f);
        Boom(f.pos, PhaseColor(f), f.r * 1.35f);
        Puff(f.pos, cream, 16, 280f);
        if (f.phase >= 1 && !Dual())
        {
            Vector2 n = Perp(b.dir);
            float off = f.r + 44f;
            Lay(b.from + n * off, at + n * off);
            Lay(b.from - n * off, at - n * off);
        }
        float gap = Ang(hero - f.pos);
        float notch = Dual() ? 1.05f : 0.75f;
        FireRing(f.pos, gap, Dual() ? 10 : 14, Dual() ? 200f : 230f, notch, false);
    }

    void StepBark(Foe f, ref Brain b)
    {
        int waves = Dual() ? 2 : 3;
        float at = b.wind + b.beat * b.dueB;
        if (b.beat < waves && b.traveled >= at - 0.38f && b.locked != b.beat + 1)
        {
            b.aim = Ang(hero - f.pos);
            b.locked = b.beat + 1;
        }
        if (b.beat < waves && b.traveled >= at)
        {
            FireFan(f.pos, b.aim, b.speed, b.lanes, b.spread, true);
            Sound("roar");
            f.performed=f.age;
            b.beat++;
            b.locked = 0;
        }
        Orbit(f, ref b, 0.35f);
    }

    void StepPins(Foe f, ref Brain b)
    {
        ResolveDisks(f, ref b);
    }

    void StepHowl(Foe f, ref Brain b)
    {
        int waves = Dual() ? 3 : 4;
        float at = b.wind + b.beat * b.dueB;
        if (b.beat < waves && b.locked != b.beat + 1 && b.traveled >= at - 0.42f)
        {
            if (b.beat == 0) b.aim2 = Ang(hero - f.pos);
            float side = b.side == 0f ? 1f : b.side;
            b.aim = SteppedAim(b.aim2, side, b.spread, b.beat, Vector2.Distance(hero, f.pos), b.dueB);
            b.locked = b.beat + 1;
        }
        if (b.beat < waves && b.traveled >= at)
        {
            FireRing(f.pos, b.aim, b.lanes, b.speed, b.notch, b.curve > 0f);
            f.performed=f.age;
            b.beat++;
            b.locked = 0;
        }
        if (b.traveled > b.wind) Orbit(f, ref b, 0.28f);
    }

    void StepJaw(Foe f, ref Brain b)
    {
        if (f.state == Wind) return;
        if (!Bit(b.mask, 0))
        {
            b.mask = SetBit(b.mask, 0);
            Sound("snap");
            Shake(5f);
        }
        float step = b.speed * dt;
        if (b.run + step > b.length) step = b.length - b.run;
        if (step > 0f)
        {
            Vector2 prev = f.pos;
            Vector2 next = b.from + b.dir * (b.run + step);
            if (InsideArena(next) && Floor(next, 10f))
            {
                f.pos = next;
                b.run += step;
                float rr = b.half;
                if (DistSeg(hero, prev, f.pos) <= rr) Strike(f.pos);
            }
            else b.run = b.length;
        }
        if (b.run >= b.length - 0.5f && f.state == Act)
        {
            f.state = Stun;
            f.timer = Dual() ? 0.7f : 0.5f;
            Puff(f.pos + b.dir * 40f, cream, 8, 160f);
        }
    }

    void StepBlades(Foe f, ref Brain b)
    {
        int pairs = b.lanes;
        if (pairs < 1) pairs = 1;
        if (f.pins.Count < pairs * 2) pairs = f.pins.Count / 2;
        bool hit = false;
        for (int i = 0; i < pairs; i++)
        {
            if (Bit(b.mask, i)) continue;
            float due = i == 0 ? b.dueA : (i == 1 ? b.dueB : b.dueC);
            if (b.traveled < due) continue;
            b.mask = SetBit(b.mask, i);
            Vector2 a = f.pins[i * 2];
            Vector2 c = f.pins[i * 2 + 1];
            if (DistSeg(hero, a, c) <= b.half) Strike(f.pos);
            hit = true;
            Puff((a + c) * 0.5f, cream, 8, 200f);
        }
        if (hit)
        {
            Sound("clang");
            Shake(6f);
            Boom(f.pos, PhaseColor(f), 160f);
        }
    }

    void StepBarrage(Foe f, ref Brain b)
    {
        float at = b.wind + b.beat * b.dueB;
        if (b.beat < b.lanes && b.locked != b.beat + 1 && b.traveled >= at - 0.16f)
        {
            float sign = (b.beat % 2 == 0) ? 1f : -1f;
            Vector2 muzzle = TurretPos(f, sign);
            b.aim = AimLead(muzzle, b.speed);
            b.aim2 = sign;
            b.locked = b.beat + 1;
        }
        if (b.beat < b.lanes && b.traveled >= at)
        {
            float sign = b.aim2 >= 0f ? 1f : -1f;
            Vector2 muzzle = TurretPos(f, sign);
            Shot(muzzle, b.aim, b.speed, 11f, 0f);
            Sound("laser");
            f.performed=f.age;
            b.beat++;
            b.locked = 0;
        }
        Orbit(f, ref b, 0.4f);
    }

    Vector2 TurretPos(Foe f, float sign)
    {
        Vector2 fwd = Dir(f.angle);
        Vector2 side = Perp(fwd);
        return f.pos + side * sign * 250f + fwd * 36f;
    }

    void StepCrown(Foe f, ref Brain b)
    {
        int waves = Dual() ? 2 : (f.phase >= 2 ? 4 : 3);
        float at = b.wind + b.beat * b.dueB;
        if (b.beat < waves && b.locked != b.beat + 1 && b.traveled >= at - 0.42f)
        {
            float baseAim = Ang(hero - f.pos);
            if (b.beat == 0) b.dir = new Vector2(baseAim, b.side == 0f ? 1f : b.side);
            b.aim = SteppedAim(b.dir.x, b.dir.y, b.spread, b.beat, Vector2.Distance(hero, f.pos), b.dueB);
            b.locked = b.beat + 1;
        }
        if (b.beat < waves && b.traveled >= at)
        {
            FireRing(f.pos, b.aim, b.lanes, b.speed, b.notch, false);
            f.performed=f.age;
            b.beat++;
            b.locked = 0;
        }
        Orbit(f, ref b, 0.32f);
    }

    void StepProof(Foe f, ref Brain b)
    {
        ResolveDisks(f, ref b);
        if (!Bit(b.mask, 28) && b.traveled >= b.life - 0.55f)
        {
            b.mask = SetBit(b.mask, 28);
            FireFan(f.pos, b.aim, 240f, Dual() ? 5 : 7, 0.2f, true);
        }
    }

    void ResolveLanes(Foe f, ref Brain b, int pairs, float half, bool clang)
    {
        if (f.pins.Count < pairs * 2) return;
        bool hit = false;
        for (int i = 0; i < pairs; i++)
        {
            if (Bit(b.mask, i)) continue;
            float due = i == 0 ? b.dueA : b.dueB;
            if (b.traveled < due) continue;
            b.mask = SetBit(b.mask, i);
            Vector2 a = f.pins[i * 2];
            Vector2 c = f.pins[i * 2 + 1];
            if (DistSeg(hero, a, c) <= half) Strike(f.pos);
            hit = true;
        }
        if (hit && clang)
        {
            Sound("snap");
            Shake(3.5f);
        }
    }

    void ResolveDisks(Foe f, ref Brain b)
    {
        int n = f.pins.Count;
        if (n > 12) n = 12;
        bool any = false;
        for (int i = 0; i < n; i++)
        {
            if (Bit(b.mask, i)) continue;
            float due = b.dueA + i * b.dueB;
            if (b.traveled < due) continue;
            b.mask = SetBit(b.mask, i);
            Vector2 p = f.pins[i];
            float rad = b.radius;
            if ((hero - p).sqrMagnitude <= rad * rad) Strike(p);
            float gap = Ang(hero - p);
            int shots = Dual() ? 7 : 9;
            float notch = Dual() ? 0.7f : 0.45f;
            for (int k = 0; k < shots; k++)
            {
                float a = Tau * k / shots + 0.2f;
                if (InNotch(a, gap, notch)) continue;
                Shot(p, a, 200f, 11f, 0f);
            }
            Puff(p, cream, 8, 150f);
            any = true;
        }
        if (any)
        {
            Sound("slam");
            Shake(3.5f);
        }
    }

    void FinishBoss(Foe f, ref Brain b, float recover)
    {
        f.state = Recover;
        f.timer = recover;
        b.beat = 0;
        b.run = 0f;
        f.flank=-f.flank;f.rethink=0;
    }

    void StunBoss(Foe f, ref Brain b)
    {
        f.timer -= dt;
        f.vel *= Mathf.Exp(-4f * dt);
        if (f.timer <= 0f)
        {
            f.state = Recover;
            f.timer = 0.24f;
        }
    }

    void ToolBoss(Foe f, ref Brain b)
    {
        f.timer -= dt;
        if (!Dual() && !Bit(b.mask, 0) && f.timer <= 0.22f)
        {
            b.mask = SetBit(b.mask, 0);
            float gap = Ang(hero - f.pos);
            int n = plates <= 0 ? (f.kind == 'q' ? 14 : 16) : 10;
            FireRing(f.pos, gap, n, 200f, plates <= 0 ? 0.42f : 0.7f, false);
            Sound("blast");
        }
        if (f.timer <= 0f)
        {
            f.state = Idle;
            f.timer = Dual() ? 0.55f : 0.28f;
            f.pins.Clear();
        }
    }

    void RecoverBoss(Foe f, ref Brain b)
    {
        f.timer -= dt;
        Orbit(f, ref b, 0.45f);
        if (f.timer <= 0f)
        {
            f.state = Idle;
            f.timer = Dual() ? 0.42f : 0.26f;
            f.pins.Clear();
            b.mask = 0;
        }
    }

    float Px(float world) { return world * Mathf.Max(0.2f, zoom); }

    void WorldRing(Vector2 c, float r, Color col, float thick)
    {
        int seg = 28;
        Vector2 prev = P(c + Dir(0f) * r);
        for (int i = 1; i <= seg; i++)
        {
            Vector2 q = P(c + Dir(Tau * i / seg) * r);
            Line(prev, q, thick, col);
            prev = q;
        }
    }

    void WorldArc(Vector2 c, float r, float start, float span, Color col, float thick)
    {
        int seg = Mathf.CeilToInt(Mathf.Abs(span) / 0.32f);
        if (seg < 3) seg = 3;
        if (seg > 36) seg = 36;
        Vector2 prev = P(c + Dir(start) * r);
        for (int i = 1; i <= seg; i++)
        {
            float a = start + span * (i / (float)seg);
            Vector2 q = P(c + Dir(a) * r);
            Line(prev, q, thick, col);
            prev = q;
        }
    }

    void WorldDisk(Vector2 c, float r, Color col)
    {
        Vector2 s = P(c);
        int seg = 18;
        Vector2 prev = P(c + Dir(0f) * r);
        for (int i = 1; i <= seg; i++)
        {
            Vector2 q = P(c + Dir(Tau * i / seg) * r);
            Tri(s, prev, q, col);
            prev = q;
        }
    }

    void Band(Vector2 a, Vector2 b, float half, Color fill, Color edge)
    {
        Vector2 d = b - a;
        float len = d.magnitude;
        if (len < 1f || half <= 0.5f) return;
        d /= len;
        Vector2 n = Perp(d);
        void Quad(float h, Color c)
        {
            Vector2 a1 = P(a + n * h), a2 = P(a - n * h), b1 = P(b + n * h), b2 = P(b - n * h);
            Tri(a1, b1, a2, c);
            Tri(a2, b1, b2, c);
        }
        Quad(half + 7f, night);
        Quad(half, fill);
        float w = Mathf.Max(3.5f, 6f * zoom);
        Line(P(a + n * half), P(b + n * half), w, edge);
        Line(P(a - n * half), P(b - n * half), w, edge);
    }

    void Chevrons(Vector2 a, Vector2 b, float half, Color c)
    {
        Vector2 d = b - a;
        float len = d.magnitude;
        if (len < 40f) return;
        d /= len;
        Vector2 n = Perp(d);
        float scroll = reduced ? 20f : Mathf.Repeat(t * 180f, 72f);
        for (float s = scroll; s < len - 18f; s += 72f)
        {
            Vector2 p = a + d * s;
            Vector2 tip = p + d * 26f;
            Tri(P(p + n * half * 0.15f), P(tip), P(p - n * half * 0.15f), c);
        }
    }

    void Wedge(Vector2 origin, float aim, float halfAng, float radius, Color col)
    {
        int seg = 7;
        Vector2 s = P(origin);
        Vector2 prev = P(origin + Dir(aim - halfAng) * radius);
        for (int i = 1; i <= seg; i++)
        {
            float a = aim - halfAng + halfAng * 2f * (i / (float)seg);
            Vector2 q = P(origin + Dir(a) * radius);
            Tri(s, prev, q, col);
            prev = q;
        }
    }

    void DiskTell(Vector2 c, float r, float k, Color col)
    {
        WorldDisk(c, r, Fade(col, 0.28f));
        WorldRing(c, r, night, Mathf.Max(6f, 9f * zoom));
        WorldRing(c, r - 4f, col, Mathf.Max(3f, 5f * zoom));
        WorldArc(c, r - 12f, -1.5708f, Tau * Mathf.Clamp01(k), cream, Mathf.Max(3f, 5f * zoom));
        Line(P(c + new Vector2(-16f, -16f)), P(c + new Vector2(16f, 16f)), 4f, cream);
        Line(P(c + new Vector2(-16f, 16f)), P(c + new Vector2(16f, -16f)), 4f, cream);
    }

    void RayFan(Vector2 origin, float aim, int n, float step, bool hole, float length, float gapHalf, Color col)
    {
        float mid = (n - 1) * 0.5f;
        for (int i = 0; i < n; i++)
        {
            bool skip = hole && Mathf.Abs(i - mid) < 0.6f;
            float a = aim + (i - mid) * step;
            Color use = skip ? mint : col;
            Vector2 p = origin + Dir(a) * (skip ? length * 0.35f : length);
            Vector2 start=P(origin),end=P(p);
            Vector2 tangent=(end-start).normalized,norm=Perp(tangent);
            if(skip){Line(start,end,2.5f,mint);continue;}
            Line(start,end,10*zoom,Fade(night,.69f));
            Line(start,end,5*zoom,Fade(use,.87f));
            float width=Mathf.Max(1.5f,2.45f*zoom);
            float stroke=(end-start).magnitude;
            float offset=reduced?0:Mathf.Repeat(t*117,33);
            for(float x=offset;x<stroke-18;x+=33)
                Line(start+tangent*x,start+tangent*(x+12),width,cream);
            Tri(end+tangent*11,end-tangent*7+norm*7,end-tangent*7-norm*7,night);
            Tri(end+tangent*7,end-tangent*5+norm*5,end-tangent*5-norm*5,use);
        }
        if (gapHalf > 0f) Wedge(origin, aim, gapHalf, length * 0.55f, Fade(mint, 0.35f));
    }

    float Thick() { return Mathf.Max(3.5f, 6f * zoom); }

    void DrawTell(Foe f)
    {
        if (f == null || f.dead || f.hp <= 0f) return;
        if(InRun&&f.boss)return;
        if (StudioFoe(f)) { FeedTell(f); return; }
        Brain b = minds[Slot(f)];
        if (f.boss || f.kind == 'q' || f.kind == 'k') DrawBossTell(f, b);
        else DrawMobTell(f, b);
    }

    void DrawMobTell(Foe f, Brain b)
    {
        if (f.state != Wind && f.state != Act && f.state != Recover) return;
        float k = b.wind > 0.01f ? Mathf.Clamp01(b.traveled / b.wind) : 1f;
        Color hot = Hex("ff3454");
        if (f.kind == 'c' && f.state == Wind)
        {
            RayFan(f.pos, b.aim, b.lanes, b.spread, false, b.length, 0f, hot);
            return;
        }
        if (f.kind == 'j' && (f.state == Wind || f.state == Act))
        {
            DiskTell(b.to, b.radius, k, hot);
            float gap = b.aim + Mathf.PI;
            Vector2 lipA = b.to + Dir(gap - b.notch) * (b.radius + 6f);
            Vector2 lipB = b.to + Dir(gap + b.notch) * (b.radius + 6f);
            Line(P(lipA), P(lipA + Dir(gap - b.notch) * 48f), Thick(), mint);
            Line(P(lipB), P(lipB + Dir(gap + b.notch) * 48f), Thick(), mint);
            for (int i = 0; i < b.lanes; i++)
            {
                float a = gap + Tau * i / Mathf.Max(1, b.lanes);
                if (InNotch(a, gap, b.notch)) continue;
                Vector2 p = b.to + Dir(a) * (b.radius + 36f);
                Line(P(b.to + Dir(a) * (b.radius - 8f)), P(p), Thick(), gold);
            }
            return;
        }
        if ((f.kind == 'b' || f.kind == 'r') && (f.state == Wind || f.state == Act))
        {
            Vector2 end = b.from + b.dir * b.length;
            Color fill = Fade(hot, 0.38f);
            Band(b.from, end, b.half, fill, k > 0.75f ? cream : gold);
            Chevrons(b.from, end, b.half, cream);
            if (f.kind == 'b')
            {
                Band(b.from, b.from + Dir(b.aim + 0.32f) * 180f, 6f, Fade(hot, 0.45f), cream);
                Band(b.from, b.from + Dir(b.aim - 0.32f) * 180f, 6f, Fade(hot, 0.45f), cream);
            }
            return;
        }
        if (f.kind == 's' && f.pins.Count >= 4 && f.state != Idle)
        {
            float a0 = f.state == Wind ? Mathf.Clamp01(b.traveled / Mathf.Max(0.01f, b.dueA)) : 1f;
            float a1 = Mathf.Clamp01(b.traveled / Mathf.Max(0.01f, b.dueB));
            Band(f.pins[0], f.pins[1], b.half, Fade(hot, 0.35f + 0.25f * a0), a0 >= 1f ? cream : hot);
            Band(f.pins[2], f.pins[3], b.half, Fade(gold, 0.3f + 0.25f * a1), a1 >= 1f ? cream : gold);
            return;
        }
        if (f.kind == 'm' && (f.state == Wind || f.state == Act))
        {
            WorldRing(f.pos, b.radius, cyan, Thick());
            Wedge(f.pos, b.aim, b.notch, b.radius, Fade(mint, 0.38f));
            int n = Mathf.Max(3, b.lanes);
            for (int i = 0; i < n; i++)
            {
                float a = Tau * i / n;
                if (InNotch(a, b.aim, b.notch)) continue;
                float s = Wrap(a - b.aim);
                float curve = Mathf.Abs(s) < 0.001f ? 0f : Mathf.Sign(s) * b.curve;
                Vector2 p = f.pos;
                float ang = a;
                Vector2 prev = p;
                for (int sstep = 0; sstep < 7; sstep++)
                {
                    ang += curve * 0.08f;
                    p += Dir(ang) * b.speed * 0.08f;
                    Line(P(prev), P(p), 3.5f, Fade(cyan, 0.85f));
                    prev = p;
                }
            }
            if (f.state == Act && b.traveled >= b.dueA)
            {
                float flip = Mathf.Clamp01((b.traveled - b.dueA) / Mathf.Max(0.05f, b.dueB - b.dueA));
                Band(f.pos, f.pos + Dir(b.aim) * 280f, 14f, Fade(hot, 0.25f + 0.45f * flip), cream);
            }
        }
    }

    void DrawBossTell(Foe f, Brain b)
    {
        bool open = f.state == Stun || f.state == Tool;
        Color ring = open ? mint : PhaseColor(f);
        WorldRing(f.pos, f.r, night, Mathf.Max(7f, 11f * zoom));
        WorldRing(f.pos, f.r, ring, Mathf.Max(3.5f, 6f * zoom));
        if (open)
        {
            Star(P(f.pos + new Vector2(0f, -f.r - 30f)), 16f + 4f * Mathf.Sin(t * 6f), mint, t);
            return;
        }
        if (f.kind == 'q' && b.attack == 0 && (f.state == Wind || f.state == Act))
        {
            Vector2 end = b.from + b.dir * b.length;
            float k = Mathf.Clamp01(b.traveled / Mathf.Max(0.05f, b.wind));
            Band(b.from, end, b.half, Fade(Hex("ff2141"), f.state == Wind ? 0.28f + 0.2f * k : 0.5f), cream);
            Chevrons(b.from + b.dir * b.run, end, b.half * 0.7f, gold);
            WorldDisk(end, b.half * 0.55f, Fade(gold, 0.45f));
            if (f.phase >= 1 && !Dual())
            {
                Vector2 n = Perp(b.dir) * (f.r + 44f);
                Band(b.from + n, end + n, 16f, Fade(cream, 0.45f), cyan);
                Band(b.from - n, end - n, 16f, Fade(cream, 0.45f), cyan);
            }
            return;
        }
        if (f.kind == 'q' && b.attack == 5 && (f.state == Wind || f.state == Act))
        {
            Vector2 end = b.from + b.dir * b.length;
            Band(b.from, end, b.half, Fade(Hex("ff4384"), 0.4f), cream);
            Chevrons(b.from, end, b.half, cream);
            return;
        }
        if (f.kind == 'q' && (b.attack == 1 || b.attack == 3) && (f.state == Wind || f.state == Act))
        {
            if (b.attack == 1) RayFan(f.pos, b.aim, b.lanes, b.spread, true, 360f, 0.22f, PhaseColor(f));
            else
            {
                Wedge(f.pos, b.aim, b.notch, 200f, Fade(mint, 0.4f));
                WorldRing(f.pos, f.r + 48f, PhaseColor(f), 4f);
            }
        }
        if ((b.attack == 2 && f.kind == 'q') || (b.attack == 3 && f.kind == 'k'))
        {
            int n = f.pins.Count;
            for (int i = 0; i < n; i++)
            {
                float due = b.dueA + i * b.dueB;
                float kk = Mathf.Clamp01(b.traveled / Mathf.Max(0.05f, due));
                if (b.traveled > due + 0.2f) continue;
                DiskTell(f.pins[i], b.radius, kk, i % 2 == 0 ? Hex("ff3454") : gold);
            }
        }
        if (f.kind == 'k' && (b.attack == 0 || b.attack == 4 || b.attack == 6) && f.pins.Count >= 2)
        {
            int pairs = b.lanes;
            if (pairs < 1) pairs = 1;
            if (f.pins.Count < pairs * 2) pairs = f.pins.Count / 2;
            for (int i = 0; i < pairs; i++)
            {
                Vector2 a = f.pins[i * 2];
                Vector2 c = f.pins[i * 2 + 1];
                float due = i == 0 ? b.dueA : (i == 1 ? b.dueB : b.dueC);
                float kk = Mathf.Clamp01(b.traveled / Mathf.Max(0.05f, due));
                bool landed = b.traveled >= due;
                Color fill = landed ? Fade(cream, 0.75f) : Fade(i == 0 ? Hex("ff3042") : gold, 0.38f);
                Band(a, c, b.half, fill, landed ? cream : Hex("fff1a9"));
                if (!landed)
                {
                    Vector2 mid = (a + c) * 0.5f;
                    Vector2 dir = c - a;
                    float len = dir.magnitude;
                    if (len > 1f)
                    {
                        dir /= len;
                        Vector2 nrm = Perp(dir);
                        float drop = (1f - kk) * 320f;
                        Vector2 ba = a + nrm * drop;
                        Vector2 bc = c + nrm * drop;
                        Band(ba, bc, 18f, Fade(cream, 0.9f), gold);
                        Line(P(ba), P(a), 4f, Fade(gold, 0.8f));
                        Line(P(bc), P(c), 4f, Fade(gold, 0.8f));
                    }
                }
            }
            if (b.attack == 6 && pairs >= 2)
            {
                for (int i = 0; i < pairs - 1; i++)
                {
                    Vector2 a0 = f.pins[i * 2];
                    Vector2 b0 = f.pins[i * 2 + 1];
                    Vector2 a1 = f.pins[(i + 1) * 2];
                    Vector2 b1 = f.pins[(i + 1) * 2 + 1];
                    Vector2 ga = (a0 + a1) * 0.5f;
                    Vector2 gb = (b0 + b1) * 0.5f;
                    float gap = Vector2.Distance((a0 + b0) * 0.5f, (a1 + b1) * 0.5f) * 0.5f - b.half;
                    if (gap > 24f) Band(ga, gb, gap, Fade(mint, 0.33f), mint);
                }
            }
        }
        if (f.kind == 'k' && b.attack == 1 && (f.state == Wind || f.state == Act) && b.locked == b.beat + 1)
        {
            float sign = b.aim2 >= 0f ? 1f : -1f;
            Vector2 muzzle = TurretPos(f, sign);
            Band(muzzle, muzzle + Dir(b.aim) * 340f, 10f, Fade(gold, 0.45f), cream);
        }
        if (f.kind == 'k' && b.attack == 2 && (f.state == Wind || f.state == Act))
        {
            Wedge(f.pos, b.aim, b.notch, 240f, Fade(mint, 0.42f));
            WorldRing(f.pos, 210f, PhaseColor(f), 4f);
        }
    }

    void DrawFoe(Foe f)
    {
        if (f == null || f.dead || f.hp <= 0f) return;
        DrawCommuter(f);
        if (f.boss) return;
        if (f.guard > 0)
        {
            Color g = f.kind == 'j' ? cyan : gold;
            WorldRing(f.pos + new Vector2(0f, -20f), f.r + 16f, g, 4f);
            Label(f.kind == 'j' ? "ICE" : "HEAT", P(f.pos + new Vector2(0f, -f.r - 28f)), 16f, g, 1, 0);
        }
        if (f.cold > 0.05f)
        {
            for (int i = 0; i < 3; i++)
            {
                float a = t * 3f + i * Tau / 3f;
                WorldDisk(f.pos + Dir(a) * (f.r + 10f), 5f, cyan);
            }
        }
        if (f.hp < f.max && f.age > 0.2f)
        {
            Vector2 bar = P(f.pos + new Vector2(0f, f.r + 18f));
            RectFill(bar, 48f, 8f, night, 0f);
            float pct = Mathf.Clamp01(f.hp / Mathf.Max(1f, f.max));
            RectFill(bar + new Vector2((pct - 1f) * 22f, 0f), 44f * pct, 5f, f.cold > 0f ? cyan : gold, 0f);
        }
    }

}
