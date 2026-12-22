namespace CourseProject6
{
    partial class form_editRawMaterials
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(form_editRawMaterials));
            this.warehouseDataSet = new CourseProject6.warehouseDataSet();
            this.view_Raw_materialBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.view_Raw_materialTableAdapter = new CourseProject6.warehouseDataSetTableAdapters.View_Raw_materialTableAdapter();
            this.tableAdapterManager = new CourseProject6.warehouseDataSetTableAdapters.TableAdapterManager();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.view_Raw_materialBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.view_Raw_materialBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.raw_materialBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.raw_materialTableAdapter = new CourseProject6.warehouseDataSetTableAdapters.Raw_materialTableAdapter();
            this.raw_materialDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.vendoR_CODETableAdapter1 = new CourseProject6.warehouseDataSetTableAdapters.VENDOR_CODETableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_Raw_materialBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_Raw_materialBindingNavigator)).BeginInit();
            this.view_Raw_materialBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.raw_materialBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.raw_materialDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // warehouseDataSet
            // 
            this.warehouseDataSet.DataSetName = "warehouseDataSet";
            this.warehouseDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // view_Raw_materialBindingSource
            // 
            this.view_Raw_materialBindingSource.DataMember = "View_Raw_material";
            this.view_Raw_materialBindingSource.DataSource = this.warehouseDataSet;
            // 
            // view_Raw_materialTableAdapter
            // 
            this.view_Raw_materialTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.Connection = null;
            this.tableAdapterManager.DUTY_ROSTER_TYPETableAdapter = null;
            this.tableAdapterManager.MATERIAL_TYPETableAdapter = null;
            this.tableAdapterManager.Product_componentsTableAdapter = null;
            this.tableAdapterManager.ProductTableAdapter = null;
            this.tableAdapterManager.QUANTITY_TYPETableAdapter = null;
            this.tableAdapterManager.Raw_materialTableAdapter = null;
            this.tableAdapterManager.STATE_TYPETableAdapter = null;
            this.tableAdapterManager.TYPE_PRINTOUT_GLOSSARYTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = CourseProject6.warehouseDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            this.tableAdapterManager.VENDOR_CODETableAdapter = null;
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Переместить в начало";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Переместить назад";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Положение";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Текущее положение";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(43, 22);
            this.bindingNavigatorCountItem.Text = "для {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Общее число элементов";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Переместить вперед";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Переместить в конец";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Добавить";
            this.bindingNavigatorAddNewItem.Click += new System.EventHandler(this.bindingNavigatorAddNewItem_Click);
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Удалить";
            // 
            // view_Raw_materialBindingNavigatorSaveItem
            // 
            this.view_Raw_materialBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.view_Raw_materialBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("view_Raw_materialBindingNavigatorSaveItem.Image")));
            this.view_Raw_materialBindingNavigatorSaveItem.Name = "view_Raw_materialBindingNavigatorSaveItem";
            this.view_Raw_materialBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.view_Raw_materialBindingNavigatorSaveItem.Text = "Сохранить данные";
            this.view_Raw_materialBindingNavigatorSaveItem.Click += new System.EventHandler(this.view_Raw_materialBindingNavigatorSaveItem_Click);
            // 
            // view_Raw_materialBindingNavigator
            // 
            this.view_Raw_materialBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.view_Raw_materialBindingNavigator.BindingSource = this.raw_materialBindingSource;
            this.view_Raw_materialBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.view_Raw_materialBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.view_Raw_materialBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.view_Raw_materialBindingNavigatorSaveItem});
            this.view_Raw_materialBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.view_Raw_materialBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.view_Raw_materialBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.view_Raw_materialBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.view_Raw_materialBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.view_Raw_materialBindingNavigator.Name = "view_Raw_materialBindingNavigator";
            this.view_Raw_materialBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.view_Raw_materialBindingNavigator.Size = new System.Drawing.Size(800, 25);
            this.view_Raw_materialBindingNavigator.TabIndex = 0;
            this.view_Raw_materialBindingNavigator.Text = "bindingNavigator1";
            // 
            // raw_materialBindingSource
            // 
            this.raw_materialBindingSource.DataMember = "Raw_material";
            this.raw_materialBindingSource.DataSource = this.warehouseDataSet;
            // 
            // raw_materialTableAdapter
            // 
            this.raw_materialTableAdapter.ClearBeforeFill = true;
            // 
            // raw_materialDataGridView
            // 
            this.raw_materialDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.raw_materialDataGridView.AutoGenerateColumns = false;
            this.raw_materialDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.raw_materialDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6});
            this.raw_materialDataGridView.DataSource = this.raw_materialBindingSource;
            this.raw_materialDataGridView.Location = new System.Drawing.Point(0, 28);
            this.raw_materialDataGridView.Name = "raw_materialDataGridView";
            this.raw_materialDataGridView.Size = new System.Drawing.Size(788, 410);
            this.raw_materialDataGridView.TabIndex = 1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "_id";
            this.dataGridViewTextBoxColumn1.HeaderText = "Код";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "name_material";
            this.dataGridViewTextBoxColumn2.HeaderText = "Имя";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "VENDOR_CODE_ID";
            this.dataGridViewTextBoxColumn3.HeaderText = "Артикул/производитель";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "quantity";
            this.dataGridViewTextBoxColumn4.HeaderText = "Количество";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "QUANTITY_TYPE_ID";
            this.dataGridViewTextBoxColumn5.HeaderText = "Ед. измр. кол-ва";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "description";
            this.dataGridViewTextBoxColumn6.HeaderText = "Примечание";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            // 
            // vendoR_CODETableAdapter1
            // 
            this.vendoR_CODETableAdapter1.ClearBeforeFill = true;
            // 
            // form_editRawMaterials
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.raw_materialDataGridView);
            this.Controls.Add(this.view_Raw_materialBindingNavigator);
            this.Name = "form_editRawMaterials";
            this.Text = "form_editRawMaterials";
            this.Load += new System.EventHandler(this.form_editRawMaterials_Load);
            ((System.ComponentModel.ISupportInitialize)(this.warehouseDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_Raw_materialBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.view_Raw_materialBindingNavigator)).EndInit();
            this.view_Raw_materialBindingNavigator.ResumeLayout(false);
            this.view_Raw_materialBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.raw_materialBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.raw_materialDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private warehouseDataSet warehouseDataSet;
        private System.Windows.Forms.BindingSource view_Raw_materialBindingSource;
        private warehouseDataSetTableAdapters.View_Raw_materialTableAdapter view_Raw_materialTableAdapter;
        private warehouseDataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton view_Raw_materialBindingNavigatorSaveItem;
        private System.Windows.Forms.BindingNavigator view_Raw_materialBindingNavigator;
        private System.Windows.Forms.BindingSource raw_materialBindingSource;
        private warehouseDataSetTableAdapters.Raw_materialTableAdapter raw_materialTableAdapter;
        private System.Windows.Forms.DataGridView raw_materialDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private warehouseDataSetTableAdapters.VENDOR_CODETableAdapter vendoR_CODETableAdapter1;
    }
}