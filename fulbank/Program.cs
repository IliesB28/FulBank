using fulbank.Forms;

namespace fulbank
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Gestionnaire d'exceptions global pour éviter les fermetures silencieuses
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show($"Erreur inattendue :\n{e.Exception.Message}\n\n{e.Exception.StackTrace}",
                    "Erreur FULBANK", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    MessageBox.Show($"Erreur critique :\n{ex.Message}\n\n{ex.StackTrace}",
                        "Erreur FULBANK", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            ApplicationConfiguration.Initialize();

            // Initialiser les tables manquantes (CartesBancaires, etc.)
            fulbank.Services.DataService.InitialiserTables();

            Application.Run(new LoginFormModern());
        }
    }
}