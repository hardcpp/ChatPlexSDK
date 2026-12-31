using System;
using System.IO;
using System.Linq;
using System.Text;
using CP_SDK.Chat;
using CP_SDK.OBS;
using CP_SDK.XUI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Service = CP_SDK.OBS.Service;

namespace CP_SDK.UI.Views
{
    /// <summary>
    /// Settings right view
    /// </summary>
    internal sealed class SettingsRightView : ViewController<SettingsRightView>
    {
        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        private readonly bool      m_PreventChanges = false;
        private          XUIToggle m_EmotesTab_7TVEnabled;

        private XUIToggle m_EmotesTab_BBTVEnabled;
        private XUIToggle m_EmotesTab_EmojisEnabled;
        private XUIToggle m_EmotesTab_FFZEnabled;
        private XUIToggle m_EmotesTab_ParseTemporaryChannels;

        private XUIToggle m_MiscTab_EventSpecialsEnabled;

        private XUIToggle     m_OBSTab_Enabled;
        private XUITextInput  m_OBSTab_Password;
        private XUITextInput  m_OBSTab_Server;
        private XUIText       m_OBSTab_Status;
        private XUITabControl m_TabControl;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On frame
        /// </summary>
        private void Update()
        {
            if (m_TabControl.Element.GetActiveTab() == 0)
            {
                Service.EStatus l_Status = Service.Status;
                string          l_Text   = "Status: ";

                switch (l_Status)
                {
                    case Service.EStatus.Disconnected:
                    case Service.EStatus.Connecting:
                        l_Text += "<color=blue>";
                        break;

                    case Service.EStatus.Authing:
                        l_Text += "<color=yellow>";
                        break;

                    case Service.EStatus.Connected:
                        l_Text += "<color=green>";
                        break;

                    case Service.EStatus.AuthRejected:
                        l_Text += "<color=red>";
                        break;
                }

                l_Text += l_Status;

                if (m_OBSTab_Status.Element.TMProUGUI.text != l_Text)
                    m_OBSTab_Status.SetText(l_Text);
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On view creation
        /// </summary>
        protected override void OnViewCreation()
        {
            Templates.FullRectLayout(
                    Templates.TitleBar("Other settings"),
                    XUITabControl.Make(
                            ("OBS", BuildOBSTab()),
                            ("Emotes", BuildEmotesTab()),
                            ("Tools", BuildToolsTab()),
                            ("Misc", BuildMiscTab())
                        )
                        .Bind(ref m_TabControl)
                )
                .SetBackground(true, null, true)
                .BuildUI(transform);

            OnValueChanged();
        }

        /// <summary>
        /// On view deactivation
        /// </summary>
        protected override void OnViewDeactivation()
        {
            CPConfig.Instance.Save();
            ChatPlexServiceConfig.Instance.Save();
            ChatModSettings.Instance.Save();
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Build OBS tab
        /// </summary>
        /// <returns></returns>
        private XUIVLayout BuildOBSTab()
        {
            OBSModSettings l_OBSConfig = OBSModSettings.Instance;
            return XUIVLayout.Make(
                XUIText.Make("Status: X")
                    .SetAlign(TextAlignmentOptions.CaplineGeoAligned)
                    .SetColor(Color.yellow)
                    .Bind(ref m_OBSTab_Status),
                XUIHLayout.Make(
                    XUIVLayout.Make(
                            XUIText.Make("Enabled"),
                            XUIText.Make("Server"),
                            XUIText.Make("Password")
                        )
                        .ForEachDirect<XUIText>(x => x.SetAlign(TextAlignmentOptions.CaplineLeft)),
                    XUIVLayout.Make(
                            XUIToggle.Make()
                                .SetValue(l_OBSConfig.Enabled)
                                .Bind(ref m_OBSTab_Enabled),
                            XUITextInput.Make("Server address")
                                .SetValue(l_OBSConfig.Server)
                                .Bind(ref m_OBSTab_Server),
                            XUITextInput.Make("Password")
                                .SetIsPassword(true)
                                .SetValue(l_OBSConfig.Password)
                                .Bind(ref m_OBSTab_Password)
                        )
                        .ForEachDirect<XUIToggle>(x => x.OnValueChanged(_ => OnValueChanged()))
                        .ForEachDirect<XUITextInput>(x => x.OnValueChanged(_ => OnValueChanged()))
                ),
                XUIVSpacer.Make(10f),
                XUIPrimaryButton.Make("Apply", OnOBSTabApplyButton)
                    .SetWidth(60f)
                    .SetHeight(8f)
            );
        }

        /// <summary>
        /// Build emotes tab
        /// </summary>
        /// <returns></returns>
        private XUIVLayout BuildEmotesTab()
        {
            ChatModSettings._Emotes l_EmotesConfig = ChatModSettings.Instance.Emotes;

            return XUIVLayout.Make(
                XUIHLayout.Make(
                    XUIVLayout.Make(
                            XUIText.Make("Parse BBTV Emotes"),
                            XUIText.Make("Parse FFZ Emotes"),
                            XUIText.Make("Parse 7TV Emotes"),
                            XUIText.Make("Parse Emojis Emotes"),
                            XUIText.Make("Parse emotes from temporary channels")
                        )
                        .OnReady(x => x.HOrVLayoutGroup.childForceExpandWidth = true)
                        .ForEachDirect<XUIText>(x => x.SetAlign(TextAlignmentOptions.CaplineLeft)),
                    XUIVLayout.Make(
                            XUIToggle.Make()
                                .SetValue(l_EmotesConfig.ParseBTTVEmotes)
                                .Bind(ref m_EmotesTab_BBTVEnabled),
                            XUIToggle.Make()
                                .SetValue(l_EmotesConfig.ParseFFZEmotes)
                                .Bind(ref m_EmotesTab_FFZEnabled),
                            XUIToggle.Make()
                                .SetValue(l_EmotesConfig.Parse7TVEmotes)
                                .Bind(ref m_EmotesTab_7TVEnabled),
                            XUIToggle.Make()
                                .SetValue(l_EmotesConfig.ParseEmojis)
                                .Bind(ref m_EmotesTab_EmojisEnabled),
                            XUIToggle.Make()
                                .SetValue(l_EmotesConfig.ParseTemporaryChannels)
                                .Bind(ref m_EmotesTab_ParseTemporaryChannels)
                        )
                        .ForEachDirect<XUIToggle>(x => x.OnValueChanged(_ => OnValueChanged()))
                ),
                XUIVSpacer.Make(5f),
                XUIPrimaryButton.Make("Apply / Recache emotes", OnEmotesTabApplyButton)
                    .SetWidth(60f)
                    .SetHeight(8f)
            );
        }

        /// <summary>
        /// Build tools tab
        /// </summary>
        /// <returns></returns>
        private XUIVLayout BuildToolsTab()
        {
            return XUIVLayout.Make(
                XUIVLayout.Make(
                        XUIPrimaryButton.Make("Export LIV to camera2", OnLIVToCamera2Button)
                    )
                    .SetWidth(60f)
                    .SetPadding(0)
                    .ForEachDirect<XUIPrimaryButton>(y =>
                    {
                        y.SetHeight(8f);
                        y.OnReady(x => x.CSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained);
                    })
                    .ForEachDirect<XUISecondaryButton>(y =>
                    {
                        y.SetHeight(8f);
                        y.OnReady(x => x.CSizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained);
                    }),
                XUIVSpacer.Make(50f)
            );
        }

        /// <summary>
        /// Build misc tab
        /// </summary>
        /// <returns></returns>
        private XUIVLayout BuildMiscTab()
        {
            CPConfig l_CPConfig = CPConfig.Instance;

            return XUIVLayout.Make(
                XUIHLayout.Make(
                    XUIVLayout.Make(
                            XUIText.Make("Event specials (Require game restart)")
                        )
                        .OnReady(x => x.HOrVLayoutGroup.childForceExpandWidth = true)
                        .ForEachDirect<XUIText>(x => x.SetAlign(TextAlignmentOptions.CaplineLeft)),
                    XUIVLayout.Make(
                            XUIToggle.Make()
                                .SetValue(l_CPConfig.EventSpecials)
                                .Bind(ref m_MiscTab_EventSpecialsEnabled)
                        )
                        .ForEachDirect<XUIToggle>(x => x.OnValueChanged(_ => OnValueChanged()))
                )
            );
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On setting changed
        /// </summary>
        private void OnValueChanged()
        {
            if (m_PreventChanges)
                return;

            OBSModSettings l_OBSConfig = OBSModSettings.Instance;
            l_OBSConfig.Enabled  = m_OBSTab_Enabled.Element.GetValue();
            l_OBSConfig.Server   = m_OBSTab_Server.Element.GetValue();
            l_OBSConfig.Password = m_OBSTab_Password.Element.GetValue();

            m_OBSTab_Server.SetInteractable(l_OBSConfig.Enabled);
            m_OBSTab_Password.SetInteractable(l_OBSConfig.Enabled);

            ChatModSettings._Emotes l_EmotesConfig = ChatModSettings.Instance.Emotes;
            l_EmotesConfig.ParseBTTVEmotes        = m_EmotesTab_BBTVEnabled.Element.GetValue();
            l_EmotesConfig.ParseFFZEmotes         = m_EmotesTab_FFZEnabled.Element.GetValue();
            l_EmotesConfig.Parse7TVEmotes         = m_EmotesTab_7TVEnabled.Element.GetValue();
            l_EmotesConfig.ParseEmojis            = m_EmotesTab_EmojisEnabled.Element.GetValue();
            l_EmotesConfig.ParseTemporaryChannels = m_EmotesTab_ParseTemporaryChannels.Element.GetValue();

            CPConfig l_CPConfig = CPConfig.Instance;
            l_CPConfig.EventSpecials = m_MiscTab_EventSpecialsEnabled.Element.GetValue();
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On apply setting button
        /// </summary>
        private void OnOBSTabApplyButton()
            => Service.ApplyConf();

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On apply setting button
        /// </summary>
        private void OnEmotesTabApplyButton()
        {
            Chat.Service.RecacheEmotes();
            ShowMessageModal("OK!");
        }
        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On LIV to camera2 button
        /// </summary>
        private void OnLIVToCamera2Button()
        {
            Camera l_LIVCamera = Resources.FindObjectsOfTypeAll<Camera>().FirstOrDefault(x => x.name == "LIV Camera");
            if (!l_LIVCamera)
            {
                ShowMessageModal("LIV not found!");
                return;
            }

            string l_Profile = @"
{
  ""type"": ""Positionable"",
  ""worldCamVisibility"": ""HiddenWhilePlaying"",
  ""previewScreenSize"": 1.0,
  ""FOV"": $$FOV$$,
  ""layer"": -998,
  ""renderScale"": 1,
  ""farZ"": 1000.0,
  ""targetPos"": {
    ""x"": $$POSX$$,
    ""y"": $$POSY$$,
    ""z"": $$POSZ$$
  },
  ""targetRot"": {
    ""x"": $$ROTX$$,
    ""y"": $$ROTY$$,
    ""z"": $$ROTZ$$
  }
}";
            l_Profile = l_Profile.Replace("$$FOV$$",  l_LIVCamera.fieldOfView.ToString().Replace(',', '.'));
            l_Profile = l_Profile.Replace("$$POSX$$", l_LIVCamera.transform.position.x.ToString().Replace(',', '.'));
            l_Profile = l_Profile.Replace("$$POSY$$", l_LIVCamera.transform.position.y.ToString().Replace(',', '.'));
            l_Profile = l_Profile.Replace("$$POSZ$$", l_LIVCamera.transform.position.z.ToString().Replace(',', '.'));
            l_Profile = l_Profile.Replace("$$ROTX$$", l_LIVCamera.transform.eulerAngles.x.ToString().Replace(',', '.'));
            l_Profile = l_Profile.Replace("$$ROTY$$", l_LIVCamera.transform.eulerAngles.y.ToString().Replace(',', '.'));
            l_Profile = l_Profile.Replace("$$ROTZ$$", l_LIVCamera.transform.eulerAngles.z.ToString().Replace(',', '.'));

            try
            {
                File.WriteAllText("UserData/Camera2/Cameras/BSP_LIV.json", l_Profile, Encoding.UTF8);
                ShowMessageModal("Camera \"BSP_LIV\" created in camera2!");
            }
            catch (Exception)
            {
                ShowMessageModal("Error!");
            }
        }
    }
}
