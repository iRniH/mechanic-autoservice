namespace SampleDatabaseWalkthrough
{
    partial class Склад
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
            dgvParts = new DataGridView();
            txtArticle = new TextBox();
            txtRetailPrice = new TextBox();
            txtPartName = new TextBox();
            txtPurchasePrice = new TextBox();
            txtQuantity = new TextBox();
            btnRefresh = new Button();
            btnAddPart = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            btnDeletePart = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvParts).BeginInit();
            SuspendLayout();
            // 
            // dgvParts
            // 
            dgvParts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvParts.Location = new Point(21, 22);
            dgvParts.Name = "dgvParts";
            dgvParts.RowHeadersWidth = 51;
            dgvParts.Size = new Size(759, 223);
            dgvParts.TabIndex = 0;
            // 
            // txtArticle
            // 
            txtArticle.BackColor = SystemColors.Menu;
            txtArticle.Location = new Point(142, 270);
            txtArticle.Name = "txtArticle";
            txtArticle.Size = new Size(125, 27);
            txtArticle.TabIndex = 1;
            // 
            // txtRetailPrice
            // 
            txtRetailPrice.BackColor = SystemColors.Menu;
            txtRetailPrice.Location = new Point(142, 373);
            txtRetailPrice.Name = "txtRetailPrice";
            txtRetailPrice.Size = new Size(125, 27);
            txtRetailPrice.TabIndex = 2;
            // 
            // txtPartName
            // 
            txtPartName.BackColor = SystemColors.Menu;
            txtPartName.Location = new Point(403, 270);
            txtPartName.Name = "txtPartName";
            txtPartName.Size = new Size(125, 27);
            txtPartName.TabIndex = 3;
            // 
            // txtPurchasePrice
            // 
            txtPurchasePrice.BackColor = SystemColors.Menu;
            txtPurchasePrice.Location = new Point(142, 323);
            txtPurchasePrice.Name = "txtPurchasePrice";
            txtPurchasePrice.Size = new Size(125, 27);
            txtPurchasePrice.TabIndex = 4;
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = SystemColors.Menu;
            txtQuantity.Location = new Point(403, 323);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(125, 27);
            txtQuantity.TabIndex = 5;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(42, 92, 145);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(625, 322);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(155, 29);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAddPart
            // 
            btnAddPart.BackColor = Color.FromArgb(42, 92, 145);
            btnAddPart.FlatStyle = FlatStyle.Flat;
            btnAddPart.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddPart.ForeColor = Color.White;
            btnAddPart.Location = new Point(625, 270);
            btnAddPart.Name = "btnAddPart";
            btnAddPart.Size = new Size(155, 29);
            btnAddPart.TabIndex = 7;
            btnAddPart.Text = "Добавить запчасть";
            btnAddPart.UseVisualStyleBackColor = false;
            btnAddPart.Click += btnAddPart_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 273);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 8;
            label1.Text = "Артикул:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(317, 273);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 9;
            label2.Text = "Название:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 326);
            label3.Name = "label3";
            label3.Size = new Size(106, 20);
            label3.TabIndex = 10;
            label3.Text = "Цена закупки:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 376);
            label4.Name = "label4";
            label4.Size = new Size(115, 20);
            label4.TabIndex = 11;
            label4.Text = "Цена продажи:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(304, 326);
            label5.Name = "label5";
            label5.Size = new Size(93, 20);
            label5.TabIndex = 12;
            label5.Text = "Количество:";
            // 
            // btnDeletePart
            // 
            btnDeletePart.BackColor = Color.FromArgb(42, 92, 145);
            btnDeletePart.FlatStyle = FlatStyle.Flat;
            btnDeletePart.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDeletePart.ForeColor = Color.White;
            btnDeletePart.Location = new Point(625, 376);
            btnDeletePart.Name = "btnDeletePart";
            btnDeletePart.Size = new Size(155, 29);
            btnDeletePart.TabIndex = 13;
            btnDeletePart.Text = "Удалить запчасть";
            btnDeletePart.UseVisualStyleBackColor = false;
            btnDeletePart.Click += btnDeletePart_Click;
            // 
            // Склад
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 251, 247);
            ClientSize = new Size(806, 455);
            Controls.Add(btnDeletePart);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAddPart);
            Controls.Add(btnRefresh);
            Controls.Add(txtQuantity);
            Controls.Add(txtPurchasePrice);
            Controls.Add(txtPartName);
            Controls.Add(txtRetailPrice);
            Controls.Add(txtArticle);
            Controls.Add(dgvParts);
            Name = "Склад";
            Text = "Склад";
            FormClosed += Склад_FormClosed;
            Load += Склад_Load;
            ((System.ComponentModel.ISupportInitialize)dgvParts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvParts;
        private TextBox txtArticle;
        private TextBox txtRetailPrice;
        private TextBox txtPartName;
        private TextBox txtPurchasePrice;
        private TextBox txtQuantity;
        private Button btnRefresh;
        private Button btnAddPart;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button btnDeletePart;
    }
}