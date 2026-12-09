using System;
using System.Windows.Forms;
using AIPESAS.Forms;

namespace AIPESAS
{
    internal static class Program
    {
        public static ApplicationContext AppContext;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AIPESAS.Database.Database.InitializeSchema(out string databaseError);
            if (!string.IsNullOrWhiteSpace(databaseError))
                System.Diagnostics.Debug.WriteLine("Database startup initialization failed: " + databaseError);

            LoginForm login = new LoginForm();
            AppContext = new ApplicationContext(login);
            Application.Run(AppContext);
        }
    }
}
