namespace CourseProject6
{
    partial class MainWindow
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.материалыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.редактироватьСкладToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.изделияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.редактироватьИзделияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.редактКомпонентыИзделияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.представленияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.изделиякомпонентыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.логСобытийToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.управлениеПользователемToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сменитьПарольToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.материалыToolStripMenuItem,
            this.изделияToolStripMenuItem,
            this.представленияToolStripMenuItem,
            this.логСобытийToolStripMenuItem,
            this.управлениеПользователемToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // материалыToolStripMenuItem
            // 
            this.материалыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.редактироватьСкладToolStripMenuItem});
            this.материалыToolStripMenuItem.Name = "материалыToolStripMenuItem";
            this.материалыToolStripMenuItem.Size = new System.Drawing.Size(83, 20);
            this.материалыToolStripMenuItem.Text = "Материалы";
            // 
            // редактироватьСкладToolStripMenuItem
            // 
            this.редактироватьСкладToolStripMenuItem.Name = "редактироватьСкладToolStripMenuItem";
            this.редактироватьСкладToolStripMenuItem.Size = new System.Drawing.Size(188, 22);
            this.редактироватьСкладToolStripMenuItem.Text = "Редактировать склад";
            this.редактироватьСкладToolStripMenuItem.Click += new System.EventHandler(this.редактироватьСкладToolStripMenuItem_Click);
            // 
            // изделияToolStripMenuItem
            // 
            this.изделияToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.редактироватьИзделияToolStripMenuItem,
            this.редактКомпонентыИзделияToolStripMenuItem});
            this.изделияToolStripMenuItem.Name = "изделияToolStripMenuItem";
            this.изделияToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.изделияToolStripMenuItem.Text = "Изделия";
            // 
            // редактироватьИзделияToolStripMenuItem
            // 
            this.редактироватьИзделияToolStripMenuItem.Name = "редактироватьИзделияToolStripMenuItem";
            this.редактироватьИзделияToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.редактироватьИзделияToolStripMenuItem.Text = "Редактировать изделия";
            this.редактироватьИзделияToolStripMenuItem.Click += new System.EventHandler(this.редактироватьИзделияToolStripMenuItem_Click);
            // 
            // редактКомпонентыИзделияToolStripMenuItem
            // 
            this.редактКомпонентыИзделияToolStripMenuItem.Name = "редактКомпонентыИзделияToolStripMenuItem";
            this.редактКомпонентыИзделияToolStripMenuItem.Size = new System.Drawing.Size(233, 22);
            this.редактКомпонентыИзделияToolStripMenuItem.Text = "Редакт. компоненты изделия";
            this.редактКомпонентыИзделияToolStripMenuItem.Click += new System.EventHandler(this.редактКомпонентыИзделияToolStripMenuItem_Click);
            // 
            // представленияToolStripMenuItem
            // 
            this.представленияToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.изделиякомпонентыToolStripMenuItem});
            this.представленияToolStripMenuItem.Name = "представленияToolStripMenuItem";
            this.представленияToolStripMenuItem.Size = new System.Drawing.Size(103, 20);
            this.представленияToolStripMenuItem.Text = "Представления";
            // 
            // изделиякомпонентыToolStripMenuItem
            // 
            this.изделиякомпонентыToolStripMenuItem.Name = "изделиякомпонентыToolStripMenuItem";
            this.изделиякомпонентыToolStripMenuItem.Size = new System.Drawing.Size(195, 22);
            this.изделиякомпонентыToolStripMenuItem.Text = "Изделия-компоненты";
            this.изделиякомпонентыToolStripMenuItem.Click += new System.EventHandler(this.изделиякомпонентыToolStripMenuItem_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.tabControl, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(13, 28);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(775, 410);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // tabControl
            // 
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.SetColumnSpan(this.tabControl, 2);
            this.tabControl.Location = new System.Drawing.Point(3, 3);
            this.tabControl.Name = "tabControl";
            this.tableLayoutPanel1.SetRowSpan(this.tabControl, 2);
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(769, 404);
            this.tabControl.TabIndex = 0;
            // 
            // логСобытийToolStripMenuItem
            // 
            this.логСобытийToolStripMenuItem.Name = "логСобытийToolStripMenuItem";
            this.логСобытийToolStripMenuItem.Size = new System.Drawing.Size(90, 20);
            this.логСобытийToolStripMenuItem.Text = "Лог событий";
            this.логСобытийToolStripMenuItem.Click += new System.EventHandler(this.логСобытийToolStripMenuItem_Click);
            // 
            // управлениеПользователемToolStripMenuItem
            // 
            this.управлениеПользователемToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.сменитьПарольToolStripMenuItem});
            this.управлениеПользователемToolStripMenuItem.Name = "управлениеПользователемToolStripMenuItem";
            this.управлениеПользователемToolStripMenuItem.Size = new System.Drawing.Size(172, 20);
            this.управлениеПользователемToolStripMenuItem.Text = "Управление пользователем";
            // 
            // сменитьПарольToolStripMenuItem
            // 
            this.сменитьПарольToolStripMenuItem.Name = "сменитьПарольToolStripMenuItem";
            this.сменитьПарольToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.сменитьПарольToolStripMenuItem.Text = "Сменить пароль";
            this.сменитьПарольToolStripMenuItem.Click += new System.EventHandler(this.сменитьПарольToolStripMenuItem_Click);
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainWindow";
            this.Text = "MainWindow";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem материалыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem редактироватьСкладToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem изделияToolStripMenuItem;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.ToolStripMenuItem редактироватьИзделияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem редактКомпонентыИзделияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem представленияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem изделиякомпонентыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem логСобытийToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem управлениеПользователемToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сменитьПарольToolStripMenuItem;
    }
}

