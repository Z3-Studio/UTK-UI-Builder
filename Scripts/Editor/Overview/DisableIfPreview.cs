using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="DisableIfAttributeDrawer"/>
    /// </summary>
    public class DisableIfPreview
    {
        public enum Mode { A, B }

        public bool disable;
        [DisableIf(nameof(disable))]
        public string disabledByBool;

        public Mode mode;
        [DisableIf(nameof(mode), Mode.B)]
        public string disabledByEnum;

        public GameObject reference;
        [DisableIf(nameof(reference))]
        public string disabledByReference;
    }
}
