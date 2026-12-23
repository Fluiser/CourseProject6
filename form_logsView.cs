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
    public partial class form_logsView : Form
    {
        public form_logsView()
        {
            InitializeComponent();
        }

        void refilter()
        {
            userCombo.Items.Clear();
            typeOperationCombo.Items.Clear();
            IDRecordCombo.Items.Clear();

            userCombo.Items.Add("[X]");
            userCombo.Items.AddRange(warehouseDataSet.Logs.Select(x => x.author).Distinct().ToArray());
            typeOperationCombo.Items.Add("[X]");
            typeOperationCombo.Items.AddRange(warehouseDataSet.Logs.Select(x => x.operation).Distinct().ToArray());
            IDRecordCombo.Items.Add("[X]");
            IDRecordCombo.Items.AddRange(warehouseDataSet.Logs.Select(x => x.record_id).Distinct().ToArray());
        
            List<string> filters = new List<string>();
            bool IsNotNull(object val) => !(val == null || val == DBNull.Value || string.IsNullOrWhiteSpace(val.ToString()) || val.ToString() == "[X]");

            if (IsNotNull(userCombo.Text)) filters.Add($"author = '{userCombo.Text}'");
            if (IsNotNull(timePickerCombo.Text))
            {
                string dt = dateTimePicker.Value.ToString("yyyy-MM-dd HH:mm:ss");
                filters.Add($"event_time {(timePickerCombo.Text == "До" ? "<" : ">")} '{dt}'");
            }
            if (IsNotNull(typeOperationCombo.Text)) filters.Add($"operation = '{typeOperationCombo.Text}'");
            if (IsNotNull(IDRecordCombo.Text)) filters.Add($"record_id = {IDRecordCombo.Text}");

            this.logsBindingSource.Filter = string.Join(" AND ", filters);
        }
        private void logsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.logsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.warehouseDataSet);

        }

        private void form_logsView_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "warehouseDataSet.Logs". При необходимости она может быть перемещена или удалена.
            this.logsTableAdapter.Fill(this.warehouseDataSet.Logs);
            refilter();

        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            refilter();
        }

    }
}
