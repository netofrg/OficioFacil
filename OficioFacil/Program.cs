using System;
using System.Windows.Forms;
using OfficeOpenXml; // Adicione esta diretiva using

namespace OficioFacil
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // --- NOVO: Define o contexto da licença do EPPlus ---
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            // Se você tiver uma licença comercial, use: LicenseContext.Commercial;
            // --- FIM DO NOVO CÓDIGO ---

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
            //Application.Run(new Form1());
        }
    }
}