using System;
using CP_SDK.UI.Components;
using UnityEngine;
using UnityEngine.UI;

namespace CP_SDK.UI.DefaultComponents
{
    /// <summary>
    /// Default CFloatingPanel component
    /// </summary>
    internal class DefaultCFloatingPanel : CFloatingPanel
    {
        protected RectTransform m_RTransform;

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        public override RectTransform        RTransform => m_RTransform;
        private event Action<CFloatingPanel> m_OnReleaseEvent;
        private event Action<CFloatingPanel> m_OnGrabEvent;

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

            m_RTransform               = transform as RectTransform;
            m_RTransform.localPosition = Vector3.zero;
            m_RTransform.localRotation = Quaternion.identity;
            m_RTransform.localScale    = new Vector3(0.02f, 0.02f, 0.02f);

            var l_Canvas = gameObject.AddComponent<Canvas>();
            l_Canvas.additionalShaderChannels =
                AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2;
            l_Canvas.sortingOrder = 3;

            var l_CanvasScaler = gameObject.AddComponent<CanvasScaler>();
            l_CanvasScaler.dynamicPixelsPerUnit   = 3.44f;
            l_CanvasScaler.referencePixelsPerUnit = 10f;

            gameObject.AddComponent<RectMask2D>();

            SetBackground(true);
            SetSize(new Vector2(20f, 20f));

            try
            {
                UISystem.OnScreenCreated?.Invoke(this);
            }
            catch (Exception l_Exception)
            {
                ChatPlexSDK.Logger.Error("[CP_SDK.UI.DefaultComponents][DefaultCFloatingPanel.Init] Error:");
                ChatPlexSDK.Logger.Error(l_Exception);
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// When grabbed
        /// </summary>
        internal void FireOnGrab()
        {
            try
            {
                m_OnGrabEvent?.Invoke(this);
            }
            catch (Exception l_Exception)
            {
                ChatPlexSDK.Logger.Error("[CP_SDK.UI.DefaultComponents][DefaultCFloatingPanel.OnHandleGrab] Error:");
                ChatPlexSDK.Logger.Error(l_Exception);
            }

            m_OnGrabEvent?.Invoke(this);
        }

        /// <summary>
        /// When released
        /// </summary>
        internal void FireOnRelease()
        {
            try
            {
                m_OnReleaseEvent?.Invoke(this);
            }
            catch (Exception l_Exception)
            {
                ChatPlexSDK.Logger.Error(
                    "[CP_SDK.UI.DefaultComponents][DefaultCFloatingPanel.OnHandleReleased] Error:");
                ChatPlexSDK.Logger.Error(l_Exception);
            }
        }

        ////////////////////////////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////

        /// <summary>
        /// On grab event
        /// </summary>
        /// <param name="p_Functor">Functor to add/remove</param>
        /// <param name="p_Add">Should add</param>
        /// <returns></returns>
        public override CFloatingPanel OnGrab(Action<CFloatingPanel> p_Functor, bool p_Add = true)
        {
            if (p_Add) m_OnGrabEvent += p_Functor;
            else m_OnGrabEvent       -= p_Functor;

            return this;
        }

        /// <summary>
        /// On release event
        /// </summary>
        /// <param name="p_Functor">Functor to add/remove</param>
        /// <param name="p_Add">Should add</param>
        /// <returns></returns>
        public override CFloatingPanel OnRelease(Action<CFloatingPanel> p_Functor, bool p_Add = true)
        {
            if (p_Add) m_OnReleaseEvent += p_Functor;
            else m_OnReleaseEvent       -= p_Functor;

            return this;
        }
    }
}
