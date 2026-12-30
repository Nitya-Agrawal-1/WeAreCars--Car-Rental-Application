using System;
using System.Windows.Forms;
using WeAreCars.Forms;
using WeAreCars.Services;

namespace WeAreCars
{
    /// <summary>Program entry point: splash screen, then staff login, then the main window.</summary>
    internal static class Program
    {
        /// <summary>The single RentalSystem object shared by every screen.</summary>
        public static RentalSystem Rental { get; private set; }

        [STAThread]
        private static int Main(string[] args)
        {
            if (args != null && args.Length > 0 && (args[0] == "--test" || args[0] == "--verify"))
            {
                return Tests.SystemVerification.RunTests();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Rental = new RentalSystem();
            Rental.Load();

            // 1. Welcome splash screen (closing it with X quits the program)
            using (SplashForm splash = new SplashForm())
            {
                if (splash.ShowDialog() != DialogResult.OK) return 0;
            }

            // 2. Login -> main window. Logging out goes back to the login screen.
            while (true)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return 0;
                }

                MainForm main = new MainForm();
                Application.Run(main);
                bool loggedOut = main.LoggedOut;
                main.Dispose();

                if (!loggedOut) return 0; // window was closed, not logged out
            }
        }
    }
}
