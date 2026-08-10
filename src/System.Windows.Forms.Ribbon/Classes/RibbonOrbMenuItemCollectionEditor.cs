using System.ComponentModel.Design;
using Majorsilence.Forms.Design;
using System;

namespace Majorsilence.Forms.Ribbons
{
    class RibbonOrbMenuItemCollectionEditor
        : CollectionEditor
    {
        public RibbonOrbMenuItemCollectionEditor()
           : base(typeof(RibbonOrbMenuItemCollection))
        {
        }

        protected override Type CreateCollectionItemType()
        {
            return typeof(RibbonOrbMenuItem);
        }

        protected override Type[] CreateNewItemTypes()
        {
            return new[] {
            typeof(RibbonOrbMenuItem),
            typeof(RibbonSeparator)
         };
        }
    }
}
