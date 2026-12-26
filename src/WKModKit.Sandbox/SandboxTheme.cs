using System.Collections.Generic;
using UnityEngine;

namespace WKModKit.Sandbox
{
    /// <summary>
    /// WKModKit Sandbox için sarı-siyah (endüstriyel siyah / hazard sarısı) IMGUI tema motoru.
    /// Tüm prosedürel dokular önbelleğe alınır ve kapanışta <see cref="Dispose"/> ile temizlenir.
    /// </summary>
    internal static class SandboxTheme
    {
        // ---- Renk paleti (Sarı-Siyah) ----
        public static readonly Color Obsidian = new Color(0.043f, 0.043f, 0.051f, 0.96f);       // #0B0B0D
        public static readonly Color HeaderBg = new Color(0.071f, 0.071f, 0.086f, 0.99f);       // #121216
        public static readonly Color Carbon = new Color(0.086f, 0.086f, 0.106f, 0.96f);         // #16161B
        public static readonly Color Elevated = new Color(0.118f, 0.118f, 0.145f, 0.98f);       // #1E1E25
        public static readonly Color ElevatedHover = new Color(0.165f, 0.145f, 0.055f, 0.99f);  // #2A250E
        public static readonly Color RowAlt = new Color(0.102f, 0.102f, 0.125f, 0.96f);         // #1A1A20
        public static readonly Color Border = new Color(0.20f, 0.20f, 0.24f, 1f);               // #33333D
        public static readonly Color BorderSoft = new Color(0.15f, 0.15f, 0.18f, 1f);           // #26262E

        public static readonly Color Yellow = new Color(1.00f, 0.816f, 0.00f, 1f);              // #FFD000
        public static readonly Color YellowBright = new Color(1.00f, 0.89f, 0.30f, 1f);         // #FFE34D
        public static readonly Color YellowDeep = new Color(0.79f, 0.63f, 0.00f, 1f);           // #C9A100
        public static readonly Color YellowTint = new Color(0.16f, 0.13f, 0.02f, 0.98f);        // #292105
        public static readonly Color TextOnYellow = new Color(0.04f, 0.04f, 0.05f, 1f);         // #0A0A0D

        public static readonly Color TextPrimary = new Color(0.95f, 0.95f, 0.96f, 1f);          // #F2F2F5
        public static readonly Color TextMuted = new Color(0.62f, 0.62f, 0.68f, 1f);            // #9E9EAD
        public static readonly Color TextWarn = new Color(1.00f, 0.72f, 0.16f, 1f);             // #FFB829
        public static readonly Color TextOk = new Color(0.32f, 0.90f, 0.50f, 1f);               // #52E680

        public static readonly Color DangerBg = new Color(0.18f, 0.06f, 0.07f, 0.98f);          // #2E0F12
        public static readonly Color DangerBorder = new Color(0.86f, 0.18f, 0.18f, 1f);         // #DC2E2E
        public static readonly Color DangerHover = new Color(0.55f, 0.10f, 0.12f, 1f);          // #8C1A1F
        public static readonly Color DangerText = new Color(1.00f, 0.68f, 0.68f, 1f);           // #FFADAD

        // ---- Dokular ----
        private static readonly List<Texture2D> _textures = new List<Texture2D>();
        private static bool _initialized;
        private static float _lastOpacity = -1f;

        private static Texture2D _winBgTex;
        private static Texture2D _headerBgTex;
        private static Texture2D _hazardStripeTex;
        private static Texture2D _cardTex;
        private static Texture2D _cardActiveTex;
        private static Texture2D _overlayTex;
        private static Texture2D _toastTex;
        private static Texture2D _dividerTex;
        private static Texture2D _yellowBarTex;
        private static Texture2D _btnNormalTex;
        private static Texture2D _btnHoverTex;
        private static Texture2D _btnActiveTex;
        private static Texture2D _primaryNormalTex;
        private static Texture2D _primaryHoverTex;
        private static Texture2D _primaryActiveTex;
        private static Texture2D _dangerNormalTex;
        private static Texture2D _dangerHoverTex;
        private static Texture2D _rowNormalTex;
        private static Texture2D _rowAltTex;
        private static Texture2D _pillOnTex;
        private static Texture2D _pillOffTex;
        private static Texture2D _badgeYellowTex;
        private static Texture2D _badgeDarkTex;
        private static Texture2D _badgeOkTex;
        private static Texture2D _inputNormalTex;
        private static Texture2D _inputFocusTex;
        private static Texture2D _sliderTrackTex;
        private static Texture2D _sliderFillTex;
        private static Texture2D _sliderThumbTex;
        private static Texture2D _sliderThumbHoverTex;
        private static Texture2D _scrollTrackTex;
        private static Texture2D _scrollThumbTex;
        private static Texture2D _scrollThumbHoverTex;

        // ---- Stiller ----
        public static GUIStyle Window;
        public static GUIStyle HeaderBar;
        public static GUIStyle ContentArea;
        public static GUIStyle Card;
        public static GUIStyle CardActive;
        public static GUIStyle ToggleCardOff;
        public static GUIStyle ToggleCardOn;
        public static GUIStyle ToggleCardDisabled;
        public static GUIStyle OverlayBox;
        public static GUIStyle ToastBox;
        public static GUIStyle BrandBadge;
        public static GUIStyle Title;
        public static GUIStyle SectionTitle;
        public static GUIStyle Label;
        public static GUIStyle LabelBold;
        public static GUIStyle Muted;
        public static GUIStyle ValueYellow;
        public static GUIStyle Warn;
        public static GUIStyle StatusOk;
        public static GUIStyle StatusMuted;
        public static GUIStyle StatusWarn;
        public static GUIStyle Button;
        public static GUIStyle PrimaryButton;
        public static GUIStyle DangerButton;
        public static GUIStyle PresetButton;
        public static GUIStyle PresetActive;
        public static GUIStyle CloseButton;
        public static GUIStyle TabInactive;
        public static GUIStyle TabActive;
        public static GUIStyle PillOn;
        public static GUIStyle PillOff;
        public static GUIStyle KeyBadge;
        public static GUIStyle VersionBadge;
        public static GUIStyle CountBadge;
        public static GUIStyle Row;
        public static GUIStyle RowAlternate;
        public static GUIStyle TextField;
        public static GUIStyle SliderTrack;
        public static GUIStyle SliderThumb;
        public static GUIStyle Scrollbar;
        public static GUIStyle ScrollbarThumb;
        public static GUIStyle OverlayTitle;
        public static GUIStyle OverlayHint;
        public static GUIStyle OverlayTag;
        public static GUIStyle ToastText;
        public static GUIStyle FooterHint;

        public static Texture2D HazardStripeTexture => _hazardStripeTex;
        public static Texture2D DividerTexture => _dividerTex;
        public static Texture2D YellowBarTexture => _yellowBarTex;
        public static Texture2D SliderFillTexture => _sliderFillTex;

        /// <summary>Stilleri tek seferlik hazırlar; pencere saydamlığı değişirse yalnız ilgili dokuları günceller.</summary>
        public static void Ensure(float opacity)
        {
            float clamped = Mathf.Clamp(opacity, 0.70f, 1.00f);
            if (!_initialized)
            {
                BuildAll(clamped);
                _initialized = true;
                _lastOpacity = clamped;
                return;
            }

            if (Mathf.Abs(clamped - _lastOpacity) > 0.01f)
            {
                UpdateOpacity(clamped);
                _lastOpacity = clamped;
            }
        }

        private static void BuildAll(float opacity)
        {
            var winColor = new Color(Obsidian.r, Obsidian.g, Obsidian.b, opacity);
            var hdrColor = new Color(HeaderBg.r, HeaderBg.g, HeaderBg.b, Mathf.Min(1f, opacity + 0.03f));
            var ovColor = new Color(Obsidian.r, Obsidian.g, Obsidian.b, Mathf.Clamp(opacity, 0.80f, 0.96f));

            _winBgTex = MakeBordered(winColor, YellowDeep, 1);
            _headerBgTex = MakeSolid(hdrColor);
            _hazardStripeTex = MakeHazardStripe(Yellow, new Color(0.05f, 0.05f, 0.06f, 1f), 16);
            _cardTex = MakeBordered(Carbon, BorderSoft, 1);
            _cardActiveTex = MakeLeftAccentCard(YellowTint, YellowDeep, Yellow, 3);
            _overlayTex = MakeLeftAccentCard(ovColor, Border, Yellow, 3);
            _toastTex = MakeLeftAccentCard(new Color(0.05f, 0.05f, 0.06f, 0.96f), Yellow, Yellow, 4);
            _dividerTex = MakeSolid(new Color(0.22f, 0.20f, 0.12f, 0.9f));
            _yellowBarTex = MakeSolid(Yellow);

            _btnNormalTex = MakeBordered(Elevated, Border, 1);
            _btnHoverTex = MakeBordered(ElevatedHover, Yellow, 1);
            _btnActiveTex = MakeBordered(Yellow, YellowBright, 1);

            _primaryNormalTex = MakeBordered(Yellow, YellowBright, 1);
            _primaryHoverTex = MakeBordered(YellowBright, Color.white, 1);
            _primaryActiveTex = MakeBordered(YellowDeep, Yellow, 1);

            _dangerNormalTex = MakeBordered(DangerBg, DangerBorder, 1);
            _dangerHoverTex = MakeBordered(DangerHover, new Color(1f, 0.45f, 0.45f, 1f), 1);

            _rowNormalTex = MakeSolid(new Color(0.085f, 0.085f, 0.105f, 0.92f));
            _rowAltTex = MakeSolid(RowAlt);

            _pillOnTex = MakeBordered(Yellow, YellowBright, 1);
            _pillOffTex = MakeBordered(new Color(0.14f, 0.14f, 0.17f, 1f), new Color(0.27f, 0.27f, 0.32f, 1f), 1);

            _badgeYellowTex = MakeBordered(Yellow, YellowBright, 1);
            _badgeDarkTex = MakeBordered(new Color(0.09f, 0.09f, 0.11f, 1f), YellowDeep, 1);
            _badgeOkTex = MakeBordered(new Color(0.06f, 0.17f, 0.09f, 1f), new Color(0.22f, 0.72f, 0.38f, 1f), 1);

            _inputNormalTex = MakeBordered(new Color(0.055f, 0.055f, 0.07f, 1f), Border, 1);
            _inputFocusTex = MakeBordered(new Color(0.07f, 0.065f, 0.045f, 1f), Yellow, 1);

            _sliderTrackTex = MakeBordered(new Color(0.05f, 0.05f, 0.065f, 1f), Border, 1);
            _sliderFillTex = MakeSolid(Yellow);
            _sliderThumbTex = MakeBordered(Yellow, TextOnYellow, 1);
            _sliderThumbHoverTex = MakeBordered(YellowBright, TextOnYellow, 1);

            _scrollTrackTex = MakeSolid(new Color(0.06f, 0.06f, 0.075f, 1f));
            _scrollThumbTex = MakeBordered(new Color(0.45f, 0.37f, 0.06f, 1f), YellowDeep, 1);
            _scrollThumbHoverTex = MakeBordered(Yellow, YellowBright, 1);

            var boxBorder = new RectOffset(2, 2, 2, 2);
            var cardBorder = new RectOffset(4, 2, 2, 2);

            Window = new GUIStyle
            {
                normal = { background = _winBgTex, textColor = TextPrimary },
                border = boxBorder,
                padding = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0)
            };

            HeaderBar = new GUIStyle
            {
                normal = { background = _headerBgTex, textColor = TextPrimary },
                padding = new RectOffset(14, 10, 8, 8)
            };

            ContentArea = new GUIStyle
            {
                padding = new RectOffset(12, 12, 10, 6)
            };

            Card = new GUIStyle
            {
                normal = { background = _cardTex, textColor = TextPrimary },
                border = boxBorder,
                padding = new RectOffset(10, 10, 8, 8),
                margin = new RectOffset(0, 0, 2, 2)
            };

            CardActive = new GUIStyle
            {
                normal = { background = _cardActiveTex, textColor = TextPrimary },
                border = cardBorder,
                padding = new RectOffset(10, 10, 8, 8),
                margin = new RectOffset(0, 0, 2, 2)
            };

            ToggleCardOff = new GUIStyle
            {
                normal = { background = _cardTex, textColor = TextPrimary },
                hover = { background = _btnHoverTex, textColor = YellowBright },
                border = boxBorder,
                padding = new RectOffset(10, 8, 7, 7),
                margin = new RectOffset(2, 2, 2, 2)
            };

            ToggleCardOn = new GUIStyle
            {
                normal = { background = _cardActiveTex, textColor = YellowBright },
                hover = { background = _cardActiveTex, textColor = Color.white },
                border = cardBorder,
                padding = new RectOffset(10, 8, 7, 7),
                margin = new RectOffset(2, 2, 2, 2)
            };

            ToggleCardDisabled = new GUIStyle
            {
                normal = { background = _rowNormalTex, textColor = TextMuted },
                border = boxBorder,
                padding = new RectOffset(10, 8, 7, 7),
                margin = new RectOffset(2, 2, 2, 2)
            };

            OverlayBox = new GUIStyle
            {
                normal = { background = _overlayTex, textColor = TextPrimary },
                border = cardBorder,
                padding = new RectOffset(10, 10, 8, 8)
            };

            ToastBox = new GUIStyle
            {
                normal = { background = _toastTex, textColor = Yellow },
                border = cardBorder,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(14, 14, 7, 7)
            };

            BrandBadge = new GUIStyle
            {
                normal = { background = _badgeYellowTex, textColor = TextOnYellow },
                border = boxBorder,
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(7, 7, 2, 2)
            };

            Title = new GUIStyle
            {
                normal = { textColor = TextPrimary },
                fontSize = 14,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };

            SectionTitle = new GUIStyle
            {
                normal = { textColor = Yellow },
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(2, 0, 2, 2)
            };

            Label = new GUIStyle
            {
                normal = { textColor = TextPrimary },
                fontSize = 12,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = false
            };

            LabelBold = new GUIStyle(Label)
            {
                fontStyle = FontStyle.Bold
            };

            Muted = new GUIStyle
            {
                normal = { textColor = TextMuted },
                fontSize = 11,
                alignment = TextAnchor.MiddleLeft,
                wordWrap = true
            };

            ValueYellow = new GUIStyle
            {
                normal = { textColor = Yellow },
                fontSize = 13,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };

            Warn = new GUIStyle
            {
                normal = { textColor = TextWarn },
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                alignment = TextAnchor.MiddleLeft
            };

            StatusOk = new GUIStyle
            {
                normal = { background = _badgeOkTex, textColor = TextOk },
                border = boxBorder,
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 2, 2)
            };

            StatusMuted = new GUIStyle
            {
                normal = { background = _pillOffTex, textColor = TextMuted },
                border = boxBorder,
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 2, 2)
            };

            StatusWarn = new GUIStyle
            {
                normal = { background = _badgeDarkTex, textColor = TextWarn },
                border = boxBorder,
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 2, 2)
            };

            Button = new GUIStyle
            {
                normal = { background = _btnNormalTex, textColor = TextPrimary },
                hover = { background = _btnHoverTex, textColor = Yellow },
                active = { background = _btnActiveTex, textColor = TextOnYellow },
                border = boxBorder,
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(10, 10, 4, 4),
                margin = new RectOffset(2, 2, 1, 1)
            };

            PrimaryButton = new GUIStyle
            {
                normal = { background = _primaryNormalTex, textColor = TextOnYellow },
                hover = { background = _primaryHoverTex, textColor = TextOnYellow },
                active = { background = _primaryActiveTex, textColor = TextOnYellow },
                border = boxBorder,
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(10, 10, 4, 4),
                margin = new RectOffset(2, 2, 1, 1)
            };

            DangerButton = new GUIStyle
            {
                normal = { background = _dangerNormalTex, textColor = DangerText },
                hover = { background = _dangerHoverTex, textColor = Color.white },
                active = { background = _dangerNormalTex, textColor = Color.white },
                border = boxBorder,
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(10, 10, 4, 4),
                margin = new RectOffset(2, 2, 1, 1)
            };

            PresetButton = new GUIStyle(Button)
            {
                fontSize = 11,
                padding = new RectOffset(6, 6, 2, 2)
            };

            PresetActive = new GUIStyle(PrimaryButton)
            {
                fontSize = 11,
                padding = new RectOffset(6, 6, 2, 2)
            };

            CloseButton = new GUIStyle(Button)
            {
                fontSize = 12,
                padding = new RectOffset(0, 0, 0, 0)
            };

            TabInactive = new GUIStyle
            {
                normal = { background = _btnNormalTex, textColor = TextMuted },
                hover = { background = _btnHoverTex, textColor = YellowBright },
                active = { background = _btnActiveTex, textColor = TextOnYellow },
                border = boxBorder,
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(8, 8, 5, 5),
                margin = new RectOffset(2, 2, 0, 0)
            };

            TabActive = new GUIStyle
            {
                normal = { background = _primaryNormalTex, textColor = TextOnYellow },
                hover = { background = _primaryHoverTex, textColor = TextOnYellow },
                active = { background = _primaryActiveTex, textColor = TextOnYellow },
                border = boxBorder,
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(8, 8, 5, 5),
                margin = new RectOffset(2, 2, 0, 0)
            };

            PillOn = new GUIStyle
            {
                normal = { background = _pillOnTex, textColor = TextOnYellow },
                border = boxBorder,
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 2, 2)
            };

            PillOff = new GUIStyle
            {
                normal = { background = _pillOffTex, textColor = TextMuted },
                border = boxBorder,
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 2, 2)
            };

            KeyBadge = new GUIStyle
            {
                normal = { background = _badgeDarkTex, textColor = Yellow },
                border = boxBorder,
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 2, 2)
            };

            VersionBadge = new GUIStyle
            {
                normal = { background = _pillOffTex, textColor = Yellow },
                border = boxBorder,
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(5, 5, 2, 2)
            };

            CountBadge = new GUIStyle
            {
                normal = { background = _badgeDarkTex, textColor = YellowBright },
                border = boxBorder,
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 2, 2)
            };

            Row = new GUIStyle
            {
                normal = { background = _rowNormalTex, textColor = TextPrimary },
                padding = new RectOffset(8, 6, 4, 4),
                margin = new RectOffset(0, 0, 1, 1)
            };

            RowAlternate = new GUIStyle(Row)
            {
                normal = { background = _rowAltTex, textColor = TextPrimary }
            };

            TextField = new GUIStyle(GUI.skin.textField)
            {
                normal = { background = _inputNormalTex, textColor = TextPrimary },
                hover = { background = _inputFocusTex, textColor = TextPrimary },
                focused = { background = _inputFocusTex, textColor = YellowBright },
                border = boxBorder,
                fontSize = 12,
                padding = new RectOffset(8, 8, 5, 5),
                alignment = TextAnchor.MiddleLeft
            };

            SliderTrack = new GUIStyle
            {
                normal = { background = _sliderTrackTex },
                border = boxBorder,
                fixedHeight = 8f,
                margin = new RectOffset(2, 2, 7, 7)
            };

            SliderThumb = new GUIStyle
            {
                normal = { background = _sliderThumbTex },
                hover = { background = _sliderThumbHoverTex },
                active = { background = _sliderThumbHoverTex },
                border = boxBorder,
                fixedWidth = 14f,
                fixedHeight = 16f,
                margin = new RectOffset(0, 0, -4, 0)
            };

            Scrollbar = new GUIStyle
            {
                normal = { background = _scrollTrackTex },
                fixedWidth = 10f
            };

            ScrollbarThumb = new GUIStyle
            {
                normal = { background = _scrollThumbTex },
                hover = { background = _scrollThumbHoverTex },
                active = { background = _scrollThumbHoverTex },
                border = boxBorder,
                fixedWidth = 10f
            };

            OverlayTitle = new GUIStyle
            {
                normal = { textColor = Yellow },
                fontSize = 11,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };

            OverlayHint = new GUIStyle
            {
                normal = { textColor = TextMuted },
                fontSize = 10,
                alignment = TextAnchor.MiddleRight
            };

            OverlayTag = new GUIStyle
            {
                normal = { background = _badgeDarkTex, textColor = YellowBright },
                border = boxBorder,
                fontSize = 10,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(6, 6, 2, 2),
                margin = new RectOffset(0, 0, 1, 1)
            };

            ToastText = new GUIStyle
            {
                normal = { textColor = YellowBright },
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleLeft
            };

            FooterHint = new GUIStyle
            {
                normal = { textColor = TextMuted },
                fontSize = 10,
                alignment = TextAnchor.MiddleLeft
            };
        }

        private static void UpdateOpacity(float opacity)
        {
            PaintBordered(_winBgTex, new Color(Obsidian.r, Obsidian.g, Obsidian.b, opacity), YellowDeep, 1);
            PaintSolid(_headerBgTex, new Color(HeaderBg.r, HeaderBg.g, HeaderBg.b, Mathf.Min(1f, opacity + 0.03f)));
            PaintLeftAccentCard(_overlayTex, new Color(Obsidian.r, Obsidian.g, Obsidian.b, Mathf.Clamp(opacity, 0.80f, 0.96f)), Border, Yellow, 3);
        }

        /// <summary>Tüm prosedürel dokuları temizler (mod kapanışında çağrılır).</summary>
        public static void Dispose()
        {
            for (int i = 0; i < _textures.Count; i++)
            {
                if (_textures[i] != null)
                    UnityEngine.Object.Destroy(_textures[i]);
            }
            _textures.Clear();
            _initialized = false;
            _lastOpacity = -1f;
            Window = null;
        }

        // ---- Doku üreticileri ----

        private static Texture2D Register(Texture2D tex)
        {
            tex.hideFlags = HideFlags.HideAndDontSave;
            tex.filterMode = FilterMode.Point;
            _textures.Add(tex);
            return tex;
        }

        private static Texture2D MakeSolid(Color c)
        {
            var tex = Register(new Texture2D(1, 1, TextureFormat.RGBA32, false));
            PaintSolid(tex, c);
            return tex;
        }

        private static void PaintSolid(Texture2D tex, Color c)
        {
            if (tex == null) return;
            tex.SetPixel(0, 0, c);
            tex.Apply();
        }

        private static Texture2D MakeBordered(Color fill, Color border, int thickness)
        {
            const int size = 8;
            var tex = Register(new Texture2D(size, size, TextureFormat.RGBA32, false));
            PaintBordered(tex, fill, border, thickness);
            return tex;
        }

        private static void PaintBordered(Texture2D tex, Color fill, Color border, int thickness)
        {
            if (tex == null) return;
            int w = tex.width;
            int h = tex.height;
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool isBorder = x < thickness || x >= w - thickness || y < thickness || y >= h - thickness;
                    pixels[y * w + x] = isBorder ? border : fill;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
        }

        private static Texture2D MakeLeftAccentCard(Color fill, Color border, Color leftAccent, int accentWidth)
        {
            const int size = 10;
            var tex = Register(new Texture2D(size, size, TextureFormat.RGBA32, false));
            PaintLeftAccentCard(tex, fill, border, leftAccent, accentWidth);
            return tex;
        }

        private static void PaintLeftAccentCard(Texture2D tex, Color fill, Color border, Color leftAccent, int accentWidth)
        {
            if (tex == null) return;
            int w = tex.width;
            int h = tex.height;
            var pixels = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c;
                    if (x < accentWidth)
                        c = leftAccent;
                    else if (x == w - 1 || y == 0 || y == h - 1)
                        c = border;
                    else
                        c = fill;
                    pixels[y * w + x] = c;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
        }

        private static Texture2D MakeHazardStripe(Color yellow, Color black, int tileSize)
        {
            var tex = Register(new Texture2D(tileSize, tileSize, TextureFormat.RGBA32, false));
            tex.wrapMode = TextureWrapMode.Repeat;
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color[tileSize * tileSize];
            int half = tileSize / 2;
            for (int y = 0; y < tileSize; y++)
            {
                for (int x = 0; x < tileSize; x++)
                {
                    bool isYellow = ((x + y) % tileSize) < half;
                    pixels[y * tileSize + x] = isYellow ? yellow : black;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }
    }
}
