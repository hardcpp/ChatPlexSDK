using System;
using System.Collections.Generic;
using CP_SDK.UI.Components;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CP_SDK.UI.DefaultComponents
{
    /// <summary>
    /// Default CDropdown component
    /// </summary>
    public class DefaultCDropdown : CDropdown
    {
        private readonly List<string>  m_Options = new List<string>();
        private          Image         m_BG;
        private          Button        m_Button;
        private          CIconButton   m_Icon;
        private          LayoutElement m_LElement;
        private          RectTransform m_RTransform;
        private          int           m_Value = -1;
        private          CText         m_ValueText;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public override RectTransform RTransform => m_RTransform;
        public override LayoutElement LElement   => m_LElement;

        private event Action<int, string> m_OnValueChangeEvent;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On component creation
        /// </summary>
        public virtual void Init()
        {
            if (m_RTransform)
                return;

            gameObject.layer = UISystem.UILayer;

            m_RTransform           = transform as RectTransform;
            m_RTransform.sizeDelta = new Vector2(60f, 5.5f);

            m_LElement                 = gameObject.AddComponent<LayoutElement>();
            m_LElement.minWidth        = 40f;
            m_LElement.minHeight       = 5f;
            m_LElement.preferredHeight = 5f;
            m_LElement.flexibleWidth   = 150f;

            m_BG = new GameObject("BG", UISystem.Override_UnityComponent_Image).GetComponent(
                UISystem.Override_UnityComponent_Image) as Image;
            m_BG.gameObject.layer = UISystem.UILayer;
            m_BG.rectTransform.SetParent(transform, false);
            m_BG.rectTransform.pivot            = new Vector2(0.50f, 0.50f);
            m_BG.rectTransform.anchorMin        = Vector2.zero;
            m_BG.rectTransform.anchorMax        = Vector2.one;
            m_BG.rectTransform.anchoredPosition = Vector2.zero;
            m_BG.rectTransform.sizeDelta        = Vector2.zero;
            m_BG.material                       = UISystem.Override_GetUIMaterial();
            m_BG.color                          = UISystem.PrimaryColor;
            m_BG.type                           = Image.Type.Sliced;
            m_BG.pixelsPerUnitMultiplier        = 1;
            m_BG.sprite                         = UISystem.GetUIRoundBGSprite();

            m_Icon                             = UISystem.IconButtonFactory.Create("Icon", RTransform);
            m_Icon.RTransform.pivot            = new Vector2(1.0f,  0.5f);
            m_Icon.RTransform.anchorMin        = new Vector2(1.0f,  0.5f);
            m_Icon.RTransform.anchorMax        = new Vector2(1.0f,  0.5f);
            m_Icon.RTransform.anchoredPosition = new Vector2(-1.5f, 0.0f);
            m_Icon.RTransform.sizeDelta        = new Vector2(3.0f,  3.0f);
            m_Icon.SetSprite(UISystem.GetUIDownArrowSprite());
            m_Icon.OnClick(Button_OnClick);

            m_ValueText                             = UISystem.TextFactory.Create("Value", RTransform);
            m_ValueText.RTransform.anchorMin        = Vector2.zero;
            m_ValueText.RTransform.anchorMax        = Vector2.one;
            m_ValueText.RTransform.anchoredPosition = new Vector2(-2.5f, 0);
            m_ValueText.RTransform.sizeDelta        = new Vector2(-5f,   0);
            m_ValueText.SetMargins(1, 0, 1, 0);
            m_ValueText.SetOverflowMode(TextOverflowModes.Ellipsis);
            m_ValueText.SetAlign(TextAlignmentOptions.MidlineLeft);

            m_Button               = gameObject.AddComponent<Button>();
            m_Button.targetGraphic = m_BG;
            m_Button.transition    = Selectable.Transition.ColorTint;
            m_Button.onClick.RemoveAllListeners();
            m_Button.onClick.AddListener(Button_OnClick);

            ColorBlock l_Colors = m_Button.colors;
            l_Colors.normalColor      = new Color32(255, 255, 255, 127);
            l_Colors.highlightedColor = new Color32(255, 255, 255, 255);
            l_Colors.pressedColor     = new Color32(200, 200, 200, 255);
            l_Colors.selectedColor    = l_Colors.normalColor;
            l_Colors.disabledColor    = new Color32(255, 255, 255, 48);
            l_Colors.fadeDuration     = 0.05f;
            m_Button.colors           = l_Colors;

            Refresh();
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On value changed event
        /// </summary>
        /// <param name="p_Functor">Functor to add/remove</param>
        /// <param name="p_Add">Should add</param>
        /// <returns></returns>
        public override CDropdown OnValueChanged(Action<int, string> p_Functor, bool p_Add = true)
        {
            if (p_Add) m_OnValueChangeEvent += p_Functor;
            else m_OnValueChangeEvent       -= p_Functor;

            return this;
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Get value
        /// </summary>
        /// <returns></returns>
        public override string GetValue()
        {
            if (m_Value >= 0 && m_Value < m_Options.Count)
                return m_Options[m_Value];
            return "<i>None</i>";
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Set button interactable state
        /// </summary>
        /// <param name="p_Interactable">New state</param>
        /// <returns></returns>
        public override CDropdown SetInteractable(bool p_Interactable)
        {
            m_Button.interactable = p_Interactable;

            m_ValueText.SetColor(p_Interactable ? UISystem.TextColor : UISystem.TextColorDisabled);
            m_Icon.SetInteractable(p_Interactable);

            return this;
        }

        /// <summary>
        /// Set available options
        /// </summary>
        /// <param name="options">New options list</param>
        /// <param name="notifyOnValueChanged">Should notify on value changed?</param>
        /// <returns></returns>
        public override CDropdown SetOptions(List<string> options, bool notifyOnValueChanged = true)
        {
            string l_ValueStr = GetValue();

            m_Options.Clear();
            if (options != null)
                m_Options.AddRange(options);

            int l_NewValue = m_Options.IndexOf(l_ValueStr);
            if (m_Value != l_NewValue)
            {
                m_Value = l_NewValue;

                Refresh();

                if (notifyOnValueChanged)
                    Notify();
            }
            else
                Refresh();

            return this;
        }

        /// <summary>
        /// Set value
        /// </summary>
        /// <param name="p_Value">New value</param>
        /// <param name="p_Notify">Should notify?</param>
        /// <returns></returns>
        public override CDropdown SetValue(string p_Value, bool p_Notify = true)
        {
            m_Value = m_Options.IndexOf(p_Value);
            Refresh();

            if (p_Notify)
                Notify();

            return this;
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// Refresh displayed value
        /// </summary>
        private void Refresh()
        {
            if (m_Value >= 0 && m_Value < m_Options.Count)
                m_ValueText.TMProUGUI.text = m_Options[m_Value];
            else
                m_ValueText.TMProUGUI.text = "<i>None</i>";
        }

        /// <summary>
        /// Notify
        /// </summary>
        private void Notify()
        {
            try
            {
                m_OnValueChangeEvent?.Invoke(
                    m_Value, m_Value >= 0 && m_Value < m_Options.Count ? m_Options[m_Value] : null);
            }
            catch (Exception l_Exception)
            {
                ChatPlexSDK.Logger.Error("[CP_SDK.UI.DefaultComponents][DefaultCDropdown.Notify] Error:");
                ChatPlexSDK.Logger.Error(l_Exception);
            }
        }

        /// <summary>
        /// On button click
        /// </summary>
        private void Button_OnClick()
        {
            UISystem.Override_OnClick?.Invoke(this);

            var l_OwningView = GetComponentInParent<IViewController>();
            if (l_OwningView == null)
                return;

            l_OwningView.ShowDropdownModal(m_Options.Count != 0 ? m_Options : new List<string> { "<i>None</i>" },
                                           GetValue(), x =>
                                           {
                                               int l_NewValue = m_Options.IndexOf(x);
                                               if (l_NewValue != m_Value)
                                               {
                                                   m_Value = l_NewValue;
                                                   Refresh();
                                                   Notify();
                                               }
                                           });
        }
    }
}
