using Majorsilence.Forms;
using Majorsilence.Forms.Ribbons;

namespace RibbonDemo
{
    public partial class NaviMain : UserControl
    {
        public NaviMain()
        {
            InitializeComponent();
            tlstrpNaviButtons.Renderer = new ProToolstripRenderer(true);
            tlsNaviHelper.Renderer = new ProToolstripRenderer(false);
        }
    }
}
