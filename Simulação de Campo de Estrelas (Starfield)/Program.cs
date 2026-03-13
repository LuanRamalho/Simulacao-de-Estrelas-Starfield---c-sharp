using System;
using System.Windows.Forms;

namespace Starfield3D
{
    static class Program
    {
        /// <summary>
        /// O ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Certifique-se de que o nome da classe aqui 
            // seja o mesmo que você definiu no código do formulário
            Application.Run(new Form1()); 
        }
    }
}