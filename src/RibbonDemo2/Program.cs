using System;
using System.Windows.Forms;

namespace RibbonDemo2
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetDefaultFont (new System.Drawing.Font ("Microsoft Sans Serif", 8.25f));
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMainDemo());
        }
    }
}
