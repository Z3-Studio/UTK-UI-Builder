using System.Collections.Generic;
using System.Linq;
using Z3.UIBuilder.Core;

namespace Z3.UIBuilder.Editor
{
    /// <summary>
    /// Implementation: <see cref="ValueDropdownAttributeDrawer"/>
    /// </summary>
    public class ValueDropdownPreview
    {
        [ValueDropdown(nameof(names))]
        public string characterName = "Arthur";

        [ValueDropdown(nameof(GetPowersOfTwo))]
        public int powerOfTwo = 1;

        private readonly string[] names = { "Arthur", "Merlin", "Morgana" };

        private IEnumerable<int> GetPowersOfTwo() => Enumerable.Range(0, 8).Select(i => 1 << i);
    }
}
