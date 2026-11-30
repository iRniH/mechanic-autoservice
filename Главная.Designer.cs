namespace SampleDatabaseWalkthrough
{
    partial class Главная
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
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            сменитьПользователяToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            клиентыToolStripMenuItem = new ToolStripMenuItem();
            автомобилиToolStripMenuItem = new ToolStripMenuItem();
            складToolStripMenuItem = new ToolStripMenuItem();
            заказыToolStripMenuItem1 = new ToolStripMenuItem();
            заказыToolStripMenuItem = new ToolStripMenuItem();
            новыйЗаказToolStripMenuItem = new ToolStripMenuItem();
            сотрудникиToolStripMenuItem = new ToolStripMenuItem();
            dgvOrders = new DataGridView();
            btnRefresh = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnPrintOrder = new Button();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printDialog1 = new PrintDialog();
            btnExportCsv = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(42, 92, 145);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, справочникиToolStripMenuItem, заказыToolStripMenuItem, сотрудникиToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 3, 0, 3);
            menuStrip1.Size = new Size(1132, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { сменитьПользователяToolStripMenuItem, выходToolStripMenuItem });
            файлToolStripMenuItem.ForeColor = Color.White;
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(59, 24);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // сменитьПользователяToolStripMenuItem
            // 
            сменитьПользователяToolStripMenuItem.BackColor = Color.FromArgb(253, 251, 247);
            сменитьПользователяToolStripMenuItem.Name = "сменитьПользователяToolStripMenuItem";
            сменитьПользователяToolStripMenuItem.Size = new Size(252, 26);
            сменитьПользователяToolStripMenuItem.Text = "Сменить пользователя";
            сменитьПользователяToolStripMenuItem.Click += сменитьПользователяToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.BackColor = Color.FromArgb(253, 251, 247);
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(252, 26);
            выходToolStripMenuItem.Text = "Выход";
            выходToolStripMenuItem.Click += выходToolStripMenuItem_Click;
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { клиентыToolStripMenuItem, автомобилиToolStripMenuItem, складToolStripMenuItem, заказыToolStripMenuItem1 });
            справочникиToolStripMenuItem.ForeColor = Color.White;
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(117, 24);
            справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // клиентыToolStripMenuItem
            // 
            клиентыToolStripMenuItem.BackColor = Color.FromArgb(253, 251, 247);
            клиентыToolStripMenuItem.ForeColor = SystemColors.ControlText;
            клиентыToolStripMenuItem.Name = "клиентыToolStripMenuItem";
            клиентыToolStripMenuItem.Size = new Size(224, 26);
            клиентыToolStripMenuItem.Text = "Клиенты";
            клиентыToolStripMenuItem.Click += клиентыToolStripMenuItem_Click;
            // 
            // автомобилиToolStripMenuItem
            // 
            автомобилиToolStripMenuItem.Name = "автомобилиToolStripMenuItem";
            автомобилиToolStripMenuItem.Size = new Size(224, 26);
            автомобилиToolStripMenuItem.Text = "Автомобили";
            автомобилиToolStripMenuItem.Click += автомобилиToolStripMenuItem_Click;
            // 
            // складToolStripMenuItem
            // 
            складToolStripMenuItem.Name = "складToolStripMenuItem";
            складToolStripMenuItem.Size = new Size(224, 26);
            складToolStripMenuItem.Text = "Склад";
            складToolStripMenuItem.Click += складToolStripMenuItem_Click;
            // 
            // заказыToolStripMenuItem1
            // 
            заказыToolStripMenuItem1.Name = "заказыToolStripMenuItem1";
            заказыToolStripMenuItem1.Size = new Size(224, 26);
            заказыToolStripMenuItem1.Text = "Закупки";
            заказыToolStripMenuItem1.Click += заказыToolStripMenuItem1_Click;
            // 
            // заказыToolStripMenuItem
            // 
            заказыToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { новыйЗаказToolStripMenuItem });
            заказыToolStripMenuItem.ForeColor = Color.White;
            заказыToolStripMenuItem.Name = "заказыToolStripMenuItem";
            заказыToolStripMenuItem.Size = new Size(72, 24);
            заказыToolStripMenuItem.Text = "Заказы";
            // 
            // новыйЗаказToolStripMenuItem
            // 
            новыйЗаказToolStripMenuItem.BackColor = Color.FromArgb(253, 251, 247);
            новыйЗаказToolStripMenuItem.Name = "новыйЗаказToolStripMenuItem";
            новыйЗаказToolStripMenuItem.Size = new Size(181, 26);
            новыйЗаказToolStripMenuItem.Text = "Новый заказ";
            новыйЗаказToolStripMenuItem.Click += создатьToolStripMenuItem_Click;
            // 
            // сотрудникиToolStripMenuItem
            // 
            сотрудникиToolStripMenuItem.ForeColor = Color.White;
            сотрудникиToolStripMenuItem.Name = "сотрудникиToolStripMenuItem";
            сотрудникиToolStripMenuItem.Size = new Size(105, 24);
            сотрудникиToolStripMenuItem.Text = "Сотрудники";
            сотрудникиToolStripMenuItem.Click += сотрудникиToolStripMenuItem_Click;
            // 
            // dgvOrders
            // 
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(16, 41);
            dgvOrders.Margin = new Padding(3, 5, 3, 5);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.Size = new Size(1100, 616);
            dgvOrders.TabIndex = 1;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(42, 92, 145);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(1013, 668);
            btnRefresh.Margin = new Padding(3, 5, 3, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(103, 33);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = SystemColors.Menu;
            txtSearch.Location = new Point(16, 672);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(152, 30);
            txtSearch.TabIndex = 3;
            txtSearch.Text = "Введите фамилию";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(42, 92, 145);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(195, 672);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(106, 33);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Найти";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnPrintOrder
            // 
            btnPrintOrder.BackColor = Color.FromArgb(42, 92, 145);
            btnPrintOrder.Cursor = Cursors.Hand;
            btnPrintOrder.FlatStyle = FlatStyle.Flat;
            btnPrintOrder.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnPrintOrder.ForeColor = Color.White;
            btnPrintOrder.Location = new Point(849, 669);
            btnPrintOrder.Name = "btnPrintOrder";
            btnPrintOrder.Size = new Size(143, 33);
            btnPrintOrder.TabIndex = 5;
            btnPrintOrder.Text = "Печать заказа";
            btnPrintOrder.UseVisualStyleBackColor = false;
            btnPrintOrder.Click += btnPrintOrder_Click;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage_1;
            // 
            // printDialog1
            // 
            printDialog1.UseEXDialog = true;
            // 
            // btnExportCsv
            // 
            btnExportCsv.BackColor = Color.FromArgb(42, 92, 145);
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnExportCsv.ForeColor = Color.White;
            btnExportCsv.Location = new Point(668, 670);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new Size(159, 31);
            btnExportCsv.TabIndex = 6;
            btnExportCsv.Text = "Экспорт в Excel";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;
            // 
            // Главная
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 251, 247);
            ClientSize = new Size(1132, 726);
            Controls.Add(btnExportCsv);
            Controls.Add(btnPrintOrder);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnRefresh);
            Controls.Add(dgvOrders);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 10F);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 5, 3, 5);
            Name = "Главная";
            Text = "Главная";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem клиентыToolStripMenuItem;
        private ToolStripMenuItem заказыToolStripMenuItem;
        private ToolStripMenuItem новыйЗаказToolStripMenuItem;
        private DataGridView dgvOrders;
        private Button btnRefresh;
        private ToolStripMenuItem сотрудникиToolStripMenuItem;
        private TextBox txtSearch;
        private Button btnSearch;
        private ToolStripMenuItem сменитьПользователяToolStripMenuItem;
        private Button btnPrintOrder;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintDialog printDialog1;
        private ToolStripMenuItem автомобилиToolStripMenuItem;
        private Button btnExportCsv;
        private ToolStripMenuItem складToolStripMenuItem;
        private ToolStripMenuItem заказыToolStripMenuItem1;
    }
}