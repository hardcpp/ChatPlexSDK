using System;
using System.Reflection;
using CP_SDK.Animation;
using CP_SDK.UI.Components;
using CP_SDK.UI.DefaultFactories;
using CP_SDK.UI.FactoryInterfaces;
using CP_SDK.Unity;
using CP_SDK.Unity.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Resources = CP_SDK.Misc.Resources;

namespace CP_SDK.UI
{
    /// <summary>
    /// UI system main class
    /// </summary>
    public static class UISystem
    {
        private static EnhancedImage m_LoadingAnimation;

        private static Sprite m_UIButtonSprite;
        private static Sprite m_UIColorPickerFBGSprite;
        private static Sprite m_UIColorPickerHBGSprite;
        private static Sprite m_UIColorPickerSBGSprite;
        private static Sprite m_UIColorPickerVBGSprite;
        private static Sprite m_UIDownArrowSprite;
        private static Sprite m_UIIconGear;
        private static Sprite m_UIIconLocked;
        private static Sprite m_UIIconUnlocked;
        private static Sprite m_UIRectBGSprite;
        private static Sprite m_UIRoundBGSprite;
        private static Sprite m_UIRoundRectLeftBGSprite;
        private static Sprite m_UIRoundRectRightBGSprite;
        private static Sprite m_UIRoundSmoothFrameSprite;
        private static Sprite m_UISliderBGSprite;
        private static Sprite m_UISliderHandleSprite;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static IColorInput             ColorInputFactory      = new DefaultColorInput();
        public static IFLayoutFactory         FLayoutFactory         = new DefaultFLayoutFactory();
        public static IFloatingPanelFactory   FloatingPanelFactory   = new DefaultFloatingPanelFactory();
        public static IDropdownFactory        DropdownFactory        = new DefaultDropdownFactory();
        public static IGLayoutFactory         GLayoutFactory         = new DefaultGLayoutFactory();
        public static IHLayoutFactory         HLayoutFactory         = new DefaultHLayoutFactory();
        public static IIconButtonFactory      IconButtonFactory      = new DefaultIconButtonFactory();
        public static IImageFactory           ImageFactory           = new DefaultImageFactory();
        public static IPrimaryButtonFactory   PrimaryButtonFactory   = new DefaultPrimaryButtonFactory();
        public static ISecondaryButtonFactory SecondaryButtonFactory = new DefaultSecondaryButtonFactory();
        public static ISliderFactory          SliderFactory          = new DefaultSliderFactory();
        public static ITabControlFactory      TabControl             = new DefaultTabControlFactory();
        public static ITextFactory            TextFactory            = new DefaultTextFactory();
        public static ITextInputFactory       TextInputFactory       = new DefaultTextInputFactory();

        public static ITextSegmentedControlFactory TextSegmentedControlFactory =
            new DefaultTextSegmentedControlFactory();

        public static IToggleFactory      ToggleFactory      = new DefaultToggleFactory();
        public static IVLayoutFactory     VLayoutFactory     = new DefaultVLayoutFactory();
        public static IVScrollViewFactory VScrollViewFactory = new DefaultVScrollViewFactory();
        public static IVVListFactory      VVListFactory      = new DefaultVVListFactory();

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static int   UILayer   = 5;
        public static float FontScale = 0.875f;

        public static Color DefaultBGColor       = ColorU.WithAlpha("#000000", 0.5000f);
        public static Color NavigationBarBGColor = ColorU.WithAlpha("#727272", 0.6500f);
        public static Color PrimaryColor         = ColorU.WithAlpha("#258CFF", 1.0000f);
        public static Color SecondaryColor       = ColorU.WithAlpha("#858587", 1.0000f);
        public static Color TitleBlockBGColor    = ColorU.WithAlpha("#727272", 0.5000f);
        public static Color ModalBGColor         = ColorU.WithAlpha("#202021", 0.9750f);
        public static Color ListBGColor          = ColorU.WithAlpha("#000000", 0.7500f);
        public static Color KeyboardTextBGColor  = ColorU.WithAlpha("#7F7F7F", 0.5000f);
        public static Color TooltipBGColor       = ColorU.WithAlpha("#3A3A3B", 0.9875f);

        public static Color TextColor         = Color.white;
        public static Color TextColorDisabled = Color.white * 0.75f;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static Type Override_UnityComponent_Image           = typeof(Image);
        public static Type Override_UnityComponent_TextMeshProUGUI = typeof(TextMeshProUGUI);

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static Func<TMP_FontAsset>   Override_GetUIFont               = () => FontManager.GetMainFont();
        public static Func<Material>        Override_GetUIFontSharedMaterial = () => null;
        public static Func<Material>        Override_GetUIMaterial           = () => null;
        public static Action<MonoBehaviour> Override_OnClick                 = x => { };

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static Action<IScreen> OnScreenCreated = null;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        internal static void Init()
        {
            byte[] l_Bytes = Resources.FromRelPath(Assembly.GetExecutingAssembly(),
                                                   "CP_SDK._Resources.ChatPlexLogoLoading.webp");
            EnhancedImage.FromRawAnimated(
                "CP_SDK._Resources.ChatPlexLogoLoading.webp",
                EAnimationType.WEBP,
                l_Bytes,
                x => { m_LoadingAnimation = x; }
            );

            if (CPConfig.Instance.EventSpecials && DateTime.Now.Month == 10)
            {
                DefaultBGColor       = ColorU.WithAlpha("#15003d", 0.5000f); // Ok
                NavigationBarBGColor = ColorU.WithAlpha("#9F79F2", 0.6500f); // Ok
                PrimaryColor         = ColorU.WithAlpha("#F24F13", 1.0000f); // Ok
                SecondaryColor       = ColorU.WithAlpha("#F27F1B", 1.0000f); // Ok
                TitleBlockBGColor    = NavigationBarBGColor;
                ModalBGColor         = ColorU.WithAlpha("#15003d", 0.9750f); // Ok
                ListBGColor          = ColorU.WithAlpha("#15003d", 0.7500f);
                KeyboardTextBGColor  = ColorU.WithAlpha("#7F7F7F", 0.5000f);
                TooltipBGColor       = ColorU.WithAlpha("#300089", 0.9875f);

                TextColor         = ColorU.WithAlpha("#FFFFFF", 1.0000f); // Ok
                TextColorDisabled = TextColor * 0.75f;
            }

            ScreenSystem.Create();
            ModMenu.Create();
        }

        internal static void Destroy()
        {
            ModMenu.Destroy();
            ScreenSystem.Destroy();

            FlowCoordinators.MainFlowCoordinator.Destroy();
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static EnhancedImage GetLoadingAnimation() => m_LoadingAnimation;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static Func<Sprite> GetUIButtonSprite =
            () => GetXSprite(ref m_UIButtonSprite, "UIButton", new Vector4(10, 10, 10, 10));

        public static Func<Sprite> GetUIColorPickerFBGSprite =
            () => GetXSprite(ref m_UIColorPickerFBGSprite, "UIColorPickerFBG", Vector4.zero);

        public static Func<Sprite> GetUIColorPickerHBGSprite =
            () => GetXSprite(ref m_UIColorPickerHBGSprite, "UIColorPickerHBG", Vector4.zero);

        public static Func<Sprite> GetUIColorPickerSBGSprite =
            () => GetXSprite(ref m_UIColorPickerSBGSprite, "UIColorPickerSBG", Vector4.zero);

        public static Func<Sprite> GetUIColorPickerVBGSprite =
            () => GetXSprite(ref m_UIColorPickerVBGSprite, "UIColorPickerVBG", Vector4.zero);

        public static Func<Sprite> GetUIDownArrowSprite =
            () => GetXSprite(ref m_UIDownArrowSprite, "UIDownArrow", Vector4.zero);

        public static Func<Sprite> GetUIIconGearSprite = () => GetXSprite(ref m_UIIconGear, "UIIconGear", Vector4.zero);

        public static Func<Sprite> GetUIIconLockedSprite =
            () => GetXSprite(ref m_UIIconLocked, "UIIconLocked", Vector4.zero);

        public static Func<Sprite> GetUIIconUnlockedSprite =
            () => GetXSprite(ref m_UIIconUnlocked, "UIIconUnlocked", Vector4.zero);

        public static Func<Sprite> GetUIRectBGSprite =
            () => GetXSprite(ref m_UIRectBGSprite, "UIRectBG", new Vector4(15, 15, 15, 15));

        public static Func<Sprite> GetUIRoundBGSprite =
            () => GetXSprite(ref m_UIRoundBGSprite, "UIRoundBG", new Vector4(15, 15, 15, 15));

        public static Func<Sprite> GetUIRoundRectLeftBGSprite = ()
            => GetXSprite(ref m_UIRoundRectLeftBGSprite, "UIRoundRectLeftBG", new Vector4(15, 15, 15, 15));

        public static Func<Sprite> GetUIRoundRectRightBGSprite = ()
            => GetXSprite(ref m_UIRoundRectRightBGSprite, "UIRoundRectRightBG", new Vector4(15, 15, 15, 15));

        public static Func<Sprite> GetUIRoundSmoothFrameSprite = ()
            => GetXSprite(ref m_UIRoundSmoothFrameSprite, "UIRoundSmoothFrame", new Vector4(15, 15, 15, 15));

        public static Func<Sprite> GetUISliderBGSprite =
            () => GetXSprite(ref m_UISliderBGSprite, "UISliderBG", new Vector4(15, 15, 15, 15));

        public static Func<Sprite> GetUISliderHandleSprite =
            () => GetXSprite(ref m_UISliderHandleSprite, "UISliderHandle", Vector4.zero);

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static t_ViewController CreateViewController<t_ViewController>()
            where t_ViewController : ViewController<t_ViewController>
        {
            if (ViewController<t_ViewController>.Instance)
                return ViewController<t_ViewController>.Instance;

            var l_GameObject =
                new GameObject(typeof(t_ViewController).Name, typeof(RectTransform), typeof(CanvasGroup));
            GameObject.DontDestroyOnLoad(l_GameObject);

            var l_ViewController = l_GameObject.AddComponent<t_ViewController>();
            l_ViewController.RTransform.anchorMin        = Vector2.zero;
            l_ViewController.RTransform.anchorMax        = Vector2.one;
            l_ViewController.RTransform.sizeDelta        = Vector2.zero;
            l_ViewController.RTransform.anchoredPosition = Vector2.zero;
            l_ViewController.gameObject.SetActive(false);

            return l_ViewController;
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static void DestroyUI<t_ViewController>(ref t_ViewController p_ViewController)
            where t_ViewController : ViewController<t_ViewController>
        {
            if (p_ViewController)
            {
                GameObject.Destroy(p_ViewController.gameObject);
                p_ViewController = null;
            }
        }

        public static void DestroyUI(ref CFloatingPanel p_Panel)
        {
            if (p_Panel)
            {
                GameObject.DestroyImmediate(p_Panel.gameObject);
                p_Panel = null;
            }
        }

        public static void DestroyUI<t_ViewController>(
            ref CFloatingPanel   p_Panel,
            ref t_ViewController p_ViewController)
            where t_ViewController : ViewController<t_ViewController>
        {
            if (p_Panel)
            {
                GameObject.DestroyImmediate(p_Panel.gameObject);
                p_Panel = null;
            }

            if (p_ViewController)
            {
                GameObject.Destroy(p_ViewController.gameObject);
                p_ViewController = null;
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        private static Sprite GetXSprite(ref Sprite p_Sprite, string p_File, Vector4 p_Borders)
        {
            if (p_Sprite)
                return p_Sprite;

            byte[] l_Bytes =
                Resources.FromRelPath(Assembly.GetExecutingAssembly(), "CP_SDK._Resources." + p_File + ".png");
            Texture2D l_Texture = Texture2DU.CreateFromRaw(l_Bytes);
            l_Texture.filterMode = FilterMode.Trilinear;

            p_Sprite = SpriteU.CreateFromTexture(l_Texture, 100.0f, new Vector2(0.5f, 0.5f), 0, SpriteMeshType.FullRect,
                                                 p_Borders);

            return p_Sprite;
        }
    }
}
