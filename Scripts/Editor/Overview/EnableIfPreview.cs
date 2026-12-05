using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="EnableIfAttributeDrawer"/>
    /// </summary>
    public class EnableIfPreview
    {
        public enum Mode { A, B }

        public bool enable = true;
        [EnableIf(nameof(enable))]
        public string enabledByBool;

        public Mode mode;
        [EnableIf(nameof(mode), Mode.B)]
        public string enabledByEnum;

        public GameObject reference;
        [EnableIf(nameof(reference))]
        public string enabledByReference;
    }
}
