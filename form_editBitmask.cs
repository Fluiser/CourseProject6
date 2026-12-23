using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseProject6
{
    public partial class form_editBitmask : Form
    {
        public form_editBitmask()
        {
            InitializeComponent();
        }

        bool save = false;
        public int showDialog(int value, Dictionary<int, string> dict)
        {

            checkedListBox1.Items.Clear();
            checkedListBox1.Items.AddRange(dict.Values.ToArray());

            foreach (int c in dict.Keys)
                if ((value & c) != 0)
                    checkedListBox1.SetItemChecked(checkedListBox1.Items.IndexOf(dict[c]), true);

            base.ShowDialog();

            if (!save) return value;
            int code = 0;

            Dictionary<string, int> reverse = new Dictionary<string, int>();
            foreach (var p in dict)
                reverse.Add(p.Value, p.Key);

            foreach(string c in checkedListBox1.CheckedItems)
            {
                code |= reverse[c];
            }

            return code;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            save = true;
            base.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            base.Close();
        }
    }
}
