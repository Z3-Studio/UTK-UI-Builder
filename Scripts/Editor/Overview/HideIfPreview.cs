using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="HideIfAttributeDrawer"/>
    /// </summary>
    public class HideIfPreview
    {
        public enum Mode { A, B }

        public bool hide;
        [HideIf(nameof(hide))]
        public string hiddenByBool;

        public Mode mode;
        [HideIf(nameof(mode), Mode.B)]
        public string hiddenByEnum;

        public GameObject reference;
        [HideIf(nameof(reference))]
        public string hiddenByReference;

        public int number;
        [HideIf(nameof(IsEven))]
        public string hiddenByMethod;

        private bool IsEven() => number % 2 == 0;
    }
}
