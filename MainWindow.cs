using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseProject6
{
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();

            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.Padding = new Point(15, 3);
            tabControl.DrawItem += TabControl_DrawItem;
            tabControl.MouseDown += TabControl_MouseDown;
        }

        private bool selectTabIfOpen<T>()
        {
            for (int i = 0; i < tabControl.TabPages.Count; ++i) 
            {
                TabPage t = tabControl.TabPages[i];
                foreach (Control c in t.Controls)
                {
                    if (c is T) {
                        tabControl.SelectedIndex = i;
                        return true;
                    }
                }
            }
            return false;
        }
        private void редактироватьСкладToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectTabIfOpen<form_editRawMaterials>()) return;

            form_editRawMaterials f = new form_editRawMaterials();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            TabPage tabPage = new TabPage("Редактирование склада");
            tabPage.Controls.Add(f);
            tabControl.TabPages.Add(tabPage);

            f.Show();
        }

        private void редактироватьИзделияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectTabIfOpen<form_editProduct>()) return;

            form_editProduct f = new form_editProduct();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            TabPage tabPage = new TabPage("Редактирование изделий");
            tabPage.Controls.Add(f);
            tabControl.TabPages.Add(tabPage);

            f.Show();
        }

        private void редактКомпонентыИзделияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectTabIfOpen<form_editComponents_product>()) return;

            form_editComponents_product f = new form_editComponents_product();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            TabPage tabPage = new TabPage("Редактирование компонентов");
            tabPage.Controls.Add(f);
            tabControl.TabPages.Add(tabPage);

            f.Show();
        }

        private void изделиякомпонентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectTabIfOpen<form_treeViewProducts>()) return;

            form_treeViewProducts f = new form_treeViewProducts();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            TabPage tabPage = new TabPage("Древовидный вид изделий и компонентов");
            tabPage.Controls.Add(f);
            tabControl.TabPages.Add(tabPage);

            f.Show();
        }

        private void логСобытийToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (selectTabIfOpen<form_logsView>()) return;

            form_logsView f = new form_logsView();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            TabPage tabPage = new TabPage("Лог событий");
            tabPage.Controls.Add(f);
            tabControl.TabPages.Add(tabPage);

            f.Show();
        }

        private void сменитьПарольToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new form_changePassword();
            f.ShowDialog();
        }

        //GUI 
        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            var page = tabControl.TabPages[e.Index];
            var rect = tabControl.GetTabRect(e.Index);

            e.DrawBackground();
            TextRenderer.DrawText(e.Graphics, page.Text, page.Font, rect, page.ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            Rectangle closeRect = GetCloseButtonRect(rect);
            TextRenderer.DrawText(e.Graphics, "[X]", new Font(page.Font.FontFamily, 10, FontStyle.Bold), closeRect, Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private Rectangle GetCloseButtonRect(Rectangle tabRect)
        {
            return new Rectangle(tabRect.Right - 18, tabRect.Top + (tabRect.Height - 16) / 2, 16, 16);
        }

        private void TabControl_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            for (int i = 0; i < tabControl.TabPages.Count; i++)
            {
                Rectangle rect = GetCloseButtonRect(tabControl.GetTabRect(i));

                if (rect.Contains(e.Location))
                {
                    TabPage p = tabControl.TabPages[i];
                    var child = p.Controls.OfType<Form>().FirstOrDefault();
                    if(child != null)
                    {
                        child.Close();
                        if(child.IsDisposed) //при подтверждении закрытия можно было бы отказаться, то окно не закроется.
                        {
                            tabControl.TabPages.Remove(p);
                            p.Dispose();
                        }
                    }
                    return;
                }
            }
        }


    }
}
