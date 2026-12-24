using System.Collections.Generic;
using UnityEngine;
using V = UnityEngine.Vector2;

// The crew desk, the two stalls and the two street games.
// Crew unlocks survive a new edition (PlayerPrefs). Stock, tickets, the paid gun,
// first aid and ammunition services are per run and reset in ResetShops().
public partial class Misprint
{
    // ---------------------------------------------------------------- public surface
    bool crewPip, crewMin, routeWon, overprintWon;
    bool shopping;

    // ---------------------------------------------------------------- state
    const int SH_HUB = 1, SH_SHOP = 2, SH_BOOTH = 3;
    const int SH_GUN_PRICE = 5, SH_HP_MAX = 6, SH_INK_MAX = 6;
    const string SH_KEY_PIP = "misprint.crew.pip", SH_KEY_MIN = "misprint.crew.min";

    bool shBooted, shPaidGun, shNoteGood, shHeldArmed;
    int shMode, shCur, shVendor, shTradeId = -1, shHeldId = -99;
    float shClock, shLockUntil, shNavUntil, shReopenUntil, shNoteUntil;
    string shNote = "", shTradeLabel = "";
    V shLastPointer;
    Color shBlack, shInk2, shDim, shFar, shPaper2, shTeal;

    readonly int[] shStock = { -1, -1 };          // per vendor: -1 not rolled, -2 sold
    readonly bool[] shPrizeSold = new bool[2];
    readonly bool[] shAidUsed = new bool[3];      // hub, perch, nine lives
    readonly bool[] shAmmoUsed = new bool[3];
    readonly string[] shGunLbl = { "", "" };
    readonly V[] shBPos = new V[10];
    readonly V[] shBSize = new V[10];
    readonly bool[] shBOn = new bool[10];
    readonly V[] shPts = new V[8];
    V shRc; float shRcs = 1, shRsn;

    static readonly string[] SH_CREW = { "THE COURIER", "PIP", "MIN" };
    static readonly string[] SH_FACE = { "hare8", "coat2", "coat6" };
    static readonly string[] SH_TRAIT = { "STANDARD ISSUE  /  STEADY HANDS", "WIDER CATCH  /  LIGHT ON THE WING", "RAPID DASH  /  LANDS ON HER FEET" };
    static readonly string[] SH_HOWTO = { "", "BUY AT THE PERCH  /  OR WIN PAPER ROUTE", "SELL A SPARE AT NINE LIVES  /  OR WIN OVERPRINT" };
    static readonly string[] SH_ONSHIFT = { "THE COURIER ON SHIFT", "PIP ON SHIFT", "MIN ON SHIFT" };
    static readonly string[] SH_NUM = { "No 01", "No 02", "No 03" };
    static readonly string[] SH_PAPERS = { "NO PAPERS LEFT", "1 PAPER LEFT", "2 PAPERS LEFT", "3 PAPERS LEFT", "4 PAPERS LEFT", "5 PAPERS LEFT" };

    // ---------------------------------------------------------------- booth state
    // phase: 0 ready 1 aim 2 press 3 hit 4 miss 5 dry 6 win 7 lost
    int sbPhase, sbRound, sbBag, sbPass, sbBlocked, sbShotI, sbLane, sbLastPlate, sbMoveN;
    float sbAge, sbSpeed, sbRadius, sbCar, sbTrail, sbShotAge, sbShotStart, sbSpinAge;
    bool sbTrailOn, sbShot, sbShotStopped, sbSpin, sbPrize, sbTopUp, sbRecruit;
    V sbBurst;
    string sbMsg = "", sbHead = "", sbLine1 = "", sbLine2 = "";
    readonly int[] sbPlate = new int[3];
    readonly int[] sbStep = new int[3];
    readonly int[] sbMoves = new int[96];

    const float SB_TX = 710, SB_SLOT = 427, SB_WIND = .09f, SB_TURN = .26f, SB_PY = 346;
    static readonly float[] SB_SPEED = { 235, 305, 368 };
    static readonly float[] SB_RADIUS = { 74, 68, 62 };
    static readonly float[] SB_FLIGHT = { .49f, 1.06f };
    static readonly float[] SB_PX = { 301, 640, 979 };
    // Each input is one row of the gear train. All three layouts are invertible mod 4.
    static readonly int[,,] SB_GEAR = {
        { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } },
        { { 1, 0, 0 }, { -1, 1, 0 }, { 0, 0, 1 } },
        { { 1, -1, 0 }, { -1, 1, -1 }, { 0, -1, 1 } } };
    static readonly int[,] SB_SIGN = { { -1, 1, -1 }, { 1, -1, -1 }, { 1, 1, -1 } };
    static readonly int[][] SB_PAT = {
        new[] { 0, 2 }, new[] { 1, 2 },
        new[] { 1, 1, 0, 2 }, new[] { 1, 1, 2, 2 },
        new[] { 0, 0, 1, 2, 2 }, new[] { 0, 0, 1, 1, 1, 2 } };
    static readonly string[] SB_CLUE = { "JOIN THE INK LINE", "CENTRE TURNS THE LEFT PLATE TOO", "NEIGHBOURS TURN BACKWARDS" };

    // ================================================================ entry points
    void ShBoot()
    {
        if (shBooted) return;
        shBooted = true;
        shBlack = Hex("04050d"); shInk2 = Hex("141838"); shDim = Hex("2b3368");
        shFar = Hex("1b2250"); shPaper2 = Hex("d9cda6"); shTeal = Hex("10304e");
        crewPip |= PlayerPrefs.GetInt(SH_KEY_PIP, 0) == 1;
        crewMin |= PlayerPrefs.GetInt(SH_KEY_MIN, 0) == 1;
    }

    void ResetShops()
    {
        ShBoot();
        shStock[0] = shStock[1] = -1;
        shPrizeSold[0] = shPrizeSold[1] = false;
        for (int i = 0; i < 3; i++) { shAidUsed[i] = false; shAmmoUsed[i] = false; }
        shPaidGun = false; routeWon = false; overprintWon = false;
        shopping = false; shMode = 0; shTradeId = -1; shNote = ""; shNoteUntil = 0; shHeldId = -99;
    }

    int ShKind(int r) { return r == 0 ? SH_HUB : (r == 10 || r == 13) ? SH_SHOP : (r == 11 || r == 15) ? SH_BOOTH : 0; }

    bool ShQuiet()
    {
        if (foes == null) return true;
        for (int i = 0; i < foes.Count; i++) if (foes[i] != null && !foes[i].dead) return false;
        return true;
    }

    // True while the courier stands at the counter. Handy as a gate for OpenShop().
    bool ShopNear()
    {
        if (ShKind(room) == 0 || shopping || !ShQuiet()) return false;
        float dx = hero.x, dy = hero.y + 18;
        return dx * dx + dy * dy < (room == 0 ? 250f * 250f : 215f * 215f);
    }

    void OpenShop()
    {
        ShBoot();
        float now = Time.unscaledTime;
        int kind = ShKind(room);
        if (shopping || kind == 0 || now < shReopenUntil || !ShQuiet()) return;
        shopping = true; shMode = kind; shClock = 0; receipt=-1;
        shNote = ""; shNoteUntil = 0; shTradeId = -1; shHeldId = -99;
        shLockUntil = now + .2f; shNavUntil = now + .1f; shLastPointer = pointer;
        Sound("roll");
        if (kind == SH_HUB) shCur = Mathf.Clamp(runner, 0, 2);
        else if (kind == SH_SHOP) { shVendor = room == 13 ? 1 : 0; ShRollStock(); ShCacheShop(); shCur = 0; }
        else { shVendor = room == 15 ? 1 : 0; sbLane = 0; sbLastPlate = 1; ShNewBooth(); }
    }

    void ShClose(bool quiet = false)
    {
        shopping = false; shMode = 0; shTradeId = -1; shNote = ""; shNoteUntil = 0;
        shReopenUntil = proof?0:Time.unscaledTime + .3f;
        if (!quiet) Sound("snap");
    }

    void ShSay(string text, string noise = "snap", float dur = 1.9f, bool good = false)
    {
        shNote = text; shNoteUntil = shClock + dur; shNoteGood = good; Sound(noise);
    }

    bool ShNoteLive() { return shClock < shNoteUntil; }

    void ShopTick(float delta)
    {
        ShBoot();
        if (!shopping) { ShCurb(); return; }
        shClock += delta;
        float now = Time.unscaledTime;
        if (!ShNoteLive()) shTradeId = -1;
        if (back && now >= shLockUntil) { ShClose(); return; }
        ShLayout();
        if (!shBOn[shCur]) ShFixCursor();

        bool moved = (pointer - shLastPointer).sqrMagnitude > 4f;
        shLastPointer = pointer;
        int over = ShOver();
        if(moved&&over>=0&&over!=shCur){shCur=over;if(shMode==SH_SHOP){shTradeId=-1;shNoteUntil=0;}}

        if (now >= shNavUntil)
        {
            int d = upTap ? 1 : downTap ? 2 : leftTap ? 3 : rightTap ? 4 : 0;
            if (d != 0) { ShNav(d); shNavUntil = now + .09f; }
        }
        if (shMode == SH_BOOTH && sbPhase == 1 && shCur < 2) sbLane = shCur;
        if (shMode == SH_BOOTH && sbPhase == 2 && shCur < 3) sbLastPlate = shCur;

        if (now >= shLockUntil)
        {
            if (swapPressed)
            {
                shLockUntil = now + .12f;
                if (shMode == SH_SHOP && pack != null && pack.Count > 1)
                { slot = (Mathf.Clamp(slot, 0, pack.Count - 1) + 1) % pack.Count; shTradeId = -1; Sound("snap"); }
                else if (shMode == SH_BOOTH && sbPhase == 1) { sbLane = 1 - sbLane; shCur = sbLane; Sound("snap"); }
                else if (shMode == SH_BOOTH && sbPhase == 2) ShUndo();
            }
            else
            {
                bool go = accept || interact;
                if (pressed) { go = over >= 0; if (go) shCur = over; }
                if(go){
                    shLockUntil=now+.12f;
                    int before=ink,hearts=hp;
                    ShAct(shCur);
                    if(shopping&&(ink!=before||hp!=hearts)){
                        receipt=shCur;paidAt=shClock;oldInk=before;oldHp=hearts;
                        if(!reduced)shLockUntil=now+.5f;
                    }
                }
            }
        }
        if (shopping && shMode == SH_BOOTH) ShBoothTick(delta);
    }

    // A low curb keeps the courier on the walkable side of the counter.
    void ShCurb()
    {
        int kind = ShKind(room);
        if (kind == 0) return;
        if(kind==SH_HUB)return;
        float cx = kind == SH_SHOP ? 24 : 0, w = kind == SH_BOOTH ? 68 : kind == SH_HUB ? 135 : 140;
        float x = hero.x - cx;
        if (Mathf.Abs(x) < w && hero.y > -116 && hero.y < -8)
        {
            float dx = w - Mathf.Abs(x), dy = 54 - Mathf.Abs(hero.y + 62);
            if (dx < dy) hero.x = cx + (x < 0 ? -w : w); else hero.y = hero.y < -62 ? -116 : -8;
        }
    }

    // ================================================================ layout, focus, dispatch
    void ShSet(int id, float x, float y, float w, float h) { shBPos[id] = new V(x, y); shBSize[id] = new V(w, h); shBOn[id] = true; }

    bool ShPrizeOn() { return (shVendor == 0 ? routeWon : overprintWon) && shGunLbl[1].Length > 0; }

    void ShLayout()
    {
        for (int i = 0; i < shBOn.Length; i++) shBOn[i] = false;
        if (shMode == SH_HUB)
        {
            for (int i = 0; i < 3; i++) ShSet(i, 295 + 355 * i, 380, 354, 484);
            ShSet(3, 177, 668, 279, 58); ShSet(4, 1123, 668, 215, 58);
        }
        else if (shMode == SH_SHOP)
        {
            bool prize = ShPrizeOn();
            float step=prize?267:341, left=prize?259:327;
            ShSet(0,left,535,step-3,187);
            if(prize)ShSet(1,left+step,535,step-3,187);
            ShSet(2,left+(prize?2:1)*step,535,step-3,187);
            ShSet(3,left+(prize?3:2)*step,535,step-3,187);
            if(pack!=null&&pack.Count>1){ShSet(4,422,663,518,53);ShSet(6,822,663,228,53);}
            ShSet(5, 1128, 660, 224, 54);
        }
        else if (shMode == SH_BOOTH)
        {
            ShSet(9, 1222, 52, 52, 52);
            if (sbPhase == 0) ShSet(2, 1053, 651, 289, 67);
            else if (sbPhase == 1) { ShSet(0, 529, 642, 264, 83); ShSet(1, 832, 642, 264, 83); }
            else if (sbPhase == 2) { for (int i = 0; i < 3; i++) ShSet(i, SB_PX[i], SB_PY, 300, 300); ShSet(3, 1061, 647, 209, 61); }
            else if (sbPhase >= 6) { ShSet(5, 475, 589, 283, 72); ShSet(6, 815, 589, 261, 62); }
        }
    }

    void ShFixCursor()
    {
        if (shMode == SH_HUB) shCur = 4;
        else if (shMode == SH_SHOP) shCur = shCur>=4 ? 5 : 0;
        // Mid-animation (hit, miss, dry) nothing is focused, so a mashed button cannot close the booth.
        else if (sbPhase < 3 || sbPhase >= 6) shCur = sbPhase == 0 ? 2 : sbPhase == 1 ? sbLane : sbPhase == 2 ? sbLastPlate : 5;
    }

    int ShOver()
    {
        for (int i = 0; i < shBOn.Length; i++)
            if (shBOn[i] && Mathf.Abs(pointer.x - shBPos[i].x) < shBSize[i].x * .5f && Mathf.Abs(pointer.y - shBPos[i].y) < shBSize[i].y * .5f) return i;
        return -1;
    }

    void ShNav(int d) // 1 up 2 down 3 left 4 right
    {
        int c = shCur, was = c;
        if (shMode == SH_HUB)
        {
            if (c < 3) { if (d == 3 && c > 0) c--; else if (d == 4 && c < 2) c++; else if (d == 2) c = c == 2 ? 4 : 3; }
            else if (c == 3) { if (d == 1) c = 0; else if (d == 4) c = 4; }
            else { if (d == 1) c = 2; else if (d == 3) c = 3; }
        }
        else if (shMode == SH_SHOP)
        {
            if(c<4){
                if(d==1||d==2)c=c<3&&shBOn[4]?4:5;
                else do{ c=(c+(d==3?3:1))%4; }while(!shBOn[c]);
            }else if(d==1||d==2)c=c==4?0:3;
            else if(shBOn[4])c=c==6?(d==3?4:5):6;
        }
        else if (sbPhase == 1) c = (d == 3 || d == 2) ? 0 : 1;
        else if (sbPhase == 2)
        {
            if (c > 2) { if (d == 1 || d == 3) c = sbLastPlate; }
            else if (d == 3 && c > 0) c--;
            else if (d == 4 && c < 2) c++;
            else if (d == 2) c = 3;
        }
        else if (sbPhase >= 6) c = d == 3 ? 5 : d == 4 ? 6 : c;
        if (c != was && c >= 0 && c < shBOn.Length && shBOn[c]) { shCur = c; if(shMode==SH_SHOP){shTradeId=-1;shNoteUntil=0;} Sound("snap"); }
    }

    void ShAct(int id)
    {
        if (id < 0 || id >= shBOn.Length || !shBOn[id]) return;
        if (shMode == SH_HUB)
        {
            if (id < 3) ShShift(id); else if (id == 3) ShCare(); else ShClose();
        }
        else if (shMode == SH_SHOP)
        {
            if (id < 2) ShBuyGun(id);
            else if (id == 2) ShAid(1 + shVendor, 1);
            else if (id == 3) ShAmmo(1 + shVendor);
            else if (id == 4) ShTrade();
            else if (id==6&&pack.Count>1){slot=(slot+1)%pack.Count;shTradeId=-1;shNoteUntil=0;Sound("snap");}
            else ShClose();
        }
        else
        {
            if (id == 9) ShClose();
            else if (sbPhase == 0) ShStartBooth();
            else if (sbPhase == 1) { sbLane = id; ShToss(id); }
            else if (sbPhase == 2) { if (id == 3) ShUndo(); else ShTurn(id, false); }
            else if (sbPhase == 6) { if (id == 5) ShClose(); else ShNewBooth(); }
            else if (sbPhase == 7) { if (id == 5) ShNewBooth(); else ShClose(); }
        }
    }

    // ================================================================ rules of the counter
    int ShHash(int x)
    {
        unchecked
        {
            uint h = (uint)x;
            h ^= h >> 16; h *= 0x7feb352du; h ^= h >> 15; h *= 0x846ca68bu; h ^= h >> 16;
            return (int)(h & 0x7fffffffu);
        }
    }

    float ShH01(int n) { return (ShHash(n) & 1023) / 1023f; }

    string ShUp(string s) { return string.IsNullOrEmpty(s) ? "" : s.ToUpperInvariant().Replace('\u2019', '\''); }

    string ShGunName(int id)
    {
        try { return ShUp(GunName(id)); } catch (System.Exception) { return ""; }
    }

    int ShOwned(int id)
    {
        if (pack == null) return -1;
        for (int i = 0; i < pack.Count; i++) if (pack[i] != null && pack[i].id == id) return i;
        return -1;
    }

    void ShRollStock()
    {
        if (shStock[shVendor] != -1) return;
        int lo = shVendor == 0 ? 3 : 12, n = shVendor == 0 ? 8 : 10;
        int start = ShHash(runSeed * 31 + room * 977 + 5) % n, pick = -1, any = -1;
        for (int k = 0; k < n && pick < 0; k++)
        {
            int id = lo + (start + k) % n;
            if (ShGunName(id).Length == 0) continue;
            if (any < 0) any = id;
            if (ShOwned(id) < 0) pick = id;
        }
        shStock[shVendor] = pick >= 0 ? pick : any >= 0 ? any : -2;
    }

    void ShCacheShop()
    {
        int a = shStock[shVendor];
        shGunLbl[0] = a >= 0 ? ShGunName(a) : "";
        shGunLbl[1] = ShGunName(22 + shVendor);
    }

    bool ShEnlist(int who) // 0 Pip, 1 Min
    {
        if (who == 0) { if (crewPip) return false; crewPip = true; if(!proof)PlayerPrefs.SetInt(SH_KEY_PIP, 1); }
        else { if (crewMin) return false; crewMin = true; if(!proof)PlayerPrefs.SetInt(SH_KEY_MIN, 1); }
        if(!proof)PlayerPrefs.Save();
        if(!shopping)Note(who == 0 ? "PIP JOINS THE CREW" : "MIN JOINS THE CREW");
        return true;
    }

    // One paid gun per run, whichever shelf it comes from.
    void ShBuyGun(int row)
    {
        shTradeId = -1;
        bool sold = row == 0 ? shStock[shVendor] < 0 : shPrizeSold[shVendor];
        if (sold) { ShSay("SOLD", "clang"); return; }
        if (shPaidGun) { ShSay("ONE PAID GUN PER RUN", "clang", 2.2f); return; }
        if (ink < SH_GUN_PRICE) { ShSay("NEED 5 INK", "clang"); return; }
        int id = row == 0 ? shStock[shVendor] : 22 + shVendor;
        int at = ShOwned(id);
        if (at >= 0 && pack[at].ammo >= pack[at].max) { ShSay("LOADED ALREADY", "clang"); return; }
        if (!GiveGun(id)) { ShSay("NO ROOM IN THE BAG", "clang"); return; }
        ink -= SH_GUN_PRICE; shPaidGun = true; newGun = true;
        if (row == 0) shStock[shVendor] = -2; else shPrizeSold[shVendor] = true;
        if (shVendor == 0 && ShEnlist(0)) ShSay("PIP JOINS THE CREW", "bell", 2.8f, true);
        else ShSay("SOLD", "bell", 2.2f, true);
    }

    // Half a heart, once per counter per run, and only for the wounded.
    void ShAid(int desk, int cost)
    {
        shTradeId = -1;
        if (shAidUsed[desk]) { ShSay("KIT EMPTY", "clang"); return; }
        if (hp >= SH_HP_MAX) { ShSay("FULL HEALTH", "clang"); return; }
        if (ink < cost) { ShSay("NEED 1 INK", "clang"); return; }
        hp = Mathf.Min(SH_HP_MAX, hp + 1); ink -= cost; shAidUsed[desk] = true;
        ShSay("+ 1/2 HEART", "bell", 2.2f, true);
    }

    int ShGap(bool heldOnly)
    {
        if (pack == null || pack.Count == 0) return 0;
        int n = 0, s = Mathf.Clamp(slot, 0, pack.Count - 1);
        for (int i = 0; i < pack.Count; i++)
            if ((!heldOnly || i == s) && pack[i] != null) n += Mathf.Max(0, pack[i].max - pack[i].ammo);
        return n;
    }

    void ShLoad(bool heldOnly, float part)
    {
        int s = Mathf.Clamp(slot, 0, pack.Count - 1);
        for (int i = 0; i < pack.Count; i++)
        {
            Gun g = pack[i];
            if (g == null || (heldOnly && i != s)) continue;
            g.ammo = Mathf.Min(g.max, g.ammo + Mathf.CeilToInt(g.max * part));
        }
    }

    // Perch: half a magazine for the held gun, 1 ink. Nine Lives: half a magazine all round, 2 ink.
    void ShAmmo(int desk)
    {
        shTradeId = -1;
        bool held = desk == 1; int cost = desk == 1 ? 1 : 2;
        if (shAmmoUsed[desk]) { ShSay("CRATE EMPTY", "clang"); return; }
        if (ShGap(held) == 0) { ShSay(held ? "HELD GUN IS FULL" : "ALREADY LOADED", "clang"); return; }
        if (ink < cost) { ShSay(cost == 1 ? "NEED 1 INK" : "NEED 2 INK", "clang"); return; }
        ShLoad(held, .5f); ink -= cost; shAmmoUsed[desk] = true;
        ShSay(held ? "HALF A MAGAZINE  /  HELD GUN" : "HALF A MAGAZINE ALL ROUND", "bell", 2.2f, true);
    }

    void ShTrade()
    {
        if (pack == null || pack.Count < 2) { ShSay("KEEP YOUR LAST GUN", "clang"); return; }
        if (ink > SH_INK_MAX - 2) { ShSay("INK TANK TOO FULL", "clang"); return; }
        int s = Mathf.Clamp(slot, 0, pack.Count - 1);
        Gun g = pack[s];
        if(g.id<3){ShSay("KEEP YOUR SERVICE WEAPON","clang");return;}
        if (shTradeId != g.id) { shTradeId = g.id; ShSay("PRESS AGAIN TO SELL IT", "snap", 4f); return; }
        pack.RemoveAt(s); slot = Mathf.Min(s, pack.Count - 1);
        ink = Mathf.Min(SH_INK_MAX, ink + 2); shTradeId = -1;
        if (shVendor == 1 && ShEnlist(1)) ShSay("MIN JOINS THE CREW", "bell", 2.8f, true);
        else ShSay("+ 2 INK", "bell", 2f, true);
    }

    // The cabinet at the depot: one free half heart, one free handful of rounds.
    void ShCare()
    {
        if (!shAidUsed[0] && hp < SH_HP_MAX)
        { hp = Mathf.Min(SH_HP_MAX, hp + 1); shAidUsed[0] = true; ShSay("+ 1/2 HEART", "bell", 2.2f, true); return; }
        if (!shAmmoUsed[0] && ShGap(false) > 0)
        { ShLoad(false, .25f); shAmmoUsed[0] = true; ShSay("A HANDFUL OF ROUNDS EACH", "bell", 2.2f, true); return; }
        ShSay(shAidUsed[0] && shAmmoUsed[0] ? "CABINET EMPTY" : "NOTHING YOU NEED", "clang");
    }

    // Swap the service weapon and preserve ammo share.
    void ShShift(int who)
    {
        bool ok = who == 0 || (who == 1 ? crewPip : crewMin);
        if (!ok) { ShSay(who == 1 ? "BUY AT THE PERCH OR WIN PAPER ROUTE" : "SELL MIN A SPARE OR WIN OVERPRINT", "clang", 2.8f); return; }
        if (who == runner) { ShClose(); return; }
        runner = who;
        if(pack.Count>0 && pack[0].id<3){
            Gun old=pack[0],replacement=Make(who);
            replacement.ammo=Mathf.FloorToInt((float)old.ammo/old.max*replacement.max);
            replacement.clip=Mathf.Min(replacement.clip,replacement.ammo);
            pack[0]=replacement;
        }
        Sound("bell"); Boom(hero, gold, 83); postTime=0;
        ShClose(true);
    }

    // ================================================================ the booths
    void ShNewBooth()
    {
        sbPhase = 0; sbAge = 0; sbRound = 0; sbBag = 5; sbPass = 0; sbTrailOn = false; sbShot = false; sbSpin = false;
        shCur = 2; shLockUntil = Time.unscaledTime + .18f;
        if (shVendor == 0) ShNewTram(); else ShNewProof();
    }

    void ShNext(int ph)
    {
        sbPhase = ph; sbAge = 0;
        if (ph == 0) shCur = 2; else if (ph == 1) shCur = sbLane; else if (ph == 2) shCur = sbLastPlate; else if (ph >= 6) shCur = 5;
    }

    void ShStartBooth()
    {
        if (sbPhase != 0) return;
        ShNext(shVendor == 0 ? 1 : 2);
        if (shVendor == 0) ShNewTram();
        Sound("bell");
    }

    void ShFinish(bool ok)
    {
        ShNext(ok ? 6 : 7);
        shLockUntil = Time.unscaledTime + .32f;
        sbPrize = false; sbTopUp = false; sbRecruit = false;
        if (!ok)
        {
            sbHead = "OUT OF PAPERS"; sbLine1 = ""; sbLine2 = "";
            Sound("warn"); return;
        }
        bool pip = shVendor == 0;
        sbPrize = !(pip ? routeWon : overprintWon);
        if (sbPrize)
        {
            if (ink < SH_INK_MAX) { ink++; sbTopUp = true; }
            int br = pip ? 2 : 14;
            if (bridge != null && br < bridge.Length) bridge[br] = true;
            sbRecruit = ShEnlist(shVendor);
            if (pip) routeWon = true; else overprintWon = true;
        }
        sbHead = sbRecruit ? (pip ? "PIP JOINS THE CREW" : "MIN JOINS THE CREW") : pip ? "ROUTE COMPLETE" : "MAP IN PRINT";
        string place = pip ? "PAPER CUT" : "SPLIT RUN";
        sbLine1 = sbPrize ? place + " BRIDGE OPEN" + (sbTopUp ? "   /   +1 INK" : "") : "ENCORE";
        string prize = ShGunName(22 + shVendor);
        sbLine2 = prize.Length == 0 ? "" : shPrizeSold[shVendor] ? prize + "   /   SOLD"
            : prize + "   AT THE SHELF AT " + (pip ? "THE PERCH" : "NINE LIVES");
        Sound("bell");
    }

    void ShBoothTick(float d)
    {
        sbAge += d;
        if (sbTrailOn) { sbTrail -= sbSpeed * d; if (sbTrail < -200) sbTrailOn = false; }
        if (sbPhase == 1) ShTickTram(d);
        else if (sbPhase == 2) ShTickProof(d);
        if ((sbPhase == 5 && sbAge > 1.03f) || (sbPhase == 3 && sbAge > .83f))
        {
            if (sbRound == 2) { ShFinish(true); return; }
            sbRound++;
            if (shVendor == 0) { ShNext(1); sbPass = 0; ShNewTram(); }
            else { ShNext(2); ShNewProof(); }
        }
        if (sbPhase == 4 && sbAge > .69f)
        {
            if (sbBag < 3 - sbRound) ShFinish(false);
            else { ShNext(1); sbPass++; ShNewTram(); }
        }
    }

    // ---- PAPER ROUTE. The flag is exactly one flight time ahead of the chute.
    // Two windows on the first tram, then the semaphore closes one arc per pass.
    void ShNewTram()
    {
        sbSpeed = SB_SPEED[sbRound]; sbRadius = SB_RADIUS[sbRound];
        sbCar = sbPhase == 0 ? SB_TX + sbSpeed * (SB_FLIGHT[1] + SB_WIND) : 1435;
        sbBlocked = sbRound > 0 ? (sbRound - 1 + sbPass) % 2 : -1;
        sbShot = false; sbTrailOn = false;
    }

    float ShGate(int i) { return SB_TX + sbSpeed * (SB_WIND + SB_FLIGHT[i]); }
    bool ShInWin(int i) { return i != sbBlocked && Mathf.Abs(sbCar - ShGate(i)) <= sbRadius; }
    V ShArc(float u, int i) { return new V(Mathf.Lerp(187, SB_TX, u), Mathf.Lerp(455, SB_SLOT, u) - 4 * u * (1 - u) * (i == 1 ? 281f : 115f)); }
    float ShEase(float x) { x = 1 - Mathf.Clamp01(x); return 1 - x * x * x; }

    void ShToss(int i)
    {
        if (sbPhase != 1 || sbShot || i < 0 || i > 1 || sbBag <= 0) return;
        sbShot = true; sbShotI = i; sbShotAge = 0; sbShotStart = sbCar; sbShotStopped = i == sbBlocked;
        sbBag--; Sound("shoot");
    }

    void ShTickTram(float d)
    {
        sbCar -= sbSpeed * d;
        if (!sbShot)
        {
            // Cue the leading edge, leaving the whole flash as reaction time.
            for (int i = 0; i < 2; i++)
            {
                float edge = ShGate(i) + sbRadius;
                if (i != sbBlocked && sbCar <= edge && sbCar + sbSpeed * d > edge) Sound(i == 1 ? "bell" : "snap");
            }
            if (sbCar < 345)
            {
                float last = sbCar; sbPass++; ShNewTram(); sbTrail = last; sbTrailOn = true;
            }
            return;
        }
        sbShotAge += d;
        float limit = SB_WIND + SB_FLIGHT[sbShotI] * (sbShotStopped ? .5f : 1f);
        if (sbShotAge < limit) return;
        // Resolve at the instant of impact, whatever the frame rate.
        sbCar = sbShotStart - sbSpeed * limit;
        bool hit = !sbShotStopped && Mathf.Abs(sbCar - SB_TX) <= sbRadius;
        sbBurst = ShArc(sbShotStopped ? .5f : 1f, sbShotI);
        sbMsg = hit ? "DELIVERED" : sbShotStopped ? "BLOCKED" : sbCar > SB_TX ? "TOO EARLY" : "TOO LATE";
        ShNext(hit ? 3 : 4);
        Sound(hit ? "bell" : "crash");
        if (hit && !reduced) Shake(4);
    }

    // ---- OVERPRINT. Rotate map plates by whole quarter turns until the ink line joins.
    void ShNewProof()
    {
        for (int k = 0; k < 3; k++) sbPlate[k] = 0;
        sbMoveN = 0; sbSpin = false;
        // Reverse a short solution so every sheet is solvable and never starts solved.
        bool rev = Rand(0, 1) < .5f;
        int[] pat = SB_PAT[sbRound * 2 + (Rand(0, 1) < .5f ? 0 : 1)];
        for (int q = 0; q < pat.Length; q++)
        {
            int j = pat[q];
            if (sbRound != 1 && rev) j = 2 - j;
            for (int k = 0; k < 3; k++) sbPlate[k] = ((sbPlate[k] - SB_GEAR[sbRound, j, k]) % 4 + 4) % 4;
        }
        if (sbPlate[0] == 0 && sbPlate[1] == 0 && sbPlate[2] == 0)
            for (int k = 0; k < 3; k++) sbPlate[k] = ((sbPlate[k] - SB_GEAR[sbRound, 0, k]) % 4 + 4) % 4;
    }

    void ShTurn(int i, bool backwards)
    {
        if (sbPhase != 2 || sbSpin || i < 0 || i > 2) return;
        if (!backwards)
        {
            if (sbMoveN == sbMoves.Length) { for (int q = 1; q < sbMoveN; q++) sbMoves[q - 1] = sbMoves[q]; sbMoveN--; }
            sbMoves[sbMoveN++] = i;
        }
        else sbMoveN--;
        sbSpin = true; sbSpinAge = 0;
        for (int k = 0; k < 3; k++) sbStep[k] = SB_GEAR[sbRound, i, k] * (backwards ? -1 : 1);
        Sound("roll");
    }

    void ShUndo()
    {
        if (sbPhase != 2 || sbSpin) return;
        if (sbMoveN > 0) ShTurn(sbMoves[sbMoveN - 1], true); else Sound("clang");
    }

    void ShTickProof(float d)
    {
        if (!sbSpin) return;
        sbSpinAge += d;
        if (sbSpinAge < SB_TURN) return;
        bool all = true, seat = false;
        for (int k = 0; k < 3; k++)
        {
            sbPlate[k] = ((sbPlate[k] + sbStep[k]) % 4 + 4) % 4;
            if (sbPlate[k] != 0) all = false; else if (sbStep[k] != 0) seat = true;
        }
        sbSpin = false;
        if (all) { ShNext(5); Sound("slam"); if (!reduced) Shake(5); }
        else Sound(seat ? "bell" : "snap");
    }

    // ================================================================ print furniture
    void ShSheet(Color c) { RectFill(new V(640, 360), 1280, 720, c); }

    // A sheet of stock: misregistered ink shadow, black keyline, then the colour.
    void ShPanel(V c, float w, float h, Color fill, float rot = 0, float mis = 7, Color? ghost = null)
    {
        RectFill(c + new V(mis, mis), w, h, ghost ?? red, rot);
        RectFill(c, w + 8, h + 8, shBlack, rot);
        RectFill(c, w, h, fill, rot);
    }

    float ShFit(string s, float h, float maxW, int font)
    {
        float k = font == 2 ? .64f : font == 1 ? .47f : .56f;
        float w = s.Length * h * k;
        return w > maxW && w > 0 ? h * maxW / w : h;
    }

    void ShText(string s, V c, float h, Color col, int font = 1, int align = 0, float maxW = 0)
    {
        if (string.IsNullOrEmpty(s)) return;
        if (maxW > 0) h = ShFit(s, h, maxW, font);
        Label(s, c, h, col, font, align);
    }

    // Display type with a second plate printed slightly off.
    void ShGhost(string s, V c, float h, Color col, Color ghost, int font = 2, int align = 0, float maxW = 0)
    {
        if (string.IsNullOrEmpty(s)) return;
        if (maxW > 0) h = ShFit(s, h, maxW, font);
        Label(s, c + new V(h * .05f, h * .05f), h, ghost, font, align);
        Label(s, c, h, col, font, align);
    }

    void ShReg(V c, float r, Color col)
    {
        Ring(c, r, r, 2, col); Ring(c, r * .45f, r * .45f, 2, col);
        Line(c - new V(r * 1.6f, 0), c + new V(r * 1.6f, 0), 2, col);
        Line(c - new V(0, r * 1.6f), c + new V(0, r * 1.6f), 2, col);
    }

    void ShCrop(V c, float w, float h, Color col)
    {
        for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            {
                V k = new V(c.x + sx * w * .5f, c.y + sy * h * .5f);
                Line(k + new V(sx * 6, 0), k + new V(sx * 24, 0), 2, col);
                Line(k + new V(0, sy * 6), k + new V(0, sy * 24), 2, col);
            }
    }

    void ShBar(V at, float s)
    {
        RectFill(at + new V(s * 2, 0), s * 5 + 6, s + 6, shBlack);
        RectFill(at, s, s, cyan); RectFill(at + new V(s, 0), s, s, red); RectFill(at + new V(s * 2, 0), s, s, gold);
        RectFill(at + new V(s * 3, 0), s, s, cream); RectFill(at + new V(s * 4, 0), s, s, night);
    }

    void ShHalftone(V at, int cols, int rows, float step, float r, Color c)
    {
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                float k = r * (1f - x / (float)cols);
                if (k < .8f) continue;
                Oval(at + new V(x * step + (y % 2) * step * .5f, y * step * .86f), k, k, c);
            }
    }

    void ShMeters(V at)
    {
        for (int j = 0; j < 6; j++)
        {
            V q = at + new V(j * 26, 0);
            RectFill(q, 22, 22, shBlack); RectFill(q, 16, 16, ink > j ? cyan : shDim);
        }
        Label("INK", at + new V(6 * 26 - 2, 0), 22, cyan, 1, -1);
        for (int j = 0; j < 6; j++)
        {
            V q = at + new V(232 + j * 23, 0);
            Oval(q, 10, 10, shBlack); Oval(q, 7, 7, hp > j ? red : shDim);
        }
        Label("HP", at + new V(232 + 6 * 23 - 4, 0), 22, red, 1, -1);
    }

    void ShButton(int id, string label, Color fill, float textH = 30)
    {
        if (!shBOn[id]) return;
        bool hot = shCur == id;
        V c = shBPos[id] + (hot ? new V(0, -4) : V.zero), s = shBSize[id];
        Stroke(c+Y*4,s.x*1.13f,s.y,night,-.035f);Stroke(c,s.x*1.1f,s.y,hot?gold:stock,-.035f);
        ShText(label,c,textH,night,2,0,s.x-40);
        if (hot)
        {
            float x = c.x - s.x * .5f;
            Tri(new V(x - 30, c.y - 14), new V(x - 6, c.y), new V(x - 30, c.y + 14), shBlack);
            Tri(new V(x - 27, c.y - 9), new V(x - 11, c.y), new V(x - 27, c.y + 9), red);
        }
    }

    void ShIcon(int kind, V c, float s)
    {
        if (kind == 0)
        {
            Line(c + new V(-18, -2) * s, c + new V(-27, 24) * s, 18 * s, shBlack);
            RectFill(c + new V(2, -6) * s, 66 * s, 22 * s, shBlack);
            RectFill(c + new V(2, -6) * s, 58 * s, 14 * s, night);
            RectFill(c + new V(14, -9) * s, 26 * s, 3 * s, cyan);
            Star(c + new V(42, -6) * s, 13 * s, red, shClock * 2);
        }
        else if (kind == 1)
        {
            Oval(c + new V(-11, -7) * s, 15 * s, 15 * s, shBlack); Oval(c + new V(11, -7) * s, 15 * s, 15 * s, shBlack);
            Tri(c + new V(-27, -2) * s, c + new V(27, -2) * s, c + new V(0, 30) * s, shBlack);
            Oval(c + new V(-11, -7) * s, 11 * s, 11 * s, red); Oval(c + new V(11, -7) * s, 11 * s, 11 * s, shPaper2);
            Tri(c + new V(-21, 0) * s, c + new V(0, 0) * s, c + new V(0, 23) * s, red);
            Tri(c + new V(0, 0) * s, c + new V(21, 0) * s, c + new V(0, 23) * s, shPaper2);
            RectFill(c + new V(0, 2) * s, 3 * s, 42 * s, shBlack);
        }
        else
        {
            for (int q = 0; q < 3; q++)
            {
                V b = c + new V(-22 + q * 22, 0) * s;
                RectFill(b + new V(0, 5) * s, 17 * s, 34 * s, shBlack); Oval(b + new V(0, -12) * s, 8.5f * s, 13 * s, shBlack);
                Oval(b + new V(0, -11) * s, 5.5f * s, 10 * s, red); RectFill(b + new V(0, 6) * s, 11 * s, 26 * s, gold);
            }
        }
    }

    void ShRotSet(V c, float a) { shRc = c; shRcs = Mathf.Cos(a); shRsn = Mathf.Sin(a); }
    V ShR(float x, float y) { return new V(shRc.x + x * shRcs - y * shRsn, shRc.y + x * shRsn + y * shRcs); }

    void ShSparks(V c, float a, Color col)
    {
        if (a >= 1 || a < 0) return;
        float fade = 1 - a * a, e = ShEase(a);
        for (int i = 0; i < 14; i++)
        {
            float u = Mathf.PI + ShH01(i * 7 + 3) * Mathf.PI, dd = (65 + ShH01(i * 13 + 5) * 145) * e;
            V q = c + new V(dd * Mathf.Cos(u), dd * Mathf.Sin(u) - a * 110 + 125 * a * a);
            if (i % 3 == 0) RectFill(q, 16, 6, Fade(col, fade), u + 4 * a);
            else Star(q, 6 + ShH01(i * 5) * 10, Fade(i % 2 == 0 ? cream : col, fade), a * 4 + i);
        }
    }

    void ShNews(V c, float rot, float k)
    {
        RectFill(c + new V(4, 5) * k, 63 * k, 31 * k, Fade(shBlack, .5f), rot);
        RectFill(c, 69 * k, 37 * k, shBlack, rot);
        RectFill(c, 63 * k, 31 * k, cream, rot);
        RectFill(c, 55 * k, 5 * k, night, rot);
        RectFill(c, 10 * k, 35 * k, red, rot);
    }

    // ================================================================ screens
    void ShopDraw()
    {
        ShBoot();
        if (!shopping) return;
        ShLayout();
        if (shMode == SH_HUB) ShDrawHub();
        else if (shMode == SH_SHOP) ShDrawShop();
        else ShDrawBooth();
        if(!reduced&&shClock<.17f)Sprite("shade",mid,1320,760,0,false,Fade(soot,.8f*(1-shClock/.17f)));
    }

    // ---------------------------------------------------------------- the crew desk
    void DeskButton(int id,string text){
        if(!shBOn[id])return;
        V p=shBPos[id];
        if(id==shCur)Stroke(p,shBSize[id].x,58,gold);
        if(!usingTouch&&(id==5||id==4&&shMode==SH_HUB))Keycap(pad?"B":"Esc",p-X*71,57);
        float size=Mathf.Min(22,(shBSize[id].x-54)/Mathf.Max(1,Measure(text,1,0)));
        Label(text,p,size,id==shCur?night:cream,0);
    }
    Texture2D insideCounter,emptyTill;
    void ShDrawHub(){
        if(insideCounter==null)insideCounter=Resources.Load<Texture2D>("Streets/Counter");
        backdrop.mainTexture=insideCounter;StreetPlate(V.zero,640,360);
        float time=reduced?0:shClock;
        Glow(new V(932,158),250,188,Fade(Hex("ffb03b"),.15f+.01f*Mathf.Sin(time*3)));
        if(!reduced){
            V clock=new V(666,138);
            Line(clock,clock+Dir(-1.57f+Mathf.Floor(time%60)*Mathf.PI/30)*38,1.65f,Hex("8c2922"));
            for(int i=0;i<28;i++){
                float y=Mathf.Repeat(time*(24+12*(i%4))+143*i,333);
                V at=new V(i%2==0?10+(i*87)%117:1196+(i*73)%80,102+y);
                Line(at,at+new V(-1,13),1.1f,Fade(cream,.19f));
                Oval(at+new V(-1,13),1.1f,2,Fade(cream,.42f));
            }
            for(int j=0;j<4;j++){
                float u=Mathf.Repeat(time*.31f+j*.25f,1);
                V at=new V(831+8*Mathf.Sin(u*7),505-82*u);
                Ring(at,4+10*u,9+14*u,1.45f,Fade(cream,.19f*(1-u)),1.46f,2.48f);
            }
            Glow(new V(397,479),91,79,Fade(Hex("bbd7e3"),Mathf.Pow(Mathf.Max(0,Mathf.Sin(time*1.77f)),11)*.19f));
        }
        int who=shCur<3?shCur:runner;
        bool ok=who==0||(who==1?crewPip:crewMin);
        for(int i=0;i<3;i++){
            V p=new V(shBPos[i].x,597);
            bool hot=shCur==i;
            if(hot){
                V light=p-new V(0,226);
                Glow(light,208,248,Fade(gold,.14f));
                Sprite("flourish",p+Y*24,155,17,-.06f,false,gold);
                Sprite("rack"+i,p-X*134,100,0,-.21f);
            }
            ShadowText(i==0?"COURIER":i==1?"PIP":"MIN",p,hot?41:33,hot?gold:stock,2);
            if(i==runner)Star(p+X*(i==0?86:49),12,gold,.16f);
        }
        bool aid=!shAidUsed[0]&&hp<SH_HP_MAX,ammo=!shAmmoUsed[0]&&ShGap(false)>0;
        DeskButton(3,aid?"Free first aid":ammo?"Free ammo":"Supplies");
        DeskButton(4,"Leave");
        if(ShNoteLive())ShadowText(shNote,new V(640,669),17,shNoteGood?mint:gold);
        else if(shCur==3)VitalSigns(new V(595,659));
        else if(shCur!=4){
            if(!ok){
                string need=who==1?"Buy at The Perch or win Paper Route":"Sell at Nine Lives or win Overprint";
                ShadowText(need,new V(640,669),20,stock);
            }else{
                ShadowText(who==0?"Steady aim":who==1?"Wider catch":"Faster roll",new V(640,669),21,stock);
                if(who!=runner)Keycap(usingTouch?"Tap":pad?"A":"F",new V(524,669),51);
            }
        }
    }

    // ---------------------------------------------------------------- the stalls
    void ShHeldCache()
    {
        int id = -1; string nm = "";
        if (pack != null && pack.Count > 0)
        {
            Gun g = pack[Mathf.Clamp(slot, 0, pack.Count - 1)];
            if (g != null) { id = g.id; nm = g.name; }
        }
        bool armed = id >= 0 && shTradeId == id;
        if (id == shHeldId && armed == shHeldArmed) return;
        shHeldId = id; shHeldArmed = armed;
        nm = ShUp(nm); if (nm.Length == 0 && id >= 0) nm = ShGunName(id);
        shTradeLabel = id<3?"SERVICE WEAPON":armed ? "CONFIRM  /  SELL " + nm : "SELL " + nm + "  /  +2 INK";
    }

    int receipt=-1,oldInk,oldHp;
    float paidAt;
    float TickReceipt=>reduced||receipt<0?1:Mathf.Clamp01((shClock-paidAt)*2);
    int ShelfCost(int id)=>id==0||id==1?5:id==2?1:id==3?1+shVendor:0;
    bool Gone(int id)=>id==0?shStock[shVendor]<0:id==1?shPrizeSold[shVendor]:id==2?shAidUsed[1+shVendor]:id==3&&shAmmoUsed[1+shVendor];
    void Merchandise(int id){
        if(!shBOn[id])return;
        V p=shBPos[id];
        bool hot=id==shCur,empty=Gone(id),closed=id<2&&shPaidGun;
        int price=ShelfCost(id);
        V tag=p+Y*60;
        Oval(p-Y*5,104,21,Fade(soot,.53f));
        if(!empty){
            V item=p-Y*(hot?45:29);
            if(hot)Glow(item,164,87,Fade(gold,.38f));
            if(id<2)Sprite("rack"+(id==0?shStock[shVendor]:22+shVendor),item,hot?201:173,0,-.15f,false,closed?Fade(stock,.39f):Color.white);
            else if(id==2)Sprite("pulse1",item,hot?91:80,0,-.15f);
            else ShIcon(2,item,hot?1.43f:1.22f);
            Line(p,tag-Y*12,2,night);
        }
        Stroke(tag,187,49,hot?gold:stock,id%2==0?-.05f:.04f);
        if(receipt==id&&TickReceipt<.84f){Sprite("flourish",tag,93,13,-.12f,false,rust);}
        else if(empty||closed)Label(empty?"SOLD":"LIMIT",tag,28,rust,2);
        else{
            float x=tag.x-price*11;
            Label(price.ToString(),new V(x-6,tag.y),26,ink<price?rust:night,2);
            for(int k=0;k<price;k++)Sprite("bead1",new V(x+19+20*k,tag.y),20,0);
        }
        if(hot)Sprite("dart",tag-X*111,30,0,0,false,gold);
    }
    void ShDrawShop(){
        bool pip=shVendor==0;
        ShHeldCache();
        if(runner==shVendor+1)Painting(ref emptyTill,"Till");
        else if(pip)Painting(ref perch,"Perch");else Painting(ref lives,"Lives");
        Glow(new V(650,127),141,144,Fade(gold,.18f));
        ShadowText(pip?"THE PERCH":"NINE LIVES",new V(881,214),58,stock,2);
        Sprite("flourish",new V(881,252),250,18,-.026f,false,red);
        int index=shCur<2?(shCur==0?shStock[shVendor]:22+shVendor):-1;
        string item=Gone(shCur)?"Sold out":index>=0?Book[index].name.Replace('’','\''):shCur==2?"First aid":shCur==3?pip?"Spare clip":"Rearm":shCur==4?pack[slot].name.Replace('’','\''):"";
        string msg=Gone(shCur)?"":shCur<2?shPaidGun?"Limit reached":"One gun per run":shCur==2?hp>=6?"Full health":"+ 1/2 heart":shCur==3?pip?"+ 50%    Held gun":"+ 50%    All guns":shCur==4&&pack[slot].id>=3?"+ 2 ink":"";
        V a=new V(913,308);
        if(ShNoteLive()&&(!shNoteGood||TickReceipt>=.84f)){
            ShadowText(shNote.Replace("  /  ","   "),a,Mathf.Min(24,519/Mathf.Max(1,Measure(shNote,1,0))),shNoteGood?mint:gold);
        }else if(TickReceipt>=.84f)ShadowText(item,a,32,gold);
        if(TickReceipt>=.84f)ShadowText(msg,a+Y*50,21,stock);
        V wallet=new V(1091,202);
        VitalSigns(wallet);
        for(int j=0;j<4;j++)Merchandise(j);
        float beat=TickReceipt;
        if(beat<1){
            for(int k=0;k<Mathf.Abs(oldInk-ink);k++){
                float u=Mathf.Clamp01(beat*1.4f-.077f*k);
                V from=wallet+new V((ink>oldInk?oldInk+k:oldInk-1-k)*21-10,33);
                V q=V.Lerp(from,runner==shVendor+1?new V(422,290):shBPos[receipt],ink>oldInk?1-u:u)+Y*(78*Mathf.Sin(u*Mathf.PI));
                if(u>0&&u<1)Sprite("bead1",q,25,0);
            }
            if(hp>oldHp)Sprite("pulse1",V.Lerp(shBPos[2],wallet+X*(43*(oldHp/2)),beat),48,0);
        }else if(shCur<4&&!Gone(shCur)&&!(shPaidGun&&shCur<2)){
            int cost=ShelfCost(shCur);
            for(int i=0;i<cost;i++){
                V p=wallet+new V((ink>=cost?ink-i-1:i)*21-10,33);
                Ring(p,10,14,2,ink>=cost?gold:red);
            }
        }
        DeskButton(4,shTradeLabel.Replace("  /  ","   "));
        DeskButton(6,usingTouch?"Swap":pad?"RB   Swap":"R   Swap");
        DeskButton(5,"Leave");
    }

    // ---------------------------------------------------------------- booth chrome
    void ShDrawBooth()
    {
        bool pip = shVendor == 0;
        if (pip) ShDrawRoute(); else ShDrawProof();
        Sprite("leaf",mid,1280,720,0,false,Fade(stock,.15f));
        Sprite("shade",mid,1460,846,0,false,Fade(soot,.51f));
        if(sbPhase==1){ShThrowButton(0);ShThrowButton(1);}

        Stroke(new V(177,60),417,88,soot,-.044f);
        ShGhost(pip ? "PAPER ROUTE" : "OVERPRINT", new V(177, 59), 50, cream, pip ? red : cyan, 2, 0, 290);

        int count = sbRound + (sbPhase == 6 || sbPhase == 3 || sbPhase == 5 ? 1 : 0);
        Stroke(new V(1001,60),339,72,soot,.025f);
        for (int j = 0; j < 3; j++)
        {
            bool on = count > j, here = j == sbRound;
            V q = new V(1001 + (j - 1) * 76, 60);
            RectFill(q, 58, 38, on ? gold : here ? cream : shDim);
            if (pip) { Line(q + new V(-28, -18), q + new V(0, 3), 3, shBlack); Line(q + new V(0, 3), q + new V(28, -18), 3, shBlack); }
            else { RectFill(q + new V(0, -10), 44, 7, night); Line(q + new V(-20, 2), q + new V(20, 2), 2, night); Line(q + new V(-20, 10), q + new V(20, 10), 2, night); }
            if (on)
            {
                Oval(q + new V(3, 0), 17, 17, shBlack); Oval(q + new V(3, 0), 14, 14, red);
                Line(q + new V(-5, 0), q + new V(1, 6), 4, cream); Line(q + new V(1, 6), q + new V(11, -6), 4, cream);
            }
        }

        if (sbPhase == 0)
        {
            RectFill(new V(640, 652), 1280, 138, shBlack);
            Line(new V(0, 584), new V(1280, 584), 3, pip ? red : cyan);
            Sprite("rack"+(pip?1:2),new V(120,651),137,0,-.17f);
            ShText(pip?"HIGH  /  LOW":"TURN TO JOIN",new V(235,650),38,stock,2,-1);
            if(pip){
                for(int i=0;i<5;i++)Sprite("dart",new V(531+58*i,650),42,0,-.13f,false,gold);
            }else{
                Ring(new V(650,649),35,35,4,gold,-2.4f,4.1f);
                Sprite("dart",new V(649,684),28,0,2.9f,false,gold);
                for(int i=-1;i<=1;i++)Line(new V(620+i*69,649),new V(679+i*69,649),5,cyan);
            }
            ShButton(2, pip ? "DELIVER" : "PRINT", cream, 36);
            if (!(pip ? routeWon : overprintWon))
            {
                Stroke(new V(620,60),490,54,night,.02f);
                ShText(pip ? "PAPER CUT BRIDGE" : "SPLIT RUN BRIDGE", new V(620, 60), 24, cyan, 1, 0, 380);
            }
        }
        else if (sbPhase >= 6) ShDrawResult();

        // Close stamp.
        bool hot = shCur == 9;
        V x = shBPos[9];
        Oval(x + new V(3, 3), 25, 25, red); Oval(x, 26, 26, shBlack); Oval(x, 21, 21, hot ? gold : cream);
        Line(x + new V(-9, -9), x + new V(9, 9), 5, night); Line(x + new V(-9, 9), x + new V(9, -9), 5, night);
    }

    void ShDrawResult()
    {
        bool win = sbPhase == 6, pip = shVendor == 0;
        ShSheet(Fade(shBlack, .7f));
        float k = .94f + .06f * ShEase(sbAge / .22f);
        V c = new V(640, 330);
        Stroke(c,1150*k,382*k,night,-.03f);
        Glow(new V(352,338),183,174,Fade(win?gold:stock,.21f));
        Sprite(pip ? "coat2" : "coat6", new V(352, 334 + (reduced ? 0 : Mathf.Sin(shClock * 4) * 3)), 0, 208, 0, !pip);
        ShGhost(sbHead, new V(770, 238), 58, win ? gold : cream, red, 2, 0, 540);
        Line(new V(500, 284), new V(1040, 284), 2, shDim);
        ShText(sbLine1, new V(770, 326), 32, cyan, 1, 0, 540);
        ShText(sbLine2, new V(770, 380), 25, cream, 1, 0, 540);
        Sprite("flourish",new V(770,432),207,17,-.06f,false,red);
        ShButton(5, win ? "BACK" : "RETRY", cream, 34);
        ShButton(6, win ? "AGAIN" : "LEAVE", cream, 30);
    }

    // ---------------------------------------------------------------- PAPER ROUTE
    void ShSky()
    {
        ShSheet(night);
        RectFill(new V(640, 270), 1280, 140, shInk2);
        RectFill(new V(640, 400), 1280, 130, shDim);
        RectFill(new V(640, 510), 1280, 100, Fade(sbRound == 1 ? cyan : red, sbRound == 2 ? .55f : .4f));
        V sun = new V(953 - sbRound * 55, 185 + sbRound * 31);
        Glow(sun, 260, 260, Fade(gold, .32f));
        Oval(sun + new V(7, 7), 116, 116, Fade(red, .8f));
        Oval(sun, 116, 116, sbRound == 2 ? cream : gold);
        for (int i = 0; i < 6; i++) RectFill(sun + new V(0, 38 + i * 14), 240, 2 + i, shDim);
        ShReg(new V(64, 150), 10, Fade(cream, .5f));
        if (!reduced)
            for (int j = 0; j < 4; j++)
            {
                float bx = 1280 - ((shClock * 56 + j * 350) % 1540), by = 120 + Mathf.Sin(j * 2f) * 18 + 11 * j, fl = Mathf.Sin(shClock * 6 + j) * 6;
                Line(new V(bx - 12, by - fl), new V(bx, by + 1), 2.4f, cream); Line(new V(bx, by + 1), new V(bx + 12, by - fl), 2.4f, cream);
            }
        for (int d = 0; d < 2; d++)
        {
            Color c = d == 0 ? shFar : shBlack;
            for (int j = -1; j < 20; j++)
            {
                int h = ShHash(j * 7 + d * 131 + sbRound * 17 + 40);
                float x = j * 68 + (h % 10), y = 232 + ((h >> 4) % 140) + d * 84, w = 47 + ((h >> 12) % 46);
                RectFill(new V(x + w * .5f, (y + 560) * .5f), w, 560 - y, c);
                if (j % 3 == 0) Line(new V(x + w * .47f, y), new V(x + w * .47f, y - 44), 4, c);
                for (int q = 0; q < 3; q++)
                    if (((h >> (18 + q)) & 1) == 1)
                        RectFill(new V(x + 10 + q * w * .26f, y + 16 + q * 19), w * .14f, 8, Fade(q == 1 ? cream : gold, d == 0 ? .45f : .8f));
            }
        }
        // Catenary, viaduct and rail.
        Line(new V(0, 128), new V(1280, 136), 3, shBlack);
        for (int s = 0; s < 2; s++)
        {
            float px = s == 0 ? 25 : 1215;
            RectFill(new V(px, 330), 12, 440, shBlack); RectFill(new V(px, 136), 86, 9, shBlack);
        }
        RectFill(new V(640, 640), 1280, 172, shInk2);
        for (float x = -10; x < 1380; x += 115)
        {
            Line(new V(x, 558), new V(x + 53, 605), 11, shBlack); Line(new V(x + 53, 605), new V(x + 112, 558), 11, shBlack);
        }
        RectFill(new V(640, 547), 1280, 8, gold); RectFill(new V(640, 555), 1280, 6, shBlack);
    }

    void ShTram(float x, bool hit, bool old)
    {
        float r = sbRadius;
        V o = new V(x, SB_SLOT);
        if (hit && !reduced) o.y += Mathf.Sin(sbAge * 23) * Mathf.Exp(-sbAge * 7) * 9;
        bool glow = hit || (!old && !sbShot && sbPhase <= 1 && (ShInWin(0) || ShInWin(1)));
        Color body = sbRound == 0 ? red : sbRound == 1 ? cyan : gold;
        // Paired bogies. The spokes follow distance, not frame time.
        RectFill(o + new V(0, 98), 228, 21, shBlack);
        for (int k = -1; k <= 1; k += 2)
            for (int j = -1; j <= 1; j += 2)
            {
                V wc = o + new V(k * 78 + j * 18, 102);
                Oval(wc, 16, 16, shBlack); Oval(wc, 11, 11, shDim);
                V sp = Dir(x / 14f) * 9; Line(wc - sp, wc + sp, 3, shBlack);
            }
        RectFill(o + new V(6, 58), 264, 86, Fade(shBlack, .5f));
        RectFill(o + new V(0, 52), 274, 96, shBlack);
        RectFill(o + new V(0, 46), 264, 76, body);
        RectFill(o + new V(0, 90), 264, 12, shInk2);
        RectFill(o + new V(0, 14), 250, 6, cream);
        for (int k = -1; k <= 1; k += 2)
        {
            RectFill(o + new V(84 * k, 42), 73, 34, shBlack);
            RectFill(o + new V(84 * k - 17, 42), 28, 26, k < 0 ? cream : gold);
            RectFill(o + new V(84 * k + 17, 42), 28, 26, k < 0 ? gold : cream);
            for (int l = 0; l < 5; l++) Line(o + new V(84 * k - 20 + l * 10, 66), o + new V(84 * k - 21 + l * 10, 75), 4, shInk2);
        }
        RectFill(o + new V(0, 50), 76, 57, shBlack); RectFill(o + new V(0, 50), 68, 49, cream);
        Line(o + new V(-32, 29), o + new V(0, 51), 4, night); Line(o + new V(0, 51), o + new V(32, 29), 4, night);
        Oval(o + new V(0, 50), 8, 8, shBlack); Oval(o + new V(0, 50), 6, 6, red);
        Tri(o + new V(-136, 62), o + new V(-273, 76), o + new V(-273, 30), Fade(cream, .2f));
        Oval(o + new V(-134, 55), 11, 11, shBlack); Oval(o + new V(-134, 55), 8, 8, cream);
        Oval(o + new V(133, 56), 8, 8, shBlack); Oval(o + new V(133, 56), 5, 5, red);
        RectFill(o + new V(0, 11), 292, 15, shBlack); RectFill(o + new V(0, 11), 284, 8, shInk2);
        // The roof chute: this is what the paper has to land in.
        if (glow) Glow(o, 97, 97, Fade(gold, .75f));
        RectFill(o + new V(0, 4), r * 2 + 20, 28, shBlack);
        RectFill(o + new V(0, 4), r * 2 + 12, 20, glow ? cream : gold);
        RectFill(o + new V(0, 4), r * 2, 9, night);
        if (hit)
        {
            float u = Mathf.Clamp01(sbAge / .27f);
            if (u < 1) ShNews(o + new V((SB_TX - sbCar) * (1 - ShEase(u)), -16 + u * 20), -.22f + u * .2f, 1 - u * .6f);
        }
        for (int k = -1; k <= 1; k += 2)
        {
            RectFill(o + new V(k * r, -4), 20, 40, shBlack);
            RectFill(o + new V(k * r, -4), 14, 34, glow ? cyan : gold);
            Tri(o + new V(k * r, -29), o + new V(k * r - 18, -53), o + new V(k * r + 18, -53), shBlack);
            Tri(o + new V(k * r, -34), o + new V(k * r - 12, -50), o + new V(k * r + 12, -50), glow ? cream : gold);
        }
    }

    void ShGuide(int i)
    {
        bool blocked = sbBlocked == i, lit = sbPhase <= 1 && !sbShot && ShInWin(i);
        Color c = i == 1 ? cyan : gold;
        float x = ShGate(i), y = i == 1 ? 245 : 322, ph = reduced ? 0 : (shClock * 3) % 1f;
        for (int j = 0; j < 16; j++)
        {
            float u = (j + ph) / 16f;
            if (blocked && u >= .49f) continue;
            V q = ShArc(u, i);
            if (lit) Oval(q, 7, 7, shBlack);
            Oval(q, lit ? 5 : 3.2f, lit ? 5 : 3.2f, blocked ? shPaper2 : c);
        }
        if (blocked)
        {
            // The arm drops from above on the high arc and rises from the viaduct on the low one.
            V q = ShArc(.5f, i);
            float a = i == 1 ? 96 : q.y + 14, b = i == 1 ? q.y - 14 : 552;
            RectFill(new V(q.x, (a + b) * .5f), 16, b - a, shBlack);
            for (float s = a + 20; s < b - 10; s += 29) RectFill(new V(q.x, s), 14, 9, gold);
            Oval(q + new V(4, 4), 33, 33, Fade(shBlack, .5f));
            Oval(q, 35, 35, shBlack); Oval(q, 29, 29, red); Ring(q, 23, 23, 3, cream);
            Line(q + new V(-10, -10), q + new V(10, 10), 6, cream); Line(q + new V(-10, 10), q + new V(10, -10), 6, cream);
            return;
        }
        if (sbShot || sbPhase > 1) return;
        for (float h = y + 41; h < SB_SLOT - 7; h += 14) Line(new V(x, h), new V(x, h + 6), lit ? 6 : 3, lit ? cream : c);
        float k = lit ? 1.12f : 1f;
        Tri(new V(x - 24 * k, y + 16 * k), new V(x, y + 46 * k), new V(x + 24 * k, y + 16 * k), shBlack);
        Tri(new V(x - 17 * k, y + 18 * k), new V(x, y + 39 * k), new V(x + 17 * k, y + 18 * k), c);
        ShPanel(new V(x, y), 108 * k, 39 * k, lit ? cream : c, 0, 5, lit ? red : shBlack);
        Label(i == 1 ? "HIGH" : "LOW", new V(x, y + 1), 28 * k, night, 2);
        if (lit) { Star(new V(x - 72, y), 13, cream, shClock * 5); Star(new V(x + 72, y), 13, cream, shClock * 5); }
    }

    void ShThrowButton(int i)
    {
        if (!shBOn[i]) return;
        bool hot = shCur == i, blocked = sbBlocked == i, lit = !sbShot && ShInWin(i);
        Color c = i == 1 ? cyan : gold;
        V q = shBPos[i] + (hot ? new V(0, -5) : V.zero);
        Stroke(q+Y*6,306,84,hot?red:night,-.035f);
        Stroke(q,299,78,blocked?shDim:lit?cream:c,-.035f);
        Color tc = blocked ? shPaper2 : night;
        if (blocked)
        {
            Line(q + new V(-96, -14), q + new V(-68, 14), 6, red); Line(q + new V(-96, 14), q + new V(-68, -14), 6, red);
        }
        else
        {
            // A little arc glyph, taller for the high throw.
            float top = i == 1 ? -30 : -8;
            V a = q + new V(-106, 12), b = q + new V(-80, top), e = q + new V(-54, 12);
            Line(a, b, 4, tc); Line(b, e, 4, tc);
            Tri(e + new V(-12, -6), e + new V(4, 6), e + new V(4, -12), tc);
        }
        Label(i == 1 ? "HIGH" : "LOW", q + new V(26, 1), 44, tc, 2);
        if (hot)
        {
            Tri(q + new V(-164, -16), q + new V(-138, 0), q + new V(-164, 16), shBlack);
            Tri(q + new V(-161, -11), q + new V(-143, 0), q + new V(-161, 11), red);
        }
    }

    void ShDrawRoute()
    {
        bool hit = sbPhase == 3, miss = sbPhase == 4;
        ShSky();
        ShGuide(0); ShGuide(1);
        if (sbTrailOn && sbTrail > -174) ShTram(sbTrail, false, true);
        // Hold just long enough to see the catch, then clear the stage.
        float dep = hit || miss ? Mathf.Clamp01((sbAge - .19f) / (hit ? .62f : .48f)) : 0;
        ShTram(Mathf.Lerp(sbCar, -196, dep * dep), hit, false);

        // The platform, the bundle and the keeper.
        RectFill(new V(142, 552), 290, 98, shBlack); RectFill(new V(140, 552), 282, 92, shDim);
        for (int j = 0; j < 3; j++) Line(new V(0, 536 + j * 23), new V(282, 536 + j * 23), 2, shInk2);
        RectFill(new V(144, 512), 304, 26, shBlack); RectFill(new V(144, 511), 296, 18, cream);
        for (int i = 0; i < sbBag; i++) ShNews(new V(48 + Mathf.Sin(i * 14f) * 3, 488 - i * 20), .04f * Mathf.Cos(i * 3f), .93f);
        float kickY = 0, lean = 0;
        if (sbShot && sbPhase == 1)
        {
            float u = sbShotAge - SB_WIND;
            kickY = u < 0 ? -Mathf.Sin(Mathf.PI * sbShotAge / SB_WIND) * 9 : Mathf.Sin(Mathf.PI * Mathf.Clamp01(u / .28f)) * 25;
            lean = u < 0 ? -.13f : Mathf.Sin(Mathf.PI * Mathf.Clamp01(u / .37f)) * .22f;
        }
        Oval(new V(169, 502), 70, 9, Fade(shBlack, .6f));
        float sz = 156 + (reduced ? 0 : Mathf.Sin(shClock * 4) * 2);
        Sprite("coat2", new V(162, 500 - sz * .5f - kickY), sz, sz, lean);

        if (sbPhase == 1 && sbShot)
        {
            Color c = sbShotI == 1 ? cyan : gold;
            float u = Mathf.Clamp01((sbShotAge - SB_WIND) / SB_FLIGHT[sbShotI]);
            for (int j = 6; j > 0; j--)
                if (u > j * .027f) { V q = ShArc(u - j * .027f, sbShotI); Oval(q, 14 - 2 * j, 14 - 2 * j, Fade(c, .55f)); }
            ShNews(ShArc(u, sbShotI), -.22f + u * 6.2832f * (sbShotI == 1 ? 2 : 1), .62f + .38f * ShEase(sbShotAge / .16f));
        }
        if (hit || miss)
        {
            ShSparks(sbBurst, sbAge / .85f, hit ? cyan : red);
            if (miss) ShNews(sbBurst + new V(-94 * sbAge, -225 * sbAge + 700 * sbAge * sbAge), sbAge * 10, 1);
            V q = new V(673, 254 - Mathf.Sin(Mathf.PI * Mathf.Clamp01(sbAge / .62f)) * 16);
            ShPanel(q, 364, 84, night, -.03f, 9, hit ? cyan : red);
            ShGhost(sbMsg, q, 54, hit ? gold : cream, red, 2, 0, 320);
        }
        if (sbPhase == 1)
        {
            RectFill(new V(640, 654), 1280, 132, shBlack);
            Line(new V(0, 589), new V(1280, 589), 3, red);
            for(int i=0;i<5;i++)Sprite("dart",new V(63+i*58,650),43,0,-.16f,false,i<sbBag?stock:shDim);
            if(!usingTouch){
                Keycap(pad?"<":"A",new V(1008,647),51);
                Keycap(pad?">":"D",new V(1069,647),51);
                Keycap(pad?"A":"F",new V(1170,647),50);
            }
        }
    }

    // ---------------------------------------------------------------- OVERPRINT
    void ShRoad(int n, bool on)
    {
        for (int pass = 0; pass < 3; pass++)
        {
            float w = pass == 0 ? 30 : pass == 1 ? 24 : 15;
            Color c = pass == 0 ? shPaper2 : pass == 1 ? shBlack : on ? cyan : shDim;
            for (int k = 0; k < n - 1; k++) Line(shPts[k], shPts[k + 1], w, c);
            for (int k = 1; k < n - 1; k++) Oval(shPts[k], w * .5f, w * .5f, c);
        }
        if (on && !reduced)
        {
            float ph = (shClock * 1.4f) % 1f;
            for (int k = 0; k < n - 1; k++) { V q = V.Lerp(shPts[k], shPts[k + 1], ph); Oval(q, 3, 3, cream); }
        }
    }

    void ShPort(V q, bool on) { Oval(q, 14, 14, shBlack); Oval(q, 9, 9, on ? cyan : gold); Oval(q, 4, 4, shBlack); }

    bool ShFlow(int i)
    {
        for (int k = 0; k < i; k++) if (sbPlate[k] != 0 || (sbSpin && sbStep[k] != 0)) return false;
        return true;
    }

    void ShLandmark(int kind, float b, bool on)
    {
        Color stone = on ? shTeal : shDim, lamp = on ? gold : shPaper2;
        for (int j = -3; j <= 3; j++)
        {
            float h = 13 + Mathf.Floor((Mathf.Sin(j * 4f + kind * 11f) + 1) * 12);
            Line(ShR(19 * j, b), ShR(19 * j, b - h), 16, stone);
        }
        if (kind == 0)
        {   // The clock tower.
            Line(ShR(0, b), ShR(0, b - 52), 46, shBlack); Line(ShR(0, b - 2), ShR(0, b - 50), 38, red);
            Tri(ShR(-27, b - 52), ShR(27, b - 52), ShR(0, b - 86), shBlack);
            Tri(ShR(-19, b - 54), ShR(19, b - 54), ShR(0, b - 79), stone);
            V q = ShR(0, b - 33); Oval(q, 14, 14, shBlack); Oval(q, 11, 11, lamp);
            Line(q, ShR(0, b - 41), 2, shBlack); Line(q, ShR(6, b - 33), 2, shBlack);
        }
        else if (kind == 1)
        {   // The mill chimneys.
            for (int k = -1; k <= 1; k++)
            {
                float x = k == 0 ? 5 : k * 30, h = k == 0 ? 76 : 57;
                Line(ShR(x, b), ShR(x, b - h), 20, shBlack); Line(ShR(x, b - 2), ShR(x, b - h + 2), 13, red);
                Line(ShR(x - 12, b - h), ShR(x + 12, b - h), 8, shBlack);
                Oval(ShR(x, b - h + 16), 4, 4, lamp);
            }
        }
        else
        {   // The suspension bridge.
            for (int k = -1; k <= 1; k += 2)
            {
                Line(ShR(k * 34, b + 2), ShR(k * 34, b - 56), 20, shBlack); Line(ShR(k * 34, b), ShR(k * 34, b - 54), 13, red);
                Tri(ShR(k * 34 - 12, b - 55), ShR(k * 34 + 12, b - 55), ShR(k * 34, b - 72), shBlack);
            }
            Line(ShR(-34, b - 52), ShR(0, b - 28), 3, shBlack); Line(ShR(0, b - 28), ShR(34, b - 52), 3, shBlack);
            for (int k = -2; k <= 2; k++) Line(ShR(k * 12, b - 32 - Mathf.Abs(k) * 7), ShR(k * 12, b - 12), 2, shBlack);
            Line(ShR(-69, b - 12), ShR(69, b - 12), 7, stone);
        }
        Line(ShR(-69, b), ShR(69, b), 3, shBlack);
    }

    void ShPlate(int i, bool hot)
    {
        int sign = SB_SIGN[sbRound, i], step = sbSpin ? sbStep[i] : 0;
        float u = sbSpin ? Mathf.Clamp01(sbSpinAge / SB_TURN) : 0;
        float tt = u * u * (3 - 2 * u) + Mathf.Sin(Mathf.PI * u * 3) * .055f;
        float rot = (sbPlate[i] + step * tt) * Mathf.PI * .5f;
        bool on = sbPlate[i] == 0 && step == 0;
        V c = new V(SB_PX[i], SB_PY);
        if (hot) { Oval(c + new V(0, 4), 156, 156, shBlack); Oval(c + new V(0, -1), 153, 153, gold); }
        Oval(c + new V(8, 9), 143, 143, Fade(red, .85f));
        Oval(c, 146, 146, shBlack); Oval(c, 141, 141, gold);
        Oval(c, 131, 131, shBlack); Oval(c, 126, 126, on ? cyan : red);
        for (int j = 0; j < 8; j++)
        {
            V q = c + Dir((j + .5f) * Mathf.PI * .25f) * 136;
            Oval(q, 5.5f, 5.5f, shBlack); Oval(q, 3.5f, 3.5f, cream);
        }
        Oval(c, 120, 120, shBlack); Oval(c, 116, 116, on ? cream : shPaper2);
        ShRotSet(c, rot);
        // Faint street grid, then the engraved landmark on the unprinted bank.
        for (int g = -2; g <= 2; g++)
        {
            float half = Mathf.Sqrt(104f * 104f - (g * 36f) * (g * 36f));
            Line(ShR(g * 36, -half), ShR(g * 36, half), 1.5f, Fade(night, .12f));
            Line(ShR(-half, g * 36), ShR(half, g * 36), 1.5f, Fade(night, .12f));
        }
        ShLandmark((i + sbRound) % 3, sign < 0 ? 59 : -13, on);
        shPts[0] = ShR(-83, sign * 83); shPts[1] = ShR(-50, sign * 83); shPts[2] = ShR(-30, sign * 59);
        shPts[3] = ShR(31, sign * 59); shPts[4] = ShR(51, sign * 83); shPts[5] = ShR(83, sign * 83);
        ShRoad(6, on);
        ShPort(shPts[0], on); ShPort(shPts[5], on);
        // Registration lugs stay on the press bed while the dial moves.
        for (int k = -1; k <= 1; k += 2)
        {
            V q = c + new V(k, sign).normalized * 124;
            Oval(q, 13, 13, shBlack); Oval(q, 8, 8, on ? cyan : gold);
        }
    }

    void ShTurnArrow(int i, int d)
    {
        if (d == 0) return;
        V c = new V(SB_PX[i], SB_PY);
        Color col = d < 0 ? red : gold;
        for (int pass = 0; pass < 2; pass++)
        {
            V prev = c + new V(d * 159 * Mathf.Cos(-1.93f), 159 * Mathf.Sin(-1.93f));
            for (int s = 1; s <= 6; s++)
            {
                float a = -1.93f + .7f * s / 6f;
                V q = c + new V(d * 159 * Mathf.Cos(a), 159 * Mathf.Sin(a));
                Line(prev, q, pass == 0 ? 15 : 8, pass == 0 ? shBlack : col);
                prev = q;
            }
        }
        Tri(c + new V(d * 40, -170), c + new V(d * 84, -142), c + new V(d * 34, -131), shBlack);
        Tri(c + new V(d * 46, -163), c + new V(d * 75, -144), c + new V(d * 42, -138), col);
    }

    void ShDrawProof()
    {
        float f = sbPhase == 5 ? Mathf.Clamp01(sbAge) : 0;
        ShSheet(shInk2);
        for (int j = 0; j < 9; j++) Line(new V(0, 20 + j * 86), new V(1280, 20 + j * 86), 3, Fade(shDim, .6f));
        // Enamel bed, feed rollers and a sheet with pin-feed perforations.
        ShPanel(new V(640, 350), 1212, 478, shTeal, 0, 10, red);
        Line(new V(48, 124), new V(1232, 124), 3, Fade(cyan, .45f)); Line(new V(48, 576), new V(1232, 576), 3, Fade(cyan, .45f));
        RectFill(new V(640, 347), 1082, 377, shBlack);
        RectFill(new V(640, 347), 1062, 364, cream);
        for (int i = 0; i < 17; i++)
        {
            float y = 165 + (i * 22 + f * 163) % 363;
            Oval(new V(125, y), 5, 5, shDim); Oval(new V(1155, y), 5, 5, shDim);
        }
        ShCrop(new V(640, 347), 1000, 330, Fade(night, .5f));
        ShReg(new V(640, 196), 9, Fade(night, .45f)); ShReg(new V(640, 500), 9, Fade(night, .45f));
        for (int s = 0; s < 2; s++)
        {
            float y = s == 0 ? 154 : 538;
            RectFill(new V(640, y), 1122, 30, shBlack); RectFill(new V(640, y), 1006, 22, red);
            Line(new V(140, y - 5), new V(1140, y - 5), 3, Fade(cream, .45f));
            RectFill(new V(99, y), 36, 34, shBlack); RectFill(new V(99, y), 28, 26, gold);
            RectFill(new V(1181, y), 36, 34, shBlack); RectFill(new V(1181, y), 28, 26, gold);
        }
        // Ink well on the left, delivery tray on the right.
        for (int k = -1; k <= 1; k += 2)
        {
            V q = new V(640 + k * 580, SB_PY);
            RectFill(q, 72, 94, shBlack); RectFill(q + new V(0, -4), 62, 78, shDim);
            RectFill(q + new V(0, -6), 44, 60, k < 0 || f > 0 ? cyan : shInk2);
            if (k < 0) { Tri(q + new V(-12, -4), q + new V(0, -28), q + new V(12, -4), night); Oval(q + new V(0, -3), 12, 12, night); }
            else { RectFill(q + new V(0, -7), 30, 26, cream); Line(q + new V(-11, -14), q + new V(11, -14), 4, night); Line(q + new V(-10, -6), q + new V(11, -6), 2, night); Line(q + new V(-10, 0), q + new V(11, 0), 2, night); }
        }
        // Bed roads between the plates.
        float x = 95, y0 = SB_PY;
        for (int i = 0; i < 4; i++)
        {
            float X = i == 3 ? 1185 : SB_PX[i] - 83, Y = i == 3 ? SB_PY : SB_PY + SB_SIGN[sbRound, i] * 83, h = (x + X) * .5f;
            bool on = ShFlow(i);
            shPts[0] = new V(x, y0); shPts[1] = new V(h, y0); shPts[2] = new V(h, Y); shPts[3] = new V(X, Y);
            ShRoad(4, on);
            if (i > 0) ShPort(shPts[0], on);
            if (i < 3) ShPort(shPts[3], on);
            x = X + 166; y0 = Y;
        }
        int focus = sbPhase == 2 && shCur >= 0 && shCur < 3 ? shCur : -1;
        for (int j = 0; j < 3; j++) ShPlate(j, focus == j);
        for (int j = 0; j < 3; j++)
        {
            int d = sbSpin ? sbStep[j] : focus >= 0 ? SB_GEAR[sbRound, focus, j] : 0;
            ShTurnArrow(j, d);
        }
        if (sbPhase == 5)
        {
            ShSparks(new V(652, 336), sbAge / .7f, cyan);
            float k = 1 + .42f * (1 - ShEase(sbAge / .13f));
            V c = new V(640, 341);
            ShPanel(c, 432 * k, 100 * k, cream, -.03f, 9, cyan);
            RectFill(c, 412 * k, 80 * k, red, -.03f); RectFill(c, 400 * k, 68 * k, cream, -.03f);
            ShText("IN REGISTER", c, 54 * k, red, 2, 0, 380 * k);
        }
        if (sbPhase == 2)
        {
            if(!usingTouch){
                Keycap(pad?"<":"A",new V(140,647),51);Keycap(pad?">":"D",new V(204,647),51);
                Keycap(pad?"A":"F",new V(307,647),51);
            }
            for(int i=0;i<3;i++){
                int turn=SB_GEAR[sbRound,Mathf.Clamp(shCur,0,2),i];
                V a=new V(469+i*123,641);
                if(turn!=0){
                    Ring(a,27,27,4,turn>0?gold:red,-1.8f,4.9f);
                    Sprite("dart",a-Y*27,26,0,0,turn<0,stock);
                }else Oval(a,4,4,stock);
            }
            ShButton(3, "UNDO", cream, 32);
        }
    }

    // ================================================================ the street
    V ShW(float x, float y) { return P(new V(x, y)); }

    void ShopStreet()
    {
        ShBoot();
        int kind = ShKind(room);
        if (kind == 0 || shopping) return;
        if (kind == SH_HUB) ShStreetDesk();
        else if (kind == SH_SHOP) ShStreetKiosk(room == 13 ? 1 : 0);
        else ShStreetCabinet(room == 15 ? 1 : 0);
        if (!ShopNear()) return;
        V prompt=P(hero);
        prompt+=prompt.y>535?-Y*148:Y*56;
        Hint(prompt,UseKey,room==0?"Counter":room==10?"The Perch":room==13?"Nine Lives":room==11?"Paper Route":"Overprint");
    }

    void ShStreetDesk(){Window();}

    void ShStreetKiosk(int v)
    {
        float z = zoom, bob = reduced ? 0 : 1;
        Color acc = v == 0 ? cyan : gold;
        Oval(ShW(8, -6), 176 * z, 44 * z, Fade(shBlack, .5f));
        Sprite("kiosk", ShW(0, -92), 256 * z, 0);
        if (runner != v + 1)
        {
            Oval(ShW(124, -2), 40 * z, 10 * z, Fade(shBlack, .45f));
            Sprite(v == 0 ? "coat2" : "coat6", ShW(124, -54 + Mathf.Sin(t * 3) * 2 * bob), 108 * z, 108 * z, 0, hero.x < 124);
        }
        else
        {   // The keeper is out running. An honour box minds the till.
            V q = ShW(124, -34);
            RectFill(q, 62 * z, 58 * z, shBlack); RectFill(q, 54 * z, 50 * z, acc);
            RectFill(q + new V(0, -14) * z, 40 * z, 6 * z, shBlack);
            Oval(q + new V(0, 8) * z, 11 * z, 11 * z, shBlack); Oval(q + new V(0, 8) * z, 8 * z, 8 * z, gold);
            Label("SELF SERVICE", ShW(124, 4), 12 * z, cream, 1);
        }
        V s = ShW(0, -214);
        RectFill(s + new V(5, 5) * z, 184 * z, 36 * z, red, -.045f);
        RectFill(s, 192 * z, 44 * z, shBlack, -.045f); RectFill(s, 184 * z, 36 * z, acc, -.045f);
        Label(v == 0 ? "THE PERCH" : "NINE LIVES", s, 24 * z, night, 2);
        if (!(v == 0 ? crewPip : crewMin) && !reduced) Star(ShW(98, -232), 9 * z, cream, t * 3);
    }

    void ShStreetCabinet(int v)
    {
        float z = zoom;
        Color c = v == 0 ? cyan : gold, k = v == 0 ? red : cream;
        bool won = v == 0 ? routeWon : overprintWon;
        Oval(ShW(5, -3), 115 * z, 32 * z, Fade(shBlack, .5f));
        RectFill(ShW(70, -92), 18 * z, 156 * z, shBlack);
        RectFill(ShW(0, -90), 136 * z, 176 * z, shBlack); RectFill(ShW(0, -90), 126 * z, 166 * z, k);
        RectFill(ShW(0, -153), 150 * z, 42 * z, shBlack); RectFill(ShW(0, -153), 142 * z, 34 * z, c);
        ShText(v == 0 ? "PAPER ROUTE" : "OVERPRINT", ShW(0, -153), 22 * z, night, 2, 0, 130 * z);
        RectFill(ShW(0, -107), 116 * z, 56 * z, shBlack); RectFill(ShW(0, -107), 98 * z, 44 * z, shDim);
        for (int j = 0; j < 4; j++) Line(ShW(-44, -122 + j * 10), ShW(44, -122 + j * 10), 1.2f * z, Fade(shBlack, .45f));
        if (v == 0)
        {
            V q = ShW(Mathf.Sin(t * 3) * 24, -107);
            RectFill(q, 30 * z, 18 * z, shBlack, .3f * Mathf.Sin(t * 4)); RectFill(q, 26 * z, 14 * z, cream, .3f * Mathf.Sin(t * 4));
        }
        else
            for (int i = -1; i <= 1; i++)
            {
                V q = ShW(i * 28, -107);
                Oval(q, 12 * z, 12 * z, shBlack); Oval(q, 9.5f * z, 9.5f * z, c);
                V sp = Dir((i == 0 ? -1 : 1) * t * 2) * 8 * z; Line(q - sp, q + sp, 3 * z, shBlack);
            }
        RectFill(ShW(0, -74), 154 * z, 16 * z, shBlack); RectFill(ShW(0, -75), 146 * z, 10 * z, c);
        Line(ShW(-29, -76), ShW(-31, -92), 4 * z, cream);
        Oval(ShW(-31, -92), 8 * z, 8 * z, shBlack); Oval(ShW(-31, -92), 6 * z, 6 * z, red);
        for (int i = 0; i < 3; i++) { Oval(ShW(9 + i * 14, -76), 6.5f * z, 4.5f * z, shBlack); Oval(ShW(9 + i * 14, -76), 5 * z, 3 * z, i == 0 ? cream : red); }
        RectFill(ShW(0, -36), 92 * z, 46 * z, shBlack);
        RectFill(ShW(-26, -37), 22 * z, 32 * z, shDim); RectFill(ShW(-28, -43), 5 * z, 12 * z, shBlack);
        for (int i = 0; i < 4; i++) Line(ShW(-4, -22 - i * 7), ShW(36, -22 - i * 7), 2 * z, shDim);
        Oval(ShW(-26, -27), 4 * z, 4 * z, won ? cyan : Mathf.Sin(t * 6) > 0 ? red : gold);
        if (won)
        {   // A paid stamp across the coin door.
            V q = ShW(40, -180);
            RectFill(q, 66 * z, 26 * z, shBlack, -.2f); RectFill(q, 60 * z, 20 * z, cream, -.2f);
            Label("WON", q, 16 * z, red, 2);
        }
    }
}
