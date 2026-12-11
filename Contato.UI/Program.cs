namespace Contato.UI
{

    namespace Contato.UI
    {
        internal static class Program
        {
            /// <summary>
            /// Ponto de entrada principal da aplicação.
            /// </summary>
            [STAThread]
            static void Main()
            {
                // Configuração inicial do Windows Forms.
                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

                // Inicializa o formulário principal.
                System.Windows.Forms.Application.Run(new Form1());
            }
        }
    }
}
