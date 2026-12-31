using System.Reflection;
using CP_SDK.Unity;
using CP_SDK.XUI;
using UnityEngine;
using Resources = CP_SDK.Misc.Resources;

namespace CP_SDK.UI.Views
{
    /// <summary>
    /// Welcome Right View controller
    /// </summary>
    public sealed class MainRightView : ViewController<MainRightView>
    {
        /// <summary>
        /// On view creation
        /// </summary>
        protected override void OnViewCreation()
        {
            byte[] l_Bytes = Resources.FromRelPath(Assembly.GetExecutingAssembly(),
                                                   "CP_SDK._Resources.ChatPlexLogoTransparent.png");
            Sprite l_Sprite = SpriteU.CreateFromRaw(l_Bytes);

            Templates.FullRectLayout(
                    Templates.TitleBar("Powered By"),
                    XUIPrimaryButton.Make("")
                        .SetBackgroundSprite(null)
                        .SetIconSprite(l_Sprite)
                        .SetWidth(52)
                        .SetHeight(52)
                )
                .SetBackground(true, null, true)
                .BuildUI(transform);
        }
    }
}
