using System.ComponentModel.Design;
using Majorsilence.Forms.Design;
using System;

namespace Majorsilence.Forms.Ribbons
{
    class RibbonOrbRecentItemCollectionEditor
        : CollectionEditor
    {
        public RibbonOrbRecentItemCollectionEditor()
           : base(typeof(RibbonOrbRecentItemCollection))
        {
        }

        protected override Type CreateCollectionItemType()
        {
            return typeof(RibbonOrbRecentItem);
        }

        protected override Type[] CreateNewItemTypes()
        {
            return new[] {
            typeof(RibbonOrbRecentItem),
            typeof(RibbonSeparator)
         };
        }
    }
}
