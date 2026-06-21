using System;
using System.Windows.Forms;
using SGCamaraMunicipalGrupo27.Forms;

namespace SGCamaraMunicipalGrupo27
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            FrmLogin login = new FrmLogin();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new FrmPrincipal());
            }
        }
    }
}