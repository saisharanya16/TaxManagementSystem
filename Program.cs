using System;
using System.Windows.Forms;

namespace TaxManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Initialize database (creates DB and tables if missing)
            DataAccess.Initialize();
            Application.Run(new Forms.LoginForm());
        }
    }
}
