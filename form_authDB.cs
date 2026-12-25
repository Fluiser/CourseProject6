using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Security.Cryptography;
using System.Data.Common;

namespace CourseProject6
{
    public partial class form_authDB : Form
    {
        bool auth = false;
        public form_authDB()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        bool IsEmpty(object val) => val == null || val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString());
        private void button1_Click(object sender, EventArgs e)
        {
            if (IsEmpty(textUsername.Text) || IsEmpty(textPassword.Text)) return;

            auth = true;
            base.Close();
        }

        private void saveAuthData(string username, string password, string addr, string dbname)
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"CourseProject6");
            Directory.CreateDirectory(dir);
            dir = Path.Combine("verysecretdata.dat");
            string str = $"{username}\n{password}\n{addr}\n{dbname}";
            byte[] bytes = Encoding.UTF8.GetBytes(str);

            byte[] protectedBytes = ProtectedData.Protect(bytes, optionalEntropy: null, scope: DataProtectionScope.CurrentUser);

            File.WriteAllBytes(dir, protectedBytes);
        }

        private string[] loadAuthData()
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CourseProject6");
            path = Path.Combine("verysecretdata.dat");

            if (!File.Exists(path)) return null;

            byte[] pbytes = File.ReadAllBytes(path);
            byte[] bytes = ProtectedData.Unprotect(pbytes,optionalEntropy: null, scope: DataProtectionScope.CurrentUser);

            string payload = Encoding.UTF8.GetString(bytes);
            string[] parts = payload.Split('\n');
            if (parts.Length < 4)
                return null;
            return parts;
        }
        public new string[] ShowDialog()
        {
            var d = loadAuthData();
            if(d != null)
            {
                textUsername.Text = d[0];
                textPassword.Text = d[1];
                addrServer.Text = d[2];
                databaseName.Text = d[3];
            }
            base.ShowDialog();

            if (!auth) return null;

            string[] arr = new string[4];
            arr[0] = textUsername.Text;
            arr[1] = textPassword.Text;
            arr[2] = addrServer.Text;
            arr[3] = databaseName.Text;

            if(checkBox1.Checked)
            {
                bool newData = false;
                for(int i = 0; d != null && i < arr.Length; ++i)
                    if (d[i] != arr[i]) { newData = true; break; }
                if (d == null || newData)
                    saveAuthData(arr[0], arr[1], arr[2], arr[3]);
            }

            return arr;
        }
    }
}
