using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseProject6
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var form = new form_authDB();
            string[] auth = form.ShowDialog();

            if(auth == null)
            {
                return;
            }

            Properties.Settings.Default["warehouseConnectionString"] = $"Data Source=MSSQLSERVER_warehouse;Initial Catalog=warehouse;Persist Security Info=True;User ID={auth[0]};Password={auth[1]};TrustServerCertificate=True";


            Application.Run(new MainWindow());
        }
    }
}
