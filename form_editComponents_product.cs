using CourseProject6.warehouseDataSetTableAdapters;
using System;
using System.CodeDom;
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
    public partial class form_editComponents_product : Form
    {

        int? targetId = null;
        Dictionary<int, string> material_type_dict = new Dictionary<int, string>();
        Dictionary<int, string> QUANTITY_dict = new Dictionary<int, string>();
        Dictionary<int, string> PRINTOUT_dict = new Dictionary<int, string>();

        public form_editComponents_product()
        {
            InitializeComponent();

            bindingNavigatorDeleteItem.Enabled = permissionsDB.isAdmin();

            MATERIAL_TYPETableAdapter mad = new MATERIAL_TYPETableAdapter();
            foreach (var m in mad.GetData())
                material_type_dict.Add(m._id, m.name_type);
            QUANTITY_TYPETableAdapter adapter = new QUANTITY_TYPETableAdapter();
            foreach (var q in adapter.GetData().ToList())
            {
                QUANTITY_dict.Add(q._id, q.name_type);
            }
            TYPE_PRINTOUT_GLOSSARYTableAdapter prad = new TYPE_PRINTOUT_GLOSSARYTableAdapter();
            foreach(var p in prad.GetData().ToList())
            {
                PRINTOUT_dict.Add(p._bitcode, p.name_type);
            }


            var col = (DataGridViewComboBoxColumn)product_componentsDataGridView.Columns[2];
            col.DataSource = new BindingSource(material_type_dict, null);
            col.DisplayMember = "Value";
            col.ValueMember = "Key";

            col = (DataGridViewComboBoxColumn)product_componentsDataGridView.Columns[4];
            col.DataSource = new BindingSource(QUANTITY_dict, null);
            col.DisplayMember = "Value";
            col.ValueMember = "Key";
        }

        private void product_componentsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            validateAllRows();

            this.Validate();
            this.product_componentsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.warehouseDataSet);
        }
        bool IsEmpty(object val) => val == null || val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString());
        private void form_editComponents_product_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "warehouseDataSet.Product_components". При необходимости она может быть перемещена или удалена.
            this.product_componentsTableAdapter.Fill(this.warehouseDataSet.Product_components);

            int pos = product_componentsBindingSource.Find("_id", targetId);
            if (pos >= 0)
            {
                product_componentsBindingSource.Position = pos; // переводит курсор и выделение на нужную строку
                product_componentsDataGridView.Rows[pos].Selected = true;
                product_componentsDataGridView.FirstDisplayedScrollingRowIndex = pos; // прокручивает таблицу к строке
            }

            
        }

        void validateAllRows()
        {
            for (int i = product_componentsDataGridView.Rows.Count - 1; i >= 0; --i)
            {
                var row = product_componentsDataGridView.Rows[i];

                if (IsEmpty(row.Cells[1].Value))
                {
                    if (row.IsNewRow) continue;
                    product_componentsDataGridView.Rows.RemoveAt(i);
                    continue;
                }

                if (IsEmpty(row.Cells[2].Value)) row.Cells[2].Value = material_type_dict.Keys.First();
                if (IsEmpty(row.Cells[3].Value)) row.Cells[3].Value = 0;
                if (IsEmpty(row.Cells[4].Value)) row.Cells[4].Value = QUANTITY_dict.Keys.First();
                for(int j = 5; j <= 9; ++j)
                    if (IsEmpty(row.Cells[j].Value)) row.Cells[j].Value = 0;
            }
        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            validateAllRows();
            var row = (DataRowView)product_componentsBindingSource.AddNew();

            row["MATERIAL_TYPE_ID"] = 0;
            row["QUANTITY_TYPE_ID"] = 0;
        }

        public void ShowDialog(int id)
        {
            targetId = id;
            base.ShowDialog();
        }
        private void product_componentsDataGridView_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (product_componentsDataGridView.SelectedCells.Count < 1) return;
            var cell = product_componentsDataGridView.SelectedCells[0];
            var row = product_componentsDataGridView.Rows[cell.RowIndex];


            switch (cell.ColumnIndex)
            {
                case 1: // product id
                    {
                        var selectProduct = new form_editProduct();
                        int idxSelected = selectProduct.ShowDialog();
                        if (idxSelected > 0)
                        {
                            product_componentsDataGridView.EndEdit();
                            row.Cells[1].Value = idxSelected;
                        }
                    } break;
                case 10: // printout
                    {
                        int value = 0;
                        int.TryParse(row.Cells[9].Value.ToString(), out value);

                        var f = new form_editBitmask();
                        value = f.showDialog(value, PRINTOUT_dict);
                        row.Cells[9].Value = value;
                        string type = "";
                        foreach(var p in PRINTOUT_dict)
                            if((value & p.Key) != 0) {
                                if (type.Count() > 0) type += ", ";
                                type += p.Value;
                            }
                        row.Cells[10].Value = type;
                    } break;
            }
        }

        private void product_componentsDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != 10 || e.RowIndex < 0) return;

            var row = product_componentsDataGridView.Rows[e.RowIndex];
            int idx = 0;
            if (!IsEmpty(row.Cells[9].Value)) int.TryParse(row.Cells[9].Value.ToString(), out idx);
            string str = "";

            foreach (var p in PRINTOUT_dict)
                if ((idx & p.Key) != 0)
                {
                    if (str.Count() > 0) str += ", ";
                    str += p.Value;
                }

            row.Cells[10].Value = str;
        }
    }
}
