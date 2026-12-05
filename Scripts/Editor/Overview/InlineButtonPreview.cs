using UnityEngine;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="InlineButtonAttributeDrawer"/>
    /// </summary>
    public class InlineButtonPreview
    {
        [InlineButton(nameof(Randomize))]
        public int number;

        [InlineButton(nameof(Fill))]
        [InlineButton(nameof(Clear), "X")]
        public string text;

        private void Randomize() => number = Random.Range(0, 100);
        private void Fill() => text = "Lorem ipsum";
        private void Clear() => text = string.Empty;
    }
}
