using CP_SDK.UI.Components;
using CP_SDK.UI.DefaultComponents;
using CP_SDK.UI.FactoryInterfaces;
using UnityEngine;

namespace CP_SDK.UI.DefaultFactories
{
    /// <summary>
    /// Default CDropdown factory
    /// </summary>
    public class DefaultDropdownFactory : IDropdownFactory
    {
        /// <summary>
        /// Create an CDropdown into the parent
        /// </summary>
        /// <param name="p_Name">Name</param>
        /// <param name="p_Parent">Parent transform</param>
        /// <returns></returns>
        public CDropdown Create(string p_Name, Transform p_Parent)
        {
            var l_GameObject = new GameObject(p_Name);
            l_GameObject.transform.SetParent(p_Parent, false);
            l_GameObject.AddComponent(typeof(RectTransform));

            var l_Element = l_GameObject.AddComponent<DefaultCDropdown>();
            l_Element.Init();

            return l_Element;
        }
    }
}
