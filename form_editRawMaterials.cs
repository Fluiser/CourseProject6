using CourseProject6.warehouseDataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CourseProject6
{
    public partial class form_editRawMaterials : Form
    {
        Dictionary<int, string> QUANTITY_dict = new Dictionary<int, string>();
        Dictionary<int, string> VENDOR_dict  = new Dictionary<int, string>();
        public form_editRawMaterials()
        {
            InitializeComponent();

            QUANTITY_TYPETableAdapter adapter = new QUANTITY_TYPETableAdapter();
            foreach(var q in adapter.GetData().ToList())
            {
                QUANTITY_dict.Add(q._id, q.name_type);
            }

            VENDOR_CODETableAdapter vad = new VENDOR_CODETableAdapter();
            foreach (var q in vad.GetData().ToList())
            {
                VENDOR_dict.Add(q._id, q.VENDOR_NAME);
            }


            var col = (DataGridViewComboBoxColumn)raw_materialDataGridView.Columns[4];

            col.DataSource = new BindingSource(QUANTITY_dict, null);
            col.DisplayMember = "Value";
            col.ValueMember = "Key";
            raw_materialDataGridView.Columns[2].DataPropertyName = "VENDOR_CODE_ID";

            raw_materialDataGridView.CellFormatting += raw_materialDataGridView_CellFormatting;
            raw_materialDataGridView.CellParsing += raw_materialDataGridView_CellParsing;
        }

        private void form_editRawMaterials_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "warehouseDataSet.Raw_material". При необходимости она может быть перемещена или удалена.
            this.raw_materialTableAdapter.Fill(this.warehouseDataSet.Raw_material);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "warehouseDataSet.Raw_material". При необходимости она может быть перемещена или удалена.
            this.raw_materialTableAdapter.Fill(this.warehouseDataSet.Raw_material);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "warehouseDataSet.View_Raw_material". При необходимости она может быть перемещена или удалена.
            this.view_Raw_materialTableAdapter.Fill(this.warehouseDataSet.View_Raw_material);

        }

        private void raw_materialDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 2 && e.Value != null && e.Value != DBNull.Value)
            {
                if (int.TryParse(e.Value.ToString(), out int vendorId) && VENDOR_dict.TryGetValue(vendorId, out string name))
                {
                    e.Value = name;
                    e.FormattingApplied = true;
                }
            }
        }
        private void raw_materialDataGridView_CellParsing(object sender, DataGridViewCellParsingEventArgs e)
        {
            if (e.ColumnIndex != 2) return;

            string enteredText = e.Value?.ToString()?.Trim();

            if (string.IsNullOrEmpty(enteredText))
            {
                e.Value = DBNull.Value;
                e.ParsingApplied = true;
                return;
            }

            var existing = VENDOR_dict.FirstOrDefault(x =>
                string.Equals(x.Value, enteredText, StringComparison.OrdinalIgnoreCase));

            int vendorId;
            if (existing.Value != null)
            {
                vendorId = existing.Key;
            }
            else
            {
                VENDOR_CODETableAdapter adapter = new VENDOR_CODETableAdapter();
                vendorId = adapter.InsertAndGetId(enteredText);
                VENDOR_dict[vendorId] = enteredText;
            }
            e.Value = vendorId;
            e.ParsingApplied = true;
        }

        void validateAllRows()
        {
            bool IsEmpty(object val) => val == null || val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString());

            for (int i = raw_materialDataGridView.Rows.Count - 1; i >= 0; --i)
            {
                var row = raw_materialDataGridView.Rows[i];

                if (row.IsNewRow) continue;

                if (IsEmpty(row.Cells[1].Value))
                {
                    raw_materialDataGridView.Rows.RemoveAt(i);
                    continue;
                }

                if (IsEmpty(row.Cells[2].Value)) row.Cells[2].Value = DBNull.Value;
                if (IsEmpty(row.Cells[3].Value)) row.Cells[3].Value = 0.0;
                if (IsEmpty(row.Cells[4].Value)) row.Cells[4].Value = QUANTITY_dict.Keys.First();
            }
        }
        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            validateAllRows();
        }

        private void view_Raw_materialBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            validateAllRows();

            this.Validate();
            this.raw_materialBindingSource.EndEdit();
            this.raw_materialTableAdapter.Update(this.warehouseDataSet.Raw_material);
        }
    }
}
