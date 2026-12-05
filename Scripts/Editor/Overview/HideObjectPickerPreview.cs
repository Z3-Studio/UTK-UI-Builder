using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="HideObjectPickerAttributeDrawer"/>
    /// </summary>
    public class HideObjectPickerPreview
    {
        [HideObjectPicker]
        public GameObject dragAndDropOnly;
    }
}
