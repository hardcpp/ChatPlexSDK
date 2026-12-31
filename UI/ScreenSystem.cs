using System;
using CP_SDK.UI.Components;
using CP_SDK.UI.Views;
using UnityEngine;

namespace CP_SDK.UI
{
    /// <summary>
    /// Screen system
    /// </summary>
    public class ScreenSystem : MonoBehaviour
    {
        private CFloatingPanel m_LeftScreen;
        private CFloatingPanel m_MainScreen;
        private CFloatingPanel m_RightScreen;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        private TopNavigationView m_TopNavigationViewController;
        private CFloatingPanel    m_TopScreen;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public static ScreenSystem Instance { get; private set; }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public IFlowCoordinator CurrentFlowCoordinator { get; private set; }

        public Transform ScreenContainer { get; private set; }

        public CFloatingPanel LeftScreen  => m_LeftScreen;
        public CFloatingPanel TopScreen   => m_TopScreen;
        public CFloatingPanel MainScreen  => m_MainScreen;
        public CFloatingPanel RightScreen => m_RightScreen;

        public static event Action OnCreated;
        public static event Action OnPresent;
        public static event Action OnDismiss;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Create the screen system
        /// </summary>
        internal static void Create()
        {
            if (Instance)
                return;

            Instance = new GameObject("[CP_SDK.UI.ScreenSystem]", typeof(ScreenSystem)).GetComponent<ScreenSystem>();
            DontDestroyOnLoad(Instance.gameObject);
        }

        /// <summary>
        /// Destroy
        /// </summary>
        internal static void Destroy()
        {
            if (!Instance)
                return;

            UISystem.DestroyUI(ref Instance.m_RightScreen);
            UISystem.DestroyUI(ref Instance.m_MainScreen);
            UISystem.DestroyUI(ref Instance.m_TopScreen, ref Instance.m_TopNavigationViewController);
            UISystem.DestroyUI(ref Instance.m_LeftScreen);

            Destroy(Instance.gameObject);
            Instance = null;
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Present the screen system
        /// </summary>
        public void Present()
        {
            if (!ScreenContainer)
                Init();

            if (gameObject.activeSelf)
                return;

            try
            {
                OnPresent?.Invoke();
            }
            catch (Exception l_Exception)
            {
                ChatPlexSDK.Logger.Error("[CP_SDK.UI][ScreenSystem.Present] Error:");
                ChatPlexSDK.Logger.Error(l_Exception);
            }

            gameObject.SetActive(true);
        }

        /// <summary>
        /// Dismiss the screen system
        /// </summary>
        public void Dismiss()
        {
            if (!gameObject.activeSelf)
                return;

            SetFlowCoordinator(null, false);

            gameObject.SetActive(false);

            try
            {
                OnDismiss?.Invoke();
            }
            catch (Exception l_Exception)
            {
                ChatPlexSDK.Logger.Error("[CP_SDK.UI][ScreenSystem.Dismiss] Error:");
                ChatPlexSDK.Logger.Error(l_Exception);
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Set current flow coordinator
        /// </summary>
        /// <param name="p_FlowCoordinator">New flow coordinator</param>
        /// <param name="p_OnPresent">On present?</param>
        public void SetFlowCoordinator(IFlowCoordinator p_FlowCoordinator, bool p_OnPresent)
        {
            if (CurrentFlowCoordinator)
                CurrentFlowCoordinator.__Deactivate();

            m_LeftScreen.SetViewController(null);
            m_MainScreen.SetViewController(null);
            m_RightScreen.SetViewController(null);

            CurrentFlowCoordinator = p_FlowCoordinator;

            if (CurrentFlowCoordinator && !p_OnPresent)
                CurrentFlowCoordinator.__Activate();

            if (CurrentFlowCoordinator)
                m_TopNavigationViewController.SetTitle(CurrentFlowCoordinator.Title);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Init the screen system
        /// </summary>
        private void Init()
        {
            transform.position   = Vector3.zero;
            transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);

            ScreenContainer = new GameObject("[CP_SDK.UI.ScreenSystem.ScreenContainer]").transform;
            ScreenContainer.SetParent(transform, false);
            ScreenContainer.localPosition = new Vector3(0.00f, 0.85f, 2.90f);

            m_LeftScreen =
                UISystem.FloatingPanelFactory.Create("[CP_SDK.UI.ScreenSystem.ScreenContainer.LeftScreen]",
                                                     ScreenContainer);
            m_LeftScreen.SetTransformDirect(new Vector3(-2.60f, 0.00f, -0.815f), new Vector3(0.00f, -40.00f, 0.00f));
            m_LeftScreen.SetSize(new Vector2(120.0f, 80.0f));
            m_LeftScreen.SetRadius(0.0f);
            m_LeftScreen.SetBackground(false);

            m_TopScreen =
                UISystem.FloatingPanelFactory.Create("[CP_SDK.UI.ScreenSystem.ScreenContainer.TopScreen]",
                                                     ScreenContainer);
            m_TopScreen.SetTransformDirect(new Vector3(0.00f, 0.9f, 0.00f), new Vector3(0.00f, 0.00f, 0.00f));
            m_TopScreen.SetSize(new Vector2(150.0f, 8.0f));
            m_TopScreen.SetRadius(0.0f);
            m_TopScreen.SetBackground(false);

            m_MainScreen =
                UISystem.FloatingPanelFactory.Create("[CP_SDK.UI.ScreenSystem.ScreenContainer.MainScreen]",
                                                     ScreenContainer);
            m_MainScreen.SetTransformDirect(new Vector3(0.00f, 0.00f, 0.00f), new Vector3(0.00f, 0.00f, 0.00f));
            m_MainScreen.SetSize(new Vector2(150.0f, 80.0f));
            m_MainScreen.SetRadius(0.0f);
            m_MainScreen.SetBackground(false);

            m_RightScreen =
                UISystem.FloatingPanelFactory.Create("[CP_SDK.UI.ScreenSystem.ScreenContainer.RightScreen]",
                                                     ScreenContainer);
            m_RightScreen.SetTransformDirect(new Vector3(2.60f, 0.00f, -0.815f), new Vector3(0.00f, 40.00f, 0.00f));
            m_RightScreen.SetSize(new Vector2(120.0f, 80.0f));
            m_RightScreen.SetRadius(0.0f);
            m_RightScreen.SetBackground(false);

            m_TopNavigationViewController              =  UISystem.CreateViewController<TopNavigationView>();
            m_TopNavigationViewController.OnBackButton += TopNavigationViewController_OnBackButton;
            m_TopScreen.SetViewController(m_TopNavigationViewController);

            try
            {
                OnCreated?.Invoke();
            }
            catch (Exception l_Exception)
            {
                ChatPlexSDK.Logger.Error("[CP_SDK.UI][ScreenSystem.Init] Error:");
                ChatPlexSDK.Logger.Error(l_Exception);
            }

            gameObject.SetActive(false);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On back button pressed
        /// </summary>
        private void TopNavigationViewController_OnBackButton()
        {
            if (!CurrentFlowCoordinator
             || !CurrentFlowCoordinator.OnBackButtonPressed(m_MainScreen.CurrentViewController))
                Dismiss();
        }
    }
}
