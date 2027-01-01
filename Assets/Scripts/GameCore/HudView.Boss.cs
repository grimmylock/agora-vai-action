// Boss 1: a boss's HUD - the name card over the middle of the screen when the fight starts (and on phase 2, the break, the
// end), his health bar along the top with his name, and the state under it: STAGGERED (go!), EXECUTE (E), DEFEATED; and
// the perfect parry's cold edge round the screen (Boss.Punch).
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GameCore
{
    public partial class HudView
    {
        Image _edge, _cineTop, _cineBot; float _cine;                               // the cutscene's black bars (Story.Letterbox)

        RectTransform _bossBar; Image _bossFill, _bossGhost; TextMeshProUGUI _bossName, _bossState, _splash, _splashSub, _skipTxt;
        float _ghost = 1f;
        Image _tailEdge, _tailFill;                                  // Boss 3: the eel's tail is a target of its own
        Image _mashEdge, _mashFill; TextMeshProUGUI _mashText;       // Boss 3: the jaw-hold's struggle prompt (whoever holds the jaws)
        const float BossW = 560f;

        Image CineBar(string name, bool top)                          // a black bar across the whole width, top or bottom
        {
            var im = Img(_root.transform, name, new Vector2(0.5f, top ? 1f : 0f), Vector2.zero, new Vector2(0f, 0f), Color.black); var rt = im.rectTransform;
            rt.anchorMin = new Vector2(0f, top ? 1f : 0f); rt.anchorMax = new Vector2(1f, top ? 1f : 0f); rt.pivot = new Vector2(0.5f, top ? 1f : 0f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = Vector2.zero; return im;
        }

        Image[] _pip;
        void UpdateBoss()
        {
            int pips = 0, pipsOn = 0;
            if (_bossBar == null)
            {
                var edge = Img(_root.transform, "BossBar", new Vector2(0.5f, 1f), new Vector2(0f, -54f), new Vector2(BossW, 14f), Edge);
                _bossBar = edge.rectTransform;
                Img(edge.transform, "Back", new Vector2(0f, 1f), new Vector2(2f, -2f), new Vector2(BossW - 4f, 10f), new Color(0.08f, 0.07f, 0.07f, 1f));
                _bossGhost = Img(edge.transform, "Ghost", new Vector2(0f, 1f), new Vector2(2f, -2f), new Vector2(BossW - 4f, 10f), new Color(0.95f, 0.85f, 0.6f, 1f));
                _bossFill = Img(edge.transform, "Fill", new Vector2(0f, 1f), new Vector2(2f, -2f), new Vector2(BossW - 4f, 10f), C("b8302a"));
                _bossName = Txt(_root.transform, "BossName", Vector2.zero, new Vector2(BossW, 26f), "", true, 18, Cream, TextAlignmentOptions.Center);
                Pin(_bossName.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -26f));
                _bossState = Txt(_root.transform, "BossState", Vector2.zero, new Vector2(BossW, 24f), "", true, 16, Yellow, TextAlignmentOptions.Center);
                Pin(_bossState.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -72f));
                _splash = Txt(_root.transform, "Splash", Vector2.zero, new Vector2(1400f, 90f), "", true, 64, Cream, TextAlignmentOptions.Center);
                Pin(_splash.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 120f));
                _splash.outlineWidth = 0.25f; _splash.outlineColor = new Color32(0, 0, 0, 255);
                _splashSub = Txt(_root.transform, "SplashSub", Vector2.zero, new Vector2(1400f, 40f), "", false, 24, Yellow, TextAlignmentOptions.Center);
                Pin(_splashSub.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f));
                _skipTxt = Txt(_root.transform, "CineSkip", Vector2.zero, new Vector2(600f, 30f), "", false, 18, Cream, TextAlignmentOptions.Center);      // 2026-12-07: the scene runner's skip hint (Cine.cs)
                Pin(_skipTxt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 40f));
            }

            // the perfect parry: a cold edge closes in round the screen and fades with the slow motion
            if (_edge == null) _edge = EdgeImage("ParryEdge", 0.74f, 1.18f);
            float punch = Boss.Punch;
            _edge.gameObject.SetActive(punch > 0.01f);
            if (punch > 0.01f) _edge.color = new Color(0.72f, 0.9f, 1f, 0.6f * punch);

            if (_cineTop == null) { _cineTop = CineBar("CineTop", true); _cineBot = CineBar("CineBot", false); }
            _cine = Mathf.MoveTowards(_cine, Story.Letterbox ? 1f : 0f, Time.unscaledDeltaTime * 2.2f); float bh = Screen.height * 0.115f * _cine * _cine * (3f - 2f * _cine);
            _cineTop.gameObject.SetActive(bh > 0.5f); _cineBot.gameObject.SetActive(bh > 0.5f); _cineTop.rectTransform.sizeDelta = new Vector2(0f, bh); _cineBot.rectTransform.sizeDelta = new Vector2(0f, bh);
            _skipTxt.gameObject.SetActive(Cine.Active); if (Cine.Active) _skipTxt.text = "Hold ESC to skip" + (Cine.Needed > 1 ? "  " + Cine.Held + "/" + Cine.Needed : "");
            var f = Boss.Current; bool eel = f == null && EelArena.Active && EelArena.Deck.Started;       // Boss 3: the eel in the Sump uses the same bar
            var gb = f == null && !eel ? GauntBoss.Shown : null;                                                                                                  // Tier 3: the Elder Gaunt in its cavern
            var cb = f == null && !eel && gb == null ? ChoirBoss.Current : null;                                                                                    // Tier 6: the Choir's Great Bell
            var fb = f == null && !eel && gb == null && cb == null && BossFrame.Current is BossFrame sfr && sfr.Unit != null && sfr.Started && !sfr.Drained ? sfr : null;   // 2026-12-15: a frame boss (the grown Specimen, the Pallid Elder)
            bool pbar = f == null && !eel && gb == null && cb == null && fb == null && Preacher.BarOn(out _, out _, out _);       // 2026-12-19: the Preacher gets a bar with his core state
            bool on = (f != null || eel || gb != null || cb != null || fb != null || pbar) && !GameState.Current.ModalOpen;
            _bossBar.gameObject.SetActive(on); _bossName.gameObject.SetActive(on); _bossState.gameObject.SetActive(on);
            if (on && gb != null)
            {
                float hp = GauntBoss.FractionOf(gb); int gph = GauntBoss.PhaseOf(gb);
                _ghost = Mathf.Max(hp, Mathf.MoveTowards(_ghost, hp, Time.unscaledDeltaTime * 0.35f));
                _bossFill.rectTransform.sizeDelta = new Vector2((BossW - 4f) * hp, 10f); _bossGhost.rectTransform.sizeDelta = new Vector2((BossW - 4f) * _ghost, 10f);
                _bossFill.color = gph >= 2 ? Color.Lerp(C("b8302a"), C("ff5a3a"), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f)) : C("b8302a");
                _bossName.text = "THE ELDER GAUNT" + (gph >= 2 ? "  <color=#ff5a3a>III</color>" : gph == 1 ? "  <color=#ff5a3a>II</color>" : "");
                _bossState.text = "";                                  // 2026-12-11: no captions - the shield tints the Elder, the slam and the scream have their ground markers
            }
            else if (on && pbar)
            {
                Preacher.BarOn(out float hp, out bool cracked, out bool shield);
                _ghost = Mathf.Max(hp, Mathf.MoveTowards(_ghost, hp, Time.unscaledDeltaTime * 0.35f));
                _bossFill.rectTransform.sizeDelta = new Vector2((BossW - 4f) * hp, 10f); _bossGhost.rectTransform.sizeDelta = new Vector2((BossW - 4f) * _ghost, 10f);
                _bossFill.color = shield ? Color.Lerp(C("3a7aff"), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 10f)) : C("b8302a");
                _bossName.text = "THE PREACHER"; _bossState.text = cracked ? "CORE: <color=#ff6a50>CRACKED</color>" : "CORE: <color=#c070ff>INTACT</color>";
            }
            else if (on && fb != null)
            {
                float hp = Mathf.Clamp01(fb.Unit.Hp / (float)fb.Unit.MaxHp);
                _ghost = Mathf.Max(hp, Mathf.MoveTowards(_ghost, hp, Time.unscaledDeltaTime * 0.35f));
                _bossFill.rectTransform.sizeDelta = new Vector2((BossW - 4f) * hp, 10f); _bossGhost.rectTransform.sizeDelta = new Vector2((BossW - 4f) * _ghost, 10f);
                _bossFill.color = fb.Phase >= 2 ? Color.Lerp(C("b8302a"), C("ff5a3a"), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f)) : C("b8302a");
                _bossName.text = fb.Unit.Name.ToUpperInvariant() + (fb.Phase >= 1 ? "  <color=#ff5a3a>" + new string('I', fb.Phase + 1) + "</color>" : ""); _bossState.text = SpecimenGrown.Guard(fb.Unit) < 1f ? "<color=#c070ff>EYE ALIVE: THE BRAIN TAKES 40 %</color>" : "";   // 2026-12-19: the eye's guard (the eye is mirrored, so a joined friend sees it too)
            }
            else if (on && cb != null)
            {
                float hp = ChoirBoss.Fraction;
                _ghost = Mathf.Max(hp, Mathf.MoveTowards(_ghost, hp, Time.unscaledDeltaTime * 0.35f));
                _bossFill.rectTransform.sizeDelta = new Vector2((BossW - 4f) * hp, 10f); _bossGhost.rectTransform.sizeDelta = new Vector2((BossW - 4f) * _ghost, 10f);
                _bossFill.color = ChoirBoss.Phase >= 2 ? Color.Lerp(C("b8302a"), C("ff5a3a"), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f)) : C("b8302a");
                _bossName.text = "THE GREAT BELL" + (ChoirBoss.Phase >= 2 ? "  <color=#ff5a3a>III</color>" : ChoirBoss.Phase == 1 ? "  <color=#ff5a3a>II</color>" : "");
                _bossState.text = "";                                  // 2026-12-11: the toll shows as a ring on the ground (ChoirBoss.Toll marker)
            }
            else if (on && f == null)
            {
                float hp = Mathf.Clamp01(EelArena.Hp / (float)EelArena.MaxHp); var dk = EelArena.Deck; bool late = dk.Phase >= 3;
                _ghost = Mathf.Max(hp, Mathf.MoveTowards(_ghost, hp, Time.unscaledDeltaTime * 0.35f));
                _bossFill.rectTransform.sizeDelta = new Vector2((BossW - 4f) * hp, 10f); _bossGhost.rectTransform.sizeDelta = new Vector2((BossW - 4f) * _ghost, 10f);
                _bossFill.color = dk.Shielded ? Color.Lerp(C("3a7aff"), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 10f)) : late ? Color.Lerp(C("b8302a"), C("ff5a3a"), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f)) : C("b8302a");
                _bossName.text = "THE DROWNER" + (dk.Phase >= 2 ? "  <color=#ff5a3a>" + new string('I', dk.Phase) + "</color>" : "");        // placeholder name
                _bossState.text = "";                                  // 2026-12-11: the blue crawl and the glowing poles say SHIELDED, the pinned effects say GROUNDED
            }
            else if (on)
            {
                float hp = Mathf.Clamp01(f.Unit.Hp / (float)f.Def.Hp);
                if (f.Broken || f.Finished) hp = 0f;
                _ghost = Mathf.Max(hp, Mathf.MoveTowards(_ghost, hp, Time.unscaledDeltaTime * 0.35f));   // the chunk you just took drains after it
                _bossFill.rectTransform.sizeDelta = new Vector2((BossW - 4f) * hp, 10f);
                _bossGhost.rectTransform.sizeDelta = new Vector2((BossW - 4f) * _ghost, 10f);
                bool open = Boss.Staggered(f.Unit);
                _bossFill.color = ArrayCommander.ShieldUp(f) ? Color.Lerp(C("3a7aff"), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 10f)) : open ? Color.Lerp(C("b8302a"), Color.white, 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 30f)) : f.Phase == 2 ? Color.Lerp(C("b8302a"), C("ff5a3a"), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 6f)) : C("b8302a");
                _bossName.text = f.Def.Name.ToUpperInvariant() + (f.Phase == 2 ? "  <color=#ff5a3a>II</color>" : "");
                int gd = Boss.GuardDamage(f);                                       // perfect parries toward the stagger
                _bossState.text = f.Broken && !f.Finished ? "EXECUTE - E" : ArrayCommander.Caption(f);      // 2026-12-11: only the key prompt stays; STAGGERED / OPEN / BREATH are the white flash, the gold bar and his pose; GUARD n/m is the pips under the bar
                pips = gd > 0 && !f.Def.StaggerLastOnly && !f.Broken && !open ? f.Def.ParriesToStagger : 0; pipsOn = gd;
                if (!open && !f.Broken && !f.Finished && Boss.Open(f.Unit)) _bossFill.color = Color.Lerp(C("b8302a"), C("e8c25a"), 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 12f));
                _bossState.color = f.Broken ? new Color(1f, 0.35f, 0.3f) : Yellow;
            }
            else _ghost = 1f;
            if (_pip == null) { _pip = new Image[8]; for (int i = 0; i < 8; i++) _pip[i] = Img(_bossBar, "Pip" + i, new Vector2(0f, 1f), new Vector2(2f + i * 18f, -16f), new Vector2(14f, 5f), Edge); }
            for (int i = 0; i < _pip.Length; i++) { _pip[i].gameObject.SetActive(i < pips); _pip[i].color = i < pipsOn ? Yellow : new Color(0.25f, 0.22f, 0.2f, 1f); }
            if (_tailEdge == null)
            {
                _tailEdge = Img(_root.transform, "TailBar", new Vector2(0.5f, 1f), new Vector2(0f, -100f), new Vector2(BossW * 0.5f, 10f), Edge);
                _tailFill = Img(_tailEdge.transform, "Fill", new Vector2(0f, 1f), new Vector2(2f, -2f), new Vector2(BossW * 0.5f - 4f, 6f), C("d0642a"));
            }
            bool tailOn = false, grip = OrderlyRoach.HoldsNow(Player.Current, out float free) || Growths.HoldsNow(Player.Current, out free) || GrinderGrind.HoldsNow(Player.Current, out free);           // the Orderly has you under him (OrderlySaws.cs)
            _tailEdge.gameObject.SetActive(tailOn && !grip);
            // the jaw-hold's struggle: its own prompt and bar low on the screen (it used to share the boss name's slots and its text overlapped the name)
            if (_mashText == null)
            {
                _mashText = Txt(_root.transform, "MashText", Vector2.zero, new Vector2(900f, 56f), "", true, 40, Cream, TextAlignmentOptions.Center);
                Pin(_mashText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -150f)); _mashText.outlineWidth = 0.25f; _mashText.outlineColor = new Color32(0, 0, 0, 255);
                _mashEdge = Img(_root.transform, "MashBar", new Vector2(0.5f, 0.5f), new Vector2(0f, -196f), new Vector2(380f, 18f), Edge);
                _mashFill = Img(_mashEdge.transform, "Fill", new Vector2(0f, 1f), new Vector2(2f, -2f), new Vector2(376f, 14f), Yellow);
            }
            _mashText.gameObject.SetActive(grip); _mashEdge.gameObject.SetActive(grip);
            if (grip) { _mashText.text = "MASH PARRY"; _mashFill.rectTransform.sizeDelta = new Vector2(376f * free, 14f); }

            float age = Time.unscaledTime - Boss.SplashAt;
            bool splash = age >= 0f && age < Boss.SplashSeconds && !GameState.Current.ModalOpen;
            _splash.gameObject.SetActive(splash); _splashSub.gameObject.SetActive(splash);
            if (splash)
            {
                float a = Mathf.Clamp01(age / 0.15f) * Mathf.Clamp01((Boss.SplashSeconds - age) / 0.6f);
                float grow = 1f + 0.06f * age;                                  // it slowly pushes toward you
                _splash.text = Boss.SplashTitle; _splashSub.text = Boss.SplashSub;
                var c = Cream; c.a = a; _splash.color = c; var y = Yellow; y.a = a; _splashSub.color = y;
                _splash.rectTransform.localScale = Vector3.one * grow;
                _splash.characterSpacing = 6f + 10f * Mathf.Clamp01(age / Boss.SplashSeconds);   // and spreads out
            }
        }

        /// <summary>A full-screen vignette (white, tinted by its colour): clear in the middle, solid at the edges from `inner` to `outer`
        /// (radius, 1 = the screen's half-size). Under the HUD's panels.</summary>
        Image EdgeImage(string name, float inner, float outer)
        {
            const int N = 64; var tex = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float dx = (x + 0.5f) / N * 2f - 1f, dy = (y + 0.5f) / N * 2f - 1f, r = Mathf.Sqrt(dx * dx * 0.8f + dy * dy * 0.8f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(inner, outer, r))));
                }
            tex.Apply();
            var img = Img(_root.transform, name, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, Color.clear);
            var er = img.rectTransform; er.anchorMin = Vector2.zero; er.anchorMax = Vector2.one; er.sizeDelta = Vector2.zero;
            img.sprite = Sprite.Create(tex, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N);
            img.transform.SetAsFirstSibling();
            return img;
        }

        // ---- Hurt (Yan: "there's no feedback to getting hit, maybe a little red flash on the corners of the screen / character flashes a
        // little red similar to the visor boss"): read off your health dropping - any blow, bullet, bite or bleed - a red edge closes
        // in round the screen, stronger for a bigger hit, and your body flashes red (TacticalGridView reads PlayerHurt) ----
        Image _hurtEdge; int _lastHp = -1; Player _hurtOf;
        public static float HurtAt = -99f, HurtK;
        public const float HurtFade = 0.5f;
        /// <summary>0..1: how red the local player's body is right now.</summary>
        public static float PlayerHurt => Mathf.Clamp01(1f - (Time.unscaledTime - HurtAt) / 0.3f) * Mathf.Max(0.6f, HurtK);

        void UpdateHurt()
        {
            var p = Player.Current;
            if (p == null) { _lastHp = -1; if (_hurtEdge != null) _hurtEdge.gameObject.SetActive(false); return; }
            if (HurtAt > Time.unscaledTime + 0.5f) { HurtAt = -99f; HurtK = 0f; }   // 2026-11-19: a flash stamped by an earlier play session (the clock restarted, the static did not) would hold the red edge on for good
            if (p != _hurtOf) { _hurtOf = p; _lastHp = p.Hp; HurtAt = -99f; HurtK = 0f; }   // a new character: no flash left over from the last one
            if (p.Hp < _lastHp && _lastHp > 0)
            {
                float k = Mathf.Clamp((_lastHp - p.Hp) / (float)Mathf.Max(1, p.MaxHp) * 6f, 0.3f, 1f);   // a sixth of your health or more: the full flash
                if (Time.unscaledTime - HurtAt > 0.08f || k > HurtK) { HurtAt = Time.unscaledTime; HurtK = k; }
            }
            _lastHp = p.Hp;
            if (_hurtEdge == null) _hurtEdge = EdgeImage("HurtEdge", 0.62f, 1.12f);
            float a = Mathf.Clamp01(1f - (Time.unscaledTime - HurtAt) / HurtFade) * HurtK;
            _hurtEdge.gameObject.SetActive(a > 0.01f && p.IsAlive());
            if (a > 0.01f) _hurtEdge.color = new Color(0.78f, 0.04f, 0.03f, 0.7f * a);
        }

        Image _fade;
        void UpdateFade()
        {
            float a = Story.FadeAlpha;
            if (_fade == null) { _fade = Img(_root.transform, "ScreenFade", new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero, Color.clear); var fr = _fade.rectTransform; fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.sizeDelta = Vector2.zero; _fade.raycastTarget = false; }
            _fade.gameObject.SetActive(a > 0.003f);
            if (a > 0.003f) { _fade.transform.SetAsLastSibling(); var c = Story.FadeColor; _fade.color = new Color(c.r, c.g, c.b, a); }
        }

        static void Pin(RectTransform r, Vector2 anchor, Vector2 pos) { r.anchorMin = r.anchorMax = r.pivot = anchor; r.anchoredPosition = pos; }
    }
}
