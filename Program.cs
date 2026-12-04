using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TractorControl
{
    static class Program
    {
        private static readonly string LogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "crash_log.txt");

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        private static void UIThread_Exception(object sender, ThreadExceptionEventArgs e)
        {
            LogCrash(e.Exception, "UI-tråd");
            ShowUserFriendlyMessage();
        }

        // Håndterer krasj i bakgrunnstråder
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogCrash(ex, "Bakgrunnstråd");
            }
            ShowUserFriendlyMessage();
        }

        // Felles loggfunksjon som skriver detaljer til fil
        internal static void LogCrash(Exception ex, string kilde)
        {
            try
            {
                string loggTekst = $"=== KRASJ DETEKTERT ({DateTime.Now}) ===\n" +
                                   $"Kilde: {kilde}\n" +
                                   $"Melding: {ex.Message}\n" +
                                   $"Stack Trace:\n{ex.StackTrace}\n" +
                                   $"======================================\n\n";

                File.AppendAllText(LogFilePath, loggTekst);
            }
            catch
            {
                // Unngå at selve loggføringen krasjer appen på nytt (f.eks. ved manglende skrivetilgang)
            }
        }

        // Viser en ryddig beskjed til brukeren i stedet for standard Windows-feilmelding
        private static void ShowUserFriendlyMessage()
        {
            MessageBox.Show("Det oppstod en uventet feil, og programmet må avsluttes. En feillogg har blitt opprettet.",
                            "Uventet feil",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

            Environment.Exit(1); // Avslutter applikasjonen kontrollert
        }
    }
}
