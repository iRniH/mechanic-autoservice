namespace SampleDatabaseWalkthrough
{
    partial class Закупки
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
            cmbSupplier = new ComboBox();
            cmbPart = new ComboBox();
            txtQuantity = new TextBox();
            txtTotalCost = new TextBox();
            dtpSupplyDate = new DateTimePicker();
            button1 = new Button();
            dgvSupplyHistory = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSupplyHistory).BeginInit();
            SuspendLayout();
            // 
            // cmbSupplier
            // 
            cmbSupplier.BackColor = SystemColors.Menu;
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(149, 37);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(151, 28);
            cmbSupplier.TabIndex = 0;
            // 
            // cmbPart
            // 
            cmbPart.BackColor = SystemColors.Menu;
            cmbPart.FormattingEnabled = true;
            cmbPart.Location = new Point(149, 85);
            cmbPart.Name = "cmbPart";
            cmbPart.Size = new Size(151, 28);
            cmbPart.TabIndex = 1;
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = SystemColors.Menu;
            txtQuantity.Location = new Point(149, 132);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(151, 27);
            txtQuantity.TabIndex = 2;
            // 
            // txtTotalCost
            // 
            txtTotalCost.BackColor = SystemColors.Menu;
            txtTotalCost.Location = new Point(149, 176);
            txtTotalCost.Name = "txtTotalCost";
            txtTotalCost.Size = new Size(151, 27);
            txtTotalCost.TabIndex = 3;
            // 
            // dtpSupplyDate
            // 
            dtpSupplyDate.Location = new Point(469, 35);
            dtpSupplyDate.Name = "dtpSupplyDate";
            dtpSupplyDate.Size = new Size(250, 27);
            dtpSupplyDate.TabIndex = 4;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(42, 92, 145);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.White;
            button1.Location = new Point(469, 79);
            button1.Name = "button1";
            button1.Size = new Size(176, 29);
            button1.TabIndex = 5;
            button1.Text = "Оформить поставку";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnSupply_Click;
            // 
            // dgvSupplyHistory
            // 
            dgvSupplyHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSupplyHistory.Location = new Point(27, 238);
            dgvSupplyHistory.Name = "dgvSupplyHistory";
            dgvSupplyHistory.RowHeadersWidth = 51;
            dgvSupplyHistory.Size = new Size(692, 188);
            dgvSupplyHistory.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(54, 40);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 7;
            label1.Text = "Поставщик:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(69, 88);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 8;
            label2.Text = "Запчасть:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 135);
            label3.Name = "label3";
            label3.Size = new Size(93, 20);
            label3.TabIndex = 9;
            label3.Text = "Количество:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 179);
            label4.Name = "label4";
            label4.Size = new Size(116, 20);
            label4.TabIndex = 10;
            label4.Text = "Сумма закупки:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(352, 40);
            label5.Name = "label5";
            label5.Size = new Size(111, 20);
            label5.TabIndex = 11;
            label5.Text = "Дата поставки:";
            // 
            // Закупки
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 251, 247);
            ClientSize = new Size(745, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvSupplyHistory);
            Controls.Add(button1);
            Controls.Add(dtpSupplyDate);
            Controls.Add(txtTotalCost);
            Controls.Add(txtQuantity);
            Controls.Add(cmbPart);
            Controls.Add(cmbSupplier);
            Name = "Закупки";
            Text = "Закупки";
            FormClosed += Закупки_FormClosed;
            Load += Закупки_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSupplyHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbSupplier;
        private ComboBox cmbPart;
        private TextBox txtQuantity;
        private TextBox txtTotalCost;
        private DateTimePicker dtpSupplyDate;
        private Button button1;
        private DataGridView dgvSupplyHistory;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}