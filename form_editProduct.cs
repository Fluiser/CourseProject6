using CourseProject6.warehouseDataSetTableAdapters;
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
    public partial class form_editProduct : Form
    {
        int? targetProductId = null;
        bool isSelectingProduct = false;
        bool isSelected = false;
        Dictionary<int, string> state_dict = new Dictionary<int, string>();
        Dictionary<int, string> duty_dict = new Dictionary<int, string>();

        public form_editProduct()
        {
            InitializeComponent();

            bindingNavigatorDeleteItem.Enabled = permissionsDB.isAdmin();

            STATE_TYPETableAdapter sadapter = new STATE_TYPETableAdapter();
            DUTY_ROSTER_TYPETableAdapter dadapter = new DUTY_ROSTER_TYPETableAdapter();

            foreach (var s in sadapter.GetData().ToList())
                state_dict.Add(s._id, s.name_type);
            foreach (var d in dadapter.GetData().ToList())
                duty_dict.Add(d._id, d.name_type);

            var col = (DataGridViewComboBoxColumn)productDataGridView.Columns[5];
            col.DataSource = new BindingSource(state_dict, null);
            col.DisplayMember = "Value";
            col.ValueMember = "Key";
            col = (DataGridViewComboBoxColumn)productDataGridView.Columns[6];
            col.DataSource = new BindingSource(duty_dict, null);
            col.DisplayMember = "Value";
            col.ValueMember = "Key";
        }

        private void form_editProduct_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "warehouseDataSet.Product". При необходимости она может быть перемещена или удалена.
            this.productTableAdapter.Fill(this.warehouseDataSet.Product);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "warehouseDataSet.View_Product". При необходимости она может быть перемещена или удалена.
            this.view_ProductTableAdapter.Fill(this.warehouseDataSet.View_Product);

            if(targetProductId != null)
            {
                int pos = productBindingSource.Find("_id", targetProductId);
                if (pos >= 0)
                {
                    productBindingSource.Position = pos; 
                    productDataGridView.Rows[pos].Selected = true;
                    productDataGridView.FirstDisplayedScrollingRowIndex = pos;
                }
            }
        }

        public void ShowDialog(int id)
        {
            targetProductId = id;
            base.ShowDialog();
        }
        public new int ShowDialog()
        {
            isSelectingProduct = true;
            base.ShowDialog();

            if (productDataGridView.SelectedCells.Count < 1 || !isSelected) return 0;


            var row = productDataGridView.Rows[productDataGridView.SelectedCells[0].RowIndex];
            var str = row.Cells[0].Value.ToString();
            return int.Parse(str);
        }

        void validateAllRows()
        {
            bool IsEmpty(object val) => val == null || val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString());

            for (int i = productDataGridView.Rows.Count - 1; i >= 0; --i)
            {
                var row = productDataGridView.Rows[i];

                if (IsEmpty(row.Cells[5].Value)) row.Cells[5].Value = state_dict.Keys.First();
                if (IsEmpty(row.Cells[6].Value)) row.Cells[6].Value = duty_dict.Keys.First();
            }
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            productDataGridView.EndEdit();
            validateAllRows();

            
            var row = (DataRowView)productBindingSource.AddNew();

            row["STATE_TYPE_ID"] = 0;
            row["DUTY_ROSTER_TYPE_ID"] = 0;
        }

        private void view_ProductBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            validateAllRows();

            this.Validate();
            this.productBindingSource.EndEdit();
            this.productTableAdapter.Update(this.warehouseDataSet.Product);
        }

        private void productDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            isSelected = true;
            if (isSelectingProduct)
                this.Close();
        }

        private void productDataGridView_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            isSelected = true;
            if (isSelectingProduct)
                this.Close();
        }
    }
}
