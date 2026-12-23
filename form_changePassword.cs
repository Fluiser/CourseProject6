using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CourseProject6
{
    public partial class form_changePassword : Form
    {
        public form_changePassword()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool IsEmpty(object val) => val == null || string.IsNullOrWhiteSpace(val.ToString());

            string connStr = Properties.Settings.Default.warehouseConnectionString;
            var builder = new SqlConnectionStringBuilder(connStr);
            string currentLogin = builder.UserID;      
            string previousPassword = builder.Password; 

            if(IsEmpty(username.Text) || IsEmpty(oldPassword.Text) || IsEmpty(newPassword.Text))
            {
                MessageBox.Show("Логин/пароли не указаны.");
                return;
            }

            if(username.Text != currentLogin || previousPassword != oldPassword.Text)
            {
                MessageBox.Show("Логин/пароли неверные.");
                return;
            }

            string sql = $"ALTER LOGIN [{currentLogin}] WITH PASSWORD = N'{newPassword.Text}' OLD_PASSWORD = N'{previousPassword}';";

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            var builder_completed = new SqlConnectionStringBuilder(Properties.Settings.Default.warehouseConnectionString)
            {
                Password = newPassword.Text
            };
            Properties.Settings.Default["warehouseConnectionString"] = builder_completed.ConnectionString;

            base.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            base.Close();
        }
    }
}
