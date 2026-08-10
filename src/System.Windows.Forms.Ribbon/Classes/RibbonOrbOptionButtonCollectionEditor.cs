using System.ComponentModel.Design;
using Majorsilence.Forms.Design;
using System;

namespace Majorsilence.Forms.Ribbons
{
    class RibbonOrbOptionButtonCollectionEditor
        : CollectionEditor
    {
        public RibbonOrbOptionButtonCollectionEditor()
           : base(typeof(RibbonOrbOptionButtonCollection))
        {
        }

        protected override Type CreateCollectionItemType()
        {
            return typeof(RibbonOrbOptionButton);
        }

        protected override Type[] CreateNewItemTypes()
        {
            return new[] {
            typeof(RibbonOrbOptionButton)
         };
        }
    }
}
