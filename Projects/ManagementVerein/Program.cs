using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManagementVerein
{
    internal static class Program
    {
        /// <summary>  
        /// The main entry point for the application.  
        /// </summary>  
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Remove the unsupported SetHighDpiMode call as it is not available in .NET Framework 4.8  
            // DPI awareness can be set in the application manifest instead.  

            Application.Run(new Form1());
        }
    }
}
