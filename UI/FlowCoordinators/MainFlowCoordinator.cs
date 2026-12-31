using CP_SDK.UI.Views;

namespace CP_SDK.UI.FlowCoordinators
{
    /// <summary>
    /// UI flow coordinator
    /// </summary>
    public sealed class MainFlowCoordinator : FlowCoordinator<MainFlowCoordinator>
    {
        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        private static string m_TitleOverride;

        private MainLeftView  m_MainLeftView;
        private MainMainView  m_MainMainView;
        private MainRightView m_MainRightView;

        private SettingsLeftView  m_SettingsLeftView;
        private SettingsMainView  m_SettingsMainView;
        private SettingsRightView m_SettingsRightView;

        public override string Title
            => $"{(!string.IsNullOrEmpty(m_TitleOverride) ? m_TitleOverride : ChatPlexSDK.ProductName)} V{ChatPlexSDK.ProductVersion}";

        /// <summary>
        /// Stop
        /// </summary>
        private void OnDestroy()
        {
            UISystem.DestroyUI(ref m_SettingsRightView);
            UISystem.DestroyUI(ref m_SettingsMainView);
            UISystem.DestroyUI(ref m_SettingsLeftView);

            UISystem.DestroyUI(ref m_MainRightView);
            UISystem.DestroyUI(ref m_MainMainView);
            UISystem.DestroyUI(ref m_MainLeftView);
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Override the title
        /// </summary>
        /// <param name="p_Override">New override</param>
        internal static void OverrideTitle(string p_Override) => m_TitleOverride = p_Override;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Init
        /// </summary>
        public override void Init()
        {
            m_MainLeftView  = UISystem.CreateViewController<MainLeftView>();
            m_MainMainView  = UISystem.CreateViewController<MainMainView>();
            m_MainRightView = UISystem.CreateViewController<MainRightView>();

            m_SettingsLeftView  = UISystem.CreateViewController<SettingsLeftView>();
            m_SettingsMainView  = UISystem.CreateViewController<SettingsMainView>();
            m_SettingsRightView = UISystem.CreateViewController<SettingsRightView>();
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Get initial views controller
        /// </summary>
        /// <returns>(Middle, Left, Right)</returns>
        protected override (IViewController, IViewController, IViewController) GetInitialViewsController()
            => (m_MainMainView, m_MainLeftView, m_MainRightView);

        /// <summary>
        /// On back button pressed
        /// </summary>
        /// <param name="p_MainViewController">Current main view controller</param>
        /// <returns>True if the event is catched, false if we should dismiss the flow coordinator</returns>
        public override bool OnBackButtonPressed(IViewController p_MainViewController)
        {
            if (p_MainViewController != m_MainMainView)
            {
                SwitchToMainView();
                return true;
            }

            return false;
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Switch to main view
        /// </summary>
        public void SwitchToMainView()
            => ChangeViewControllers(m_MainMainView, m_MainLeftView, m_MainRightView);

        /// <summary>
        /// Switch to settings view
        /// </summary>
        public void SwitchToSettingsView()
            => ChangeViewControllers(m_SettingsMainView, m_SettingsLeftView, m_SettingsRightView);
    }
}
