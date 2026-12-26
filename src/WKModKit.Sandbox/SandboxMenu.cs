using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace WKModKit.Sandbox
{
    /// <summary>
    /// Modern sarı-siyah Sandbox IMGUI menüsü ve kısayol yönetimi.
    /// Menü: F6 · Sol alt durum HUD'u: F11 (varsayılan KAPALI; config'den değiştirilebilir).
    /// Hotkey'ler Event.current (IMGUI) üzerinden okunur: oyun hangi input sistemiyle çalışırsa çalışsın geçerlidir.
    /// </summary>
    internal sealed class SandboxMenu
    {
        private const int WindowId = 481523;
        private const float WindowWidth = 680f;
        private const float WindowHeight = 650f;
        private const float ToastDuration = 2.6f;
        private const float ToastFadeDuration = 0.55f;

        private static readonly string[] Tabs = { "Oyuncu", "Eşyalar", "Düşmanlar", "Dünya", "Ayarlar" };
        private static readonly string[] HandTabs = { "Sol El (0)", "Sağ El (1)" };
        private static readonly float[] SpeedPresets = { 0.5f, 1f, 2f, 3f, 4f };
        private static readonly float[] TimePresets = { 0.1f, 0.25f, 0.5f, 1f, 2f };

        private readonly IModContext _ctx;
        private readonly GameApi _api;
        private readonly string _version;

        private int _tab;
        private Rect _winRect;
        private bool _winPositioned;

        // Eşya listesi durumu
        private string _itemSearch = "";
        private Vector2 _itemScroll;
        private int _itemHand;

        // Düşman listesi durumu
        private string _denSearch = "";
        private Vector2 _denScroll;

        // Toast bildirimi durumu
        private string _toast;
        private float _toastUntil;
        private bool _toastActiveFrame;
        private float _toastAlphaFrame;
        private int _activeCountFrame;
        private bool _inGameFrame;

        // Overlay satırları her karede yeniden kurulmaz; değer değişince güncellenir.
        private readonly List<string> _overlayLines = new List<string>();
        private readonly bool[] _ovb = new bool[10];
        private readonly float[] _ovf = new float[2];
        private bool _overlayBuilt;

        // Menü açılmadan önceki imleç durumu — kapatınca geri yüklenir.
        private bool _menuWasOpen;
        private bool _cursorSaved;
        private CursorLockMode _savedCursorLock;
        private bool _savedCursorVisible;

        // Basılı tutulan tuşun OS otomatik tekrarı toggle'ları flap'lamasın.
        private readonly HashSet<KeyCode> _keysDown = new HashSet<KeyCode>();

        private Vector2 _playerScroll;
        private Vector2 _settingsScroll;

        public SandboxMenu(IModContext ctx, GameApi api, string version)
        {
            _ctx = ctx;
            _api = api;
            _version = version;
            _winRect = new Rect(60f, 60f, WindowWidth, WindowHeight);
        }

        // =============================================================== Ana

        public void Draw()
        {
            SandboxTheme.Ensure(State.MenuOpacity);
            HandleHotkeys();

            bool open = State.MenuOpen;
            if (open && !_menuWasOpen)
            {
                _savedCursorLock = Cursor.lockState;
                _savedCursorVisible = Cursor.visible;
                _cursorSaved = true;
            }
            else if (!open && _menuWasOpen && _cursorSaved)
            {
                Cursor.lockState = _savedCursorLock;
                Cursor.visible = _savedCursorVisible;
                _cursorSaved = false;
            }
            _menuWasOpen = open;

            // Layout pass'inde dinamik görünürlükleri sabitle (Layout/Repaint kontrol sayısı uyuşsun).
            if (Event.current == null || Event.current.type == EventType.Layout)
            {
                float remaining = _toastUntil - Time.unscaledTime;
                _toastActiveFrame = !string.IsNullOrEmpty(_toast) && remaining > 0f;
                _toastAlphaFrame = _toastActiveFrame
                    ? Mathf.Clamp01(remaining / ToastFadeDuration)
                    : 0f;
                _activeCountFrame = State.CountActiveCheats(_api);
                _inGameFrame = _api.InGame;
            }

            if (open)
            {
                if (!_winPositioned)
                {
                    CenterWindow();
                    _winPositioned = true;
                }

                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

                // Küçük çözünürlükte pencere ekran dışına taşmasın.
                _winRect.width = Mathf.Min(WindowWidth, Mathf.Max(460f, Screen.width - 20f));
                _winRect.height = Mathf.Min(WindowHeight, Mathf.Max(420f, Screen.height - 20f));
                _winRect.x = Mathf.Clamp(_winRect.x, 0f, Mathf.Max(0f, Screen.width - _winRect.width));
                _winRect.y = Mathf.Clamp(_winRect.y, 0f, Mathf.Max(0f, Screen.height - _winRect.height));

                _winRect = GUI.Window(WindowId, _winRect, DrawWindow, GUIContent.none, SandboxTheme.Window);
            }
            else
            {
                // Sol alt durum paneli varsayılan olarak KAPALIDIR; yalnız kullanıcı F11 ile
                // ya da Ayarlar sekmesinden açtığında gösterilir.
                if (State.ShowOverlay)
                    DrawOverlay();

                if (State.ShowHotkeyToasts && _toastActiveFrame)
                    DrawFloatingToast();
            }
        }

        private void CenterWindow()
        {
            float w = Mathf.Min(WindowWidth, Mathf.Max(460f, Screen.width - 20f));
            float h = Mathf.Min(WindowHeight, Mathf.Max(420f, Screen.height - 20f));
            _winRect = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
        }

        private void DrawWindow(int id)
        {
            var cfg = _ctx.Config;
            float w = _winRect.width;

            // Üst endüstriyel sarı-siyah şerit
            DrawHazardStripe(new Rect(1f, 1f, w - 2f, 5f));
            GUILayout.Space(5f);

            // Başlık çubuğu (sürüklenebilir)
            GUILayout.BeginHorizontal(SandboxTheme.HeaderBar, GUILayout.Height(42f));
            GUILayout.Label("WK", SandboxTheme.BrandBadge, GUILayout.Width(34f), GUILayout.Height(24f));
            GUILayout.Space(6f);
            GUILayout.Label("MODKIT SANDBOX", SandboxTheme.Title, GUILayout.Height(24f));
            GUILayout.Space(6f);
            GUILayout.Label("v" + _version, SandboxTheme.VersionBadge, GUILayout.Height(20f));
            GUILayout.FlexibleSpace();

            if (_activeCountFrame > 0)
            {
                GUILayout.Label(_activeCountFrame + " AKTİF", SandboxTheme.CountBadge, GUILayout.Height(20f));
                GUILayout.Space(6f);
            }

            GUILayout.Label(_inGameFrame ? "● OYUNDA" : "○ MENÜDE", _inGameFrame ? SandboxTheme.StatusOk : SandboxTheme.StatusMuted, GUILayout.Height(20f));
            GUILayout.Space(6f);

            KeyCode overlayKey = cfg.Get<KeyCode>("Keys", "ToggleOverlay");
            bool ovOn = State.ShowOverlay;
            if (GUILayout.Button("HUD [" + overlayKey + "]", ovOn ? SandboxTheme.PrimaryButton : SandboxTheme.PresetButton, GUILayout.Height(24f)))
            {
                State.Set("UI", "ShowOverlay", !ovOn);
                Toast("Sol alt durum HUD'u: " + OnOff(!ovOn));
            }

            GUILayout.Space(4f);
            if (GUILayout.Button("✕", SandboxTheme.CloseButton, GUILayout.Width(28f), GUILayout.Height(24f)))
                State.MenuOpen = false;
            GUILayout.EndHorizontal();

            // İnce sarı-gri ayırıcı
            DrawDivider(1f, SandboxTheme.YellowBarTexture);

            // İçerik alanı
            GUILayout.BeginVertical(SandboxTheme.ContentArea);

            var skin = GUI.skin;
            var prevVThumb = skin.verticalScrollbarThumb;
            var prevVUp = skin.verticalScrollbarUpButton;
            var prevVDown = skin.verticalScrollbarDownButton;
            var prevCursor = skin.settings.cursorColor;
            var prevSel = skin.settings.selectionColor;

            skin.verticalScrollbarThumb = SandboxTheme.ScrollbarThumb;
            skin.verticalScrollbarUpButton = GUIStyle.none;
            skin.verticalScrollbarDownButton = GUIStyle.none;
            skin.settings.cursorColor = SandboxTheme.Yellow;
            skin.settings.selectionColor = new Color(1f, 0.82f, 0f, 0.35f);

            try
            {
                // Sekme çubuğu
                DrawTabBar();
                GUILayout.Space(8f);

                switch (_tab)
                {
                    case 0: DrawPlayerTab(); break;
                    case 1: DrawItemsTab(); break;
                    case 2: DrawDenizensTab(); break;
                    case 3: DrawWorldTab(); break;
                    default: DrawSettingsTab(); break;
                }
            }
            finally
            {
                skin.verticalScrollbarThumb = prevVThumb;
                skin.verticalScrollbarUpButton = prevVUp;
                skin.verticalScrollbarDownButton = prevVDown;
                skin.settings.cursorColor = prevCursor;
                skin.settings.selectionColor = prevSel;
            }

            GUILayout.FlexibleSpace();
            GUILayout.EndVertical();

            // Alt durum çubuğu (sabit yükseklik — Layout/Repaint uyumunu korur)
            DrawDivider(1f, SandboxTheme.DividerTexture);
            GUILayout.BeginHorizontal(SandboxTheme.HeaderBar, GUILayout.Height(30f));
            if (_toastActiveFrame)
            {
                GUILayout.Label("▸ " + _toast, SandboxTheme.ToastText, GUILayout.Height(18f));
            }
            else if (!_inGameFrame)
            {
                GUILayout.Label("⚠ Oyuncu hazır değil — oyun içine girince değişiklikler uygulanır.", SandboxTheme.Warn, GUILayout.Height(18f));
            }
            else
            {
                KeyCode menuKey = cfg.Get<KeyCode>("Keys", "ToggleMenu");
                GUILayout.Label(menuKey + ": Kapat   ·   " + overlayKey + ": Sol alt HUD (" + OnOff(State.ShowOverlay) + ")   ·   Üst çubuktan sürükle", SandboxTheme.FooterHint, GUILayout.Height(18f));
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            // Sürükleme alanı: başlık çubuğunun sağındaki düğmeleri dışarıda bırak.
            GUI.DragWindow(new Rect(0f, 0f, Mathf.Max(120f, w - 165f), 46f));
        }

        private void DrawTabBar()
        {
            GUILayout.BeginHorizontal();
            for (int i = 0; i < Tabs.Length; i++)
            {
                bool active = _tab == i;
                if (GUILayout.Button(Tabs[i], active ? SandboxTheme.TabActive : SandboxTheme.TabInactive, GUILayout.Height(30f)))
                    _tab = i;
            }
            GUILayout.EndHorizontal();
        }

        // =============================================================== Hotkey'ler

        private void HandleHotkeys()
        {
            Event e = Event.current;
            if (e == null || e.keyCode == KeyCode.None) return;
            if (e.type == EventType.KeyUp) { _keysDown.Remove(e.keyCode); return; }
            if (e.type != EventType.KeyDown) return;
            if (_keysDown.Contains(e.keyCode)) return; // OS tuş otomatik tekrarı

            var cfg = _ctx.Config;
            var kc = e.keyCode;

            bool isMenuKey = kc == cfg.Get<KeyCode>("Keys", "ToggleMenu");

            // Arama kutularına yazarken harf/rakam kısayolları tetiklenmesin; menü tuşu her zaman çalışsın.
            if (!isMenuKey)
            {
                string focused = GUI.GetNameOfFocusedControl();
                if (focused == "itemSearch" || focused == "denSearch") return;
            }

            if (isMenuKey)
            {
                State.MenuOpen = !State.MenuOpen;
            }
            else if (kc == cfg.Get<KeyCode>("Keys", "GodMode"))
            {
                State.Toggle("Player", "GodMode");
                Toast("God mode: " + OnOff(State.GodMode));
            }
            else if (kc == cfg.Get<KeyCode>("Keys", "InfiniteStamina"))
            {
                State.Toggle("Player", "InfiniteStamina");
                Toast("Sonsuz stamina: " + OnOff(State.InfiniteStamina) + Degraded("infiniteStamina"));
            }
            else if (kc == cfg.Get<KeyCode>("Keys", "Fly"))
            {
                State.Toggle("Player", "Fly");
                Toast("Uçuş: " + OnOff(State.Fly));
            }
            else if (kc == cfg.Get<KeyCode>("Keys", "Noclip"))
            {
                State.Toggle("Player", "Noclip");
                Toast("Noclip: " + OnOff(State.Noclip));
            }
            else if (kc == cfg.Get<KeyCode>("Keys", "ToggleOverlay"))
            {
                State.Toggle("UI", "ShowOverlay");
                Toast("Sol alt durum HUD'u: " + OnOff(State.ShowOverlay));
            }
            else
            {
                return; // Sandbox'a ait değil; oyunun tuşu olabilir
            }

            _keysDown.Add(kc);
            e.Use();
        }

        // =============================================================== Oyuncu sekmesi

        private void DrawPlayerTab()
        {
            var miss = _api.MissingReflectionFields;
            var cfg = _ctx.Config;

            _playerScroll = GUILayout.BeginScrollView(
                _playerScroll,
                false,
                false,
                GUIStyle.none,
                SandboxTheme.Scrollbar,
                GUILayout.Height(_winRect.height - 150f));

            GUILayout.Label("KORUMA & KAYNAKLAR", SandboxTheme.SectionTitle);
            GUILayout.BeginHorizontal();
            ToggleCard("God Mode", "Hasar ve ölüm bağışıklığı", "Player", "GodMode", cfg.Get<KeyCode>("Keys", "GodMode").ToString(), true);
            ToggleCard("Sonsuz Stamina", "Kavrama gücü tükenmez", "Player", "InfiniteStamina", cfg.Get<KeyCode>("Keys", "InfiniteStamina").ToString(), !miss.Contains("infiniteStamina"));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            ToggleCard("Sonsuz Mermi", "Eşya kullanımları tükenmez", "Player", "InfiniteAmmo", null, !miss.Contains("infiniteAmmo"));
            ToggleCard("Sonsuz Şarj", "Şarjlı eşyalar boşalmaz", "Player", "InfiniteCharge", null, !miss.Contains("infiniteCharge"));
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            ToggleCard("Düşüş Hasarı Kapalı", "Yüksekten düşüş hasarı yok", "Player", "NoFallDamage", null, true);
            ToggleCard("Hedefsiz (No Target)", "Düşmanlar seni hedeflemez", "Player", "NoTarget", null, true);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            ToggleCard("Ölümcül Zemin Kapalı", "Death goo durdurulur", "Player", "DisableDeathFloor", null, true);
            GUILayout.Space(6f);
            GUILayoutUtility.GetRect(GUIContent.none, SandboxTheme.ToggleCardDisabled, GUILayout.Height(48f), GUILayout.ExpandWidth(true));
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            GUILayout.Label("HAREKET", SandboxTheme.SectionTitle);
            GUILayout.BeginHorizontal();
            ToggleCard("Her Yere Tutunma", "Tüm yüzeylere tırman", "Player", "ClimbAnywhere", null, !miss.Contains("forceGrabAnywhere"));
            ToggleCard("Uçuş (Fly)", "Havada serbest hareket", "Player", "Fly", cfg.Get<KeyCode>("Keys", "Fly").ToString(), true);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            ToggleCard("Noclip", "Duvarlardan geç, yerçekimi yok", "Player", "Noclip", cfg.Get<KeyCode>("Keys", "Noclip").ToString(), true);
            GUILayout.Space(6f);
            GUILayoutUtility.GetRect(GUIContent.none, SandboxTheme.ToggleCardDisabled, GUILayout.Height(48f), GUILayout.ExpandWidth(true));
            GUILayout.EndHorizontal();

            GUILayout.Space(8f);
            GUILayout.Label("HIZ & ZAMAN", SandboxTheme.SectionTitle);
            GUILayout.BeginVertical(SandboxTheme.Card);
            SliderCardRow("Oyuncu Hızı", "Player", "SpeedMult", 0.25f, 4f, SpeedPresets);
            GUILayout.Space(6f);
            SliderCardRow("Zaman Ölçeği", "Time", "Timescale", 0.05f, 2f, TimePresets);
            GUILayout.EndVertical();

            GUILayout.Space(8f);
            GUILayout.Label("HIZLI EYLEMLER", SandboxTheme.SectionTitle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("İyileş (HP + Stamina)", SandboxTheme.PrimaryButton, GUILayout.Height(30f)))
            {
                var err = _api.HealFull();
                Toast(err ?? "Can ve stamina dolduruldu.");
            }
            if (GUILayout.Button("Dirilt", SandboxTheme.Button, GUILayout.Height(30f)))
            {
                var err = _api.RevivePlayer();
                Toast(err ?? "Diriltildin.");
            }
            if (GUILayout.Button("Tümünü Kapat", SandboxTheme.Button, GUILayout.Height(30f)))
            {
                State.DisableAllCheats();
                Toast("Tüm hileler kapatıldı, hız/zaman 1× yapıldı.");
            }
            if (GUILayout.Button("Öldür", SandboxTheme.DangerButton, GUILayout.Height(30f), GUILayout.Width(90f)))
            {
                var err = _api.KillPlayer();
                if (err != null)
                {
                    Toast(err);
                }
                else if (State.GodMode)
                {
                    State.Set("Player", "GodMode", false);
                    Toast("Öldün. (God mode da kapatıldı)");
                }
                else
                {
                    Toast("Öldün.");
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.EndScrollView();
        }

        // =============================================================== Eşyalar sekmesi

        private void DrawItemsTab()
        {
            bool dbEmpty = _api.ItemPrefabs.Count == 0;
            string q = (_itemSearch ?? "").Trim();
            var items = _api.ItemPrefabs
                .Where(g => g != null && (q.Length == 0 || g.name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0))
                .ToList();

            GUILayout.BeginHorizontal();
            GUILayout.Label("ARA", SandboxTheme.SectionTitle, GUILayout.Width(34f), GUILayout.Height(26f));
            GUI.SetNextControlName("itemSearch");
            _itemSearch = GUILayout.TextField(_itemSearch, SandboxTheme.TextField, GUILayout.Height(26f), GUILayout.ExpandWidth(true));
            if (GUILayout.Button("✕", SandboxTheme.PresetButton, GUILayout.Width(28f), GUILayout.Height(26f)))
                _itemSearch = "";
            GUILayout.Space(4f);
            GUILayout.Label(items.Count + " / " + _api.ItemPrefabs.Count, SandboxTheme.CountBadge, GUILayout.Height(24f), GUILayout.Width(74f));
            GUILayout.Space(4f);
            if (GUILayout.Button("Listeyi Tazele", SandboxTheme.Button, GUILayout.Width(118f), GUILayout.Height(26f)))
                Toast(_api.RefreshPrefabCaches() ? "Eşya ve düşman listesi tazelendi." : "Veritabanı henüz hazır değil — oyun içine gir.");
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            GUILayout.BeginHorizontal();
            GUILayout.Label("HEDEF EL", SandboxTheme.SectionTitle, GUILayout.Width(68f), GUILayout.Height(24f));
            for (int h = 0; h < HandTabs.Length; h++)
            {
                if (GUILayout.Button(HandTabs[h], _itemHand == h ? SandboxTheme.PresetActive : SandboxTheme.PresetButton, GUILayout.Width(96f), GUILayout.Height(24f)))
                    _itemHand = h;
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            GUILayout.BeginVertical(SandboxTheme.Card);
            _itemScroll = GUILayout.BeginScrollView(
                _itemScroll,
                false,
                true,
                GUIStyle.none,
                SandboxTheme.Scrollbar,
                GUILayout.Height(_winRect.height - 236f));

            if (dbEmpty)
            {
                GUILayout.Label("⚠ Eşya veritabanı henüz yüklenmedi. Oyun içine gir ve 'Listeyi Tazele'ye bas.", SandboxTheme.Warn);
            }
            else if (items.Count == 0)
            {
                GUILayout.Label("Aramaya uygun eşya bulunamadı.", SandboxTheme.Muted);
            }
            else
            {
                string handLabel = _itemHand == 0 ? "Sol Ele" : "Sağ Ele";
                for (int i = 0; i < items.Count; i++)
                {
                    var go = items[i];
                    GUILayout.BeginHorizontal((i % 2 == 0) ? SandboxTheme.Row : SandboxTheme.RowAlternate, GUILayout.Height(28f));
                    GUILayout.Label((i + 1) + ".  " + go.name, SandboxTheme.Label, GUILayout.ExpandWidth(true), GUILayout.Height(22f));
                    if (GUILayout.Button("Çantaya", SandboxTheme.PrimaryButton, GUILayout.Width(76f), GUILayout.Height(22f)))
                    {
                        var err = _api.GiveItemToInventory(go);
                        Toast(err ?? "Çantaya verildi: " + go.name);
                    }
                    if (GUILayout.Button(handLabel, SandboxTheme.Button, GUILayout.Width(74f), GUILayout.Height(22f)))
                    {
                        var err = _api.GiveItemToHand(go, _itemHand);
                        Toast(err ?? "Ele verildi: " + go.name);
                    }
                    if (GUILayout.Button("Öne At", SandboxTheme.Button, GUILayout.Width(68f), GUILayout.Height(22f)))
                    {
                        var err = _api.SpawnPrefabToWorld(go, false);
                        Toast(err ?? "Öne atıldı: " + go.name);
                    }
                    GUILayout.EndHorizontal();
                }
            }

            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        // =============================================================== Düşmanlar sekmesi

        private void DrawDenizensTab()
        {
            bool dbEmpty = _api.DenizenPrefabs.Count == 0;
            string q = (_denSearch ?? "").Trim();
            var dens = _api.DenizenPrefabs
                .Where(g => g != null && (q.Length == 0 || g.name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0))
                .ToList();

            GUILayout.BeginHorizontal();
            GUILayout.Label("ARA", SandboxTheme.SectionTitle, GUILayout.Width(34f), GUILayout.Height(26f));
            GUI.SetNextControlName("denSearch");
            _denSearch = GUILayout.TextField(_denSearch, SandboxTheme.TextField, GUILayout.Height(26f), GUILayout.ExpandWidth(true));
            if (GUILayout.Button("✕", SandboxTheme.PresetButton, GUILayout.Width(28f), GUILayout.Height(26f)))
                _denSearch = "";
            GUILayout.Space(4f);
            GUILayout.Label(dens.Count + " / " + _api.DenizenPrefabs.Count, SandboxTheme.CountBadge, GUILayout.Height(24f), GUILayout.Width(68f));
            GUILayout.Space(4f);
            if (GUILayout.Button("Tazele", SandboxTheme.Button, GUILayout.Width(72f), GUILayout.Height(26f)))
                Toast(_api.RefreshPrefabCaches() ? "Liste tazelendi." : "Veritabanı henüz hazır değil — oyun içine gir.");
            if (GUILayout.Button("Tümünü Öldür", SandboxTheme.DangerButton, GUILayout.Width(122f), GUILayout.Height(26f)))
            {
                int n = _api.KillAllDenizens();
                Toast(n + " düşman öldürüldü.");
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            GUILayout.BeginVertical(SandboxTheme.Card);
            _denScroll = GUILayout.BeginScrollView(
                _denScroll,
                false,
                true,
                GUIStyle.none,
                SandboxTheme.Scrollbar,
                GUILayout.Height(_winRect.height - 208f));

            if (dbEmpty)
            {
                GUILayout.Label("⚠ Düşman veritabanı henüz yüklenmedi. Oyun içine gir ve 'Listeyi Tazele'ye bas.", SandboxTheme.Warn);
            }
            else if (dens.Count == 0)
            {
                GUILayout.Label("Aramaya uygun düşman bulunamadı.", SandboxTheme.Muted);
            }
            else
            {
                for (int i = 0; i < dens.Count; i++)
                {
                    var go = dens[i];
                    GUILayout.BeginHorizontal((i % 2 == 0) ? SandboxTheme.Row : SandboxTheme.RowAlternate, GUILayout.Height(28f));
                    GUILayout.Label((i + 1) + ".  " + go.name, SandboxTheme.Label, GUILayout.ExpandWidth(true), GUILayout.Height(22f));
                    if (GUILayout.Button("Önüne Çağır", SandboxTheme.PrimaryButton, GUILayout.Width(104f), GUILayout.Height(22f)))
                    {
                        var err = _api.SpawnPrefabToWorld(go, false);
                        Toast(err ?? "Önüne çağrıldı: " + go.name);
                    }
                    if (GUILayout.Button("Altına Çağır", SandboxTheme.Button, GUILayout.Width(104f), GUILayout.Height(22f)))
                    {
                        var err = _api.SpawnDenizenNearby(go);
                        Toast(err ?? "Altına çağrıldı: " + go.name);
                    }
                    GUILayout.EndHorizontal();
                }
            }

            GUILayout.EndScrollView();
            GUILayout.EndVertical();
        }

        // =============================================================== Dünya sekmesi

        private void DrawWorldTab()
        {
            GUILayout.Label("KOŞU & DÜNYA BİLGİSİ", SandboxTheme.SectionTitle);
            GUILayout.BeginHorizontal();
            InfoCard("KOŞU TOHUMU", _api.GetRunSeed());
            InfoCard("DÜNYA TOHUMU", _api.GetWorldSeed());
            InfoCard("OYUN SÜRÜMÜ", _ctx.GameVersion);
            GUILayout.EndHorizontal();

            GUILayout.Space(6f);
            Vector3 pos;
            string posText = _api.TryGetPlayerPosition(out pos)
                ? FormatVec(pos)
                : "Oyuncu yok";
            GUILayout.BeginHorizontal(SandboxTheme.Card);
            GUILayout.Label("CANLI KONUM", SandboxTheme.SectionTitle, GUILayout.Width(110f));
            GUILayout.Label(posText, SandboxTheme.ValueYellow);
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            GUILayout.Space(10f);
            GUILayout.Label("IŞINLANMA NOKTALARI (4 SLOT)", SandboxTheme.SectionTitle);

            for (int slot = 1; slot <= 4; slot++)
            {
                var info = _api.GetTeleportInfo(slot);
                bool has = info != null;
                bool stale = has && _api.IsTeleportSeedStale(info);

                GUILayout.BeginHorizontal(has ? SandboxTheme.CardActive : SandboxTheme.Card, GUILayout.Height(48f));
                GUILayout.BeginVertical(GUILayout.ExpandWidth(true));

                GUILayout.BeginHorizontal();
                GUILayout.Label((has ? "●  " : "○  ") + "Slot " + slot, has ? SandboxTheme.ValueYellow : SandboxTheme.LabelBold, GUILayout.Width(76f));
                if (has)
                {
                    GUILayout.Label(stale ? "ESKİ / FARKLI KOŞU" : "BU KOŞU", stale ? SandboxTheme.StatusWarn : SandboxTheme.StatusOk, GUILayout.Height(18f));
                }
                else
                {
                    GUILayout.Label("BOŞ", SandboxTheme.StatusMuted, GUILayout.Height(18f));
                }
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();

                GUILayout.Label(has ? "Konum: " + FormatVec(info.Pos) : "Henüz bir konum kaydedilmedi.", SandboxTheme.Muted);
                GUILayout.EndVertical();

                if (GUILayout.Button("Kaydet", SandboxTheme.PrimaryButton, GUILayout.Width(80f), GUILayout.Height(28f)))
                {
                    Toast(_api.SaveTeleport(slot)
                        ? "Slot " + slot + " kaydedildi."
                        : "Oyuncu yok — konum kaydedilmedi.");
                }

                GUI.enabled = has;
                if (GUILayout.Button("Işınlan", SandboxTheme.Button, GUILayout.Width(80f), GUILayout.Height(28f)))
                {
                    bool staleSeed;
                    if (_api.LoadTeleport(slot, out staleSeed))
                    {
                        var p = _api.Player;
                        if (p != null) p.AddIgnoreFallDamageTime(3f);
                        Toast(staleSeed
                            ? "Slot " + slot + " kaydına ışınlandın — dikkat: farklı koşu veya eski kayıt olabilir."
                            : "Slot " + slot + " kaydına ışınlandın.");
                    }
                    else
                    {
                        Toast("Işınlanılamadı — slot boş ya da oyuncu yok.");
                    }
                }
                if (GUILayout.Button("Sil", SandboxTheme.DangerButton, GUILayout.Width(54f), GUILayout.Height(28f)))
                {
                    Toast(_api.DeleteTeleport(slot)
                        ? "Slot " + slot + " silindi."
                        : "Slot " + slot + " silinemedi — disk yazma hatası.");
                }
                GUI.enabled = true;
                GUILayout.EndHorizontal();
                GUILayout.Space(4f);
            }
        }

        // =============================================================== Ayarlar & Yardım sekmesi

        private void DrawSettingsTab()
        {
            var cfg = _ctx.Config;

            _settingsScroll = GUILayout.BeginScrollView(
                _settingsScroll,
                false,
                false,
                GUIStyle.none,
                SandboxTheme.Scrollbar,
                GUILayout.Height(_winRect.height - 150f));

            GUILayout.Label("ARAYÜZ AYARLARI", SandboxTheme.SectionTitle);
            GUILayout.BeginHorizontal();
            ToggleCard("Sol Alt Durum Paneli", "Varsayılan kapalı; isteğe bağlı HUD", "UI", "ShowOverlay", cfg.Get<KeyCode>("Keys", "ToggleOverlay").ToString(), true);
            ToggleCard("Kısayol Bildirimleri", "Kapalı menüde geçici bildirim göster", "UI", "ShowHotkeyToasts", null, true);
            GUILayout.EndHorizontal();

            GUILayout.Space(4f);
            GUILayout.BeginVertical(SandboxTheme.Card);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Pencere Saydamlığı", SandboxTheme.LabelBold, GUILayout.Width(160f));
            float oldOp = State.MenuOpacity;
            float newOp = DrawYellowSlider(oldOp, 0.70f, 1.00f, 220f);
            GUILayout.Space(8f);
            GUILayout.Label(Mathf.RoundToInt(newOp * 100f) + "%", SandboxTheme.CountBadge, GUILayout.Width(48f), GUILayout.Height(20f));
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Konumu Sıfırla", SandboxTheme.PresetButton, GUILayout.Width(118f), GUILayout.Height(24f)))
            {
                CenterWindow();
                Toast("Menü ekranın ortasına alındı.");
            }
            if (Math.Abs(newOp - oldOp) > 0.005f)
                State.Set("UI", "MenuOpacity", newOp);
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();

            GUILayout.Space(8f);
            GUILayout.Label("KISAYOLLAR (CONFIG'DEN DEĞİŞTİRİLEBİLİR)", SandboxTheme.SectionTitle);
            GUILayout.BeginVertical(SandboxTheme.Card);
            GUILayout.BeginHorizontal();
            KeyRow("Menü aç / kapat", cfg.Get<KeyCode>("Keys", "ToggleMenu"));
            KeyRow("Sol alt HUD aç / kapat", cfg.Get<KeyCode>("Keys", "ToggleOverlay"));
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            KeyRow("God mode", cfg.Get<KeyCode>("Keys", "GodMode"));
            KeyRow("Sonsuz stamina", cfg.Get<KeyCode>("Keys", "InfiniteStamina"));
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            KeyRow("Uçuş (fly)", cfg.Get<KeyCode>("Keys", "Fly"));
            KeyRow("Noclip", cfg.Get<KeyCode>("Keys", "Noclip"));
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            KeyRow("ConfigurationManager", KeyCode.F1);
            GUILayout.BeginHorizontal(GUILayout.ExpandWidth(true));
            GUILayout.EndHorizontal();
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();

            GUILayout.Space(8f);
            GUILayout.Label("NOTLAR", SandboxTheme.SectionTitle);
            GUILayout.BeginVertical(SandboxTheme.Card);
            NoteLine("Ayarlar BepInEx\\config\\WKModKit.wkmodkit.sandbox.cfg dosyasında saklanır.");
            NoteLine("Sol alt durum paneli varsayılan olarak kapalıdır; " + cfg.Get<KeyCode>("Keys", "ToggleOverlay") + " tuşu veya üst çubuktaki HUD düğmesiyle açılıp kapatılır.");
            NoteLine("F1–F5 oyun içi geliştirici tuşlarıyla çakışmamak için WKModKit tuşları F6–F11 aralığındadır.");
            NoteLine("'Öne At' / 'Önüne Çağır' eşyayı veya düşmanı baktığın doğrultunun yakınına bırakır.");
            NoteLine("Işınlanma slotları mutlak dünya koordinatı saklar; farklı koşuda veya eski biçimli kayıtlarda uyarı gösterilir.");
            NoteLine("Arama kutusuna yazarken harf/rakam kısayolları tetiklenmez; menü tuşu her zaman çalışır.");
            NoteLine("Düşüş hasarı kapalıyken düşüş takibi duraklar: ayarı yere değmişken değiştirmen önerilir.");
            NoteLine("Hileli koşularda oyunun istatistik/ödül kayıtları etkilenebilir. Oyun güncellenirse modu yeniden derle.");
            GUILayout.EndVertical();

            GUILayout.EndScrollView();
        }

        // =============================================================== İsteğe bağlı HUD Overlay (F11)

        private void DrawOverlay()
        {
            if (Event.current == null || Event.current.type == EventType.Layout)
                RefreshOverlayCache();

            float width = 196f;
            float headerH = 22f;
            int count = _overlayLines.Count;
            float height = 18f + headerH + (count * 21f);
            float y = Mathf.Max(10f, Screen.height - height - 14f);
            var rect = new Rect(12f, y, width, height);

            GUILayout.BeginArea(rect, SandboxTheme.OverlayBox);
            GUILayout.BeginHorizontal(GUILayout.Height(headerH));
            GUILayout.Label("WK SANDBOX", SandboxTheme.OverlayTitle);
            GUILayout.FlexibleSpace();
            GUILayout.Label("[" + _ctx.Config.Get<KeyCode>("Keys", "ToggleOverlay") + "]", SandboxTheme.OverlayHint);
            GUILayout.EndHorizontal();

            for (int i = 0; i < count; i++)
                GUILayout.Label("▸ " + _overlayLines[i], SandboxTheme.OverlayTag, GUILayout.Height(19f));
            GUILayout.EndArea();
        }

        private void RefreshOverlayCache()
        {
            var miss = _api.MissingReflectionFields;
            bool[] b =
            {
                State.GodMode,
                State.InfiniteStamina && !miss.Contains("infiniteStamina"),
                State.InfiniteAmmo && !miss.Contains("infiniteAmmo"),
                State.InfiniteCharge && !miss.Contains("infiniteCharge"),
                State.NoFallDamage,
                State.ClimbAnywhere && !miss.Contains("forceGrabAnywhere"),
                State.Fly,
                State.Noclip,
                State.NoTarget,
                State.DisableDeathFloor,
            };
            float ts = State.Timescale;
            float sp = State.SpeedMult;

            bool changed = !_overlayBuilt || Math.Abs(ts - _ovf[0]) > 0.0001f || Math.Abs(sp - _ovf[1]) > 0.0001f;
            if (!changed)
            {
                for (int i = 0; i < b.Length; i++)
                {
                    if (b[i] != _ovb[i]) { changed = true; break; }
                }
            }
            if (!changed) return;

            _overlayLines.Clear();
            if (b[0]) _overlayLines.Add("GOD MODE");
            if (b[1]) _overlayLines.Add("STAMINA ∞");
            if (b[2]) _overlayLines.Add("MERMİ ∞");
            if (b[3]) _overlayLines.Add("ŞARJ ∞");
            if (b[4]) _overlayLines.Add("DÜŞÜŞ HASARI ✕");
            if (b[5]) _overlayLines.Add("HER YERE TUTUN");
            if (b[6]) _overlayLines.Add("UÇUŞ");
            if (b[7]) _overlayLines.Add("NOCLIP");
            if (b[8]) _overlayLines.Add("HEDEFSİZ");
            if (b[9]) _overlayLines.Add("ÖLÜMCÜL ZEMİN ✕");
            if (Math.Abs(ts - 1f) > 0.001f) _overlayLines.Add("ZAMAN ×" + ts.ToString("0.##", CultureInfo.InvariantCulture));
            if (Math.Abs(sp - 1f) > 0.001f) _overlayLines.Add("HIZ ×" + sp.ToString("0.##", CultureInfo.InvariantCulture));
            if (_overlayLines.Count == 0) _overlayLines.Add("Etkin hile yok");

            for (int i = 0; i < b.Length; i++) _ovb[i] = b[i];
            _ovf[0] = ts;
            _ovf[1] = sp;
            _overlayBuilt = true;
        }

        // =============================================================== Geçici Kısayol Bildirimi

        private void DrawFloatingToast()
        {
            if (string.IsNullOrEmpty(_toast)) return;
            float w = Mathf.Clamp(_toast.Length * 7.8f + 56f, 220f, 460f);
            float h = 34f;
            var rect = new Rect((Screen.width - w) * 0.5f, Screen.height - h - 24f, w, h);

            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, _toastAlphaFrame);
            GUI.Box(rect, "▸ " + _toast, SandboxTheme.ToastBox);
            GUI.color = prev;
        }

        // =============================================================== Yardımcı UI bileşenleri

        private void ToggleCard(string title, string subtitle, string section, string key, string keyHint, bool enabled)
        {
            bool oldVal = _ctx.Config.Get<bool>(section, key);
            GUIStyle cardStyle = !enabled
                ? SandboxTheme.ToggleCardDisabled
                : (oldVal ? SandboxTheme.ToggleCardOn : SandboxTheme.ToggleCardOff);

            Rect cardRect = GUILayoutUtility.GetRect(GUIContent.none, cardStyle, GUILayout.Height(48f), GUILayout.ExpandWidth(true));
            bool clicked;
            if (enabled)
            {
                clicked = GUI.Button(cardRect, GUIContent.none, cardStyle);
            }
            else
            {
                if (Event.current != null && Event.current.type == EventType.Repaint)
                    cardStyle.Draw(cardRect, false, false, false, false);
                clicked = false;
            }

            float innerX = cardRect.x + 11f;
            float pillW = 54f;
            float pillH = 20f;
            float textW = Mathf.Max(40f, cardRect.width - pillW - 28f);

            float titleW = Mathf.Min(textW, title.Length * 7.4f + 8f);
            GUI.Label(new Rect(innerX, cardRect.y + 7f, titleW, 18f), title, enabled ? SandboxTheme.LabelBold : SandboxTheme.Muted);

            if (!string.IsNullOrEmpty(keyHint))
            {
                float badgeW = Mathf.Max(30f, keyHint.Length * 7.2f + 12f);
                float badgeX = innerX + titleW + 4f;
                if (badgeX + badgeW < cardRect.xMax - pillW - 14f)
                    GUI.Label(new Rect(badgeX, cardRect.y + 7f, badgeW, 17f), keyHint, SandboxTheme.KeyBadge);
            }

            GUI.Label(
                new Rect(innerX, cardRect.y + 25f, textW, 16f),
                enabled ? subtitle : "Oyun güncellendi — kullanılamıyor",
                SandboxTheme.Muted);

            GUI.Label(
                new Rect(cardRect.xMax - pillW - 10f, cardRect.y + (cardRect.height - pillH) * 0.5f, pillW, pillH),
                enabled ? (oldVal ? "AÇIK" : "KAPALI") : "YOK",
                (enabled && oldVal) ? SandboxTheme.PillOn : SandboxTheme.PillOff);

            if (clicked)
                State.Set(section, key, !oldVal);
        }

        private void SliderCardRow(string label, string section, string key, float min, float max, float[] presets)
        {
            float oldVal = _ctx.Config.Get<float>(section, key);
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, SandboxTheme.LabelBold, GUILayout.Width(105f), GUILayout.Height(22f));
            GUILayout.Label("×" + oldVal.ToString("0.##", CultureInfo.InvariantCulture), SandboxTheme.CountBadge, GUILayout.Width(52f), GUILayout.Height(20f));
            GUILayout.Space(8f);
            float newVal = DrawYellowSlider(oldVal, min, max, 165f);
            GUILayout.Space(8f);

            for (int i = 0; i < presets.Length; i++)
            {
                float pv = presets[i];
                bool isCurrent = Math.Abs(oldVal - pv) < 0.01f;
                string txt = pv.ToString("0.##", CultureInfo.InvariantCulture) + "×";
                if (GUILayout.Button(txt, isCurrent ? SandboxTheme.PresetActive : SandboxTheme.PresetButton, GUILayout.Width(44f), GUILayout.Height(22f)))
                    newVal = pv;
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndHorizontal();

            if (Math.Abs(newVal - oldVal) > 0.0001f)
                State.Set(section, key, newVal);
        }

        private static float DrawYellowSlider(float value, float min, float max, float width)
        {
            float val = GUILayout.HorizontalSlider(value, min, max, SandboxTheme.SliderTrack, SandboxTheme.SliderThumb, GUILayout.Width(width), GUILayout.Height(22f));
            Rect r = GUILayoutUtility.GetLastRect();
            if (Event.current != null && Event.current.type == EventType.Repaint)
            {
                float t = Mathf.Clamp01((val - min) / Mathf.Max(0.0001f, max - min));
                float fillW = Mathf.Max(0f, (r.width - 14f) * t);
                float fillY = r.y + (r.height - 6f) * 0.5f;
                if (fillW > 1f)
                    GUI.DrawTexture(new Rect(r.x + 1f, fillY, fillW, 6f), SandboxTheme.SliderFillTexture);
            }
            return val;
        }

        private static void InfoCard(string label, string value)
        {
            GUILayout.BeginVertical(SandboxTheme.Card, GUILayout.ExpandWidth(true));
            GUILayout.Label(label, SandboxTheme.SectionTitle);
            GUILayout.Label(value, SandboxTheme.ValueYellow);
            GUILayout.EndVertical();
        }

        private static void KeyRow(string label, KeyCode key)
        {
            GUILayout.BeginHorizontal(GUILayout.ExpandWidth(true), GUILayout.Height(24f));
            GUILayout.Label(label, SandboxTheme.Label, GUILayout.ExpandWidth(true));
            GUILayout.Label(key.ToString(), SandboxTheme.KeyBadge, GUILayout.MinWidth(58f), GUILayout.Height(19f));
            GUILayout.Space(8f);
            GUILayout.EndHorizontal();
        }

        private static void NoteLine(string text)
        {
            GUILayout.Label("▸ " + text, SandboxTheme.Muted);
            GUILayout.Space(2f);
        }

        private static void DrawHazardStripe(Rect rect)
        {
            if (SandboxTheme.HazardStripeTexture == null) return;
            GUI.DrawTextureWithTexCoords(rect, SandboxTheme.HazardStripeTexture, new Rect(0f, 0f, rect.width / 16f, rect.height / 16f));
        }

        private static void DrawDivider(float height, Texture2D tex)
        {
            Rect r = GUILayoutUtility.GetRect(0f, height, GUILayout.ExpandWidth(true));
            if (tex != null)
                GUI.DrawTexture(r, tex);
        }

        private void Toast(string msg)
        {
            _toast = msg;
            _toastUntil = Time.unscaledTime + ToastDuration;
            _ctx.LogDebug("[sandbox] " + msg);
        }

        private static string OnOff(bool b) { return b ? "AÇIK" : "KAPALI"; }

        private static string FormatVec(Vector3 v)
        {
            return v.x.ToString("0.0", CultureInfo.InvariantCulture) + ", " +
                   v.y.ToString("0.0", CultureInfo.InvariantCulture) + ", " +
                   v.z.ToString("0.0", CultureInfo.InvariantCulture);
        }

        private string Degraded(string field)
        {
            return _api.MissingReflectionFields.Contains(field) ? " (oyun güncellendi — oyuna uygulanamaz)" : "";
        }
    }
}
