namespace SampleDatabaseWalkthrough
{
    partial class Автомобили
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
            dgvCarsList = new DataGridView();
            groupBox1 = new GroupBox();
            btnAddBrand = new Button();
            txtNewBrand = new TextBox();
            groupBox2 = new GroupBox();
            cmbBrand = new ComboBox();
            btnAddModel = new Button();
            txtNewModel = new TextBox();
            btnBack = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCarsList).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCarsList
            // 
            dgvCarsList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarsList.Location = new Point(12, 12);
            dgvCarsList.Name = "dgvCarsList";
            dgvCarsList.RowHeadersWidth = 51;
            dgvCarsList.Size = new Size(776, 369);
            dgvCarsList.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAddBrand);
            groupBox1.Controls.Add(txtNewBrand);
            groupBox1.Location = new Point(12, 403);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 151);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Добавить новую марку";
            // 
            // btnAddBrand
            // 
            btnAddBrand.BackColor = Color.FromArgb(42, 92, 145);
            btnAddBrand.FlatStyle = FlatStyle.Flat;
            btnAddBrand.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddBrand.ForeColor = Color.White;
            btnAddBrand.Location = new Point(6, 73);
            btnAddBrand.Name = "btnAddBrand";
            btnAddBrand.Size = new Size(140, 29);
            btnAddBrand.TabIndex = 1;
            btnAddBrand.Text = "Добавить марку";
            btnAddBrand.UseVisualStyleBackColor = false;
            btnAddBrand.Click += btnAddBrand_Click;
            // 
            // txtNewBrand
            // 
            txtNewBrand.BackColor = SystemColors.Menu;
            txtNewBrand.Location = new Point(6, 26);
            txtNewBrand.Name = "txtNewBrand";
            txtNewBrand.Size = new Size(140, 27);
            txtNewBrand.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbBrand);
            groupBox2.Controls.Add(btnAddModel);
            groupBox2.Controls.Add(txtNewModel);
            groupBox2.Location = new Point(311, 403);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(289, 151);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Добавить новую модель";
            // 
            // cmbBrand
            // 
            cmbBrand.BackColor = SystemColors.Menu;
            cmbBrand.FormattingEnabled = true;
            cmbBrand.Location = new Point(6, 26);
            cmbBrand.Name = "cmbBrand";
            cmbBrand.Size = new Size(151, 28);
            cmbBrand.TabIndex = 2;
            // 
            // btnAddModel
            // 
            btnAddModel.BackColor = Color.FromArgb(42, 92, 145);
            btnAddModel.FlatStyle = FlatStyle.Flat;
            btnAddModel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddModel.ForeColor = Color.White;
            btnAddModel.Location = new Point(6, 116);
            btnAddModel.Name = "btnAddModel";
            btnAddModel.Size = new Size(151, 29);
            btnAddModel.TabIndex = 1;
            btnAddModel.Text = "Добавить модель";
            btnAddModel.UseVisualStyleBackColor = false;
            btnAddModel.Click += btnAddModel_Click;
            // 
            // txtNewModel
            // 
            txtNewModel.BackColor = SystemColors.Menu;
            txtNewModel.Location = new Point(6, 73);
            txtNewModel.Name = "txtNewModel";
            txtNewModel.Size = new Size(151, 27);
            txtNewModel.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(42, 92, 145);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(662, 519);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(126, 29);
            btnBack.TabIndex = 3;
            btnBack.Text = "Назад в меню";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // Автомобили
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 251, 247);
            ClientSize = new Size(800, 566);
            Controls.Add(btnBack);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dgvCarsList);
            Name = "Автомобили";
            Text = "Автомобили";
            Load += CarsCatalogForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCarsList).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCarsList;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnAddBrand;
        private TextBox txtNewBrand;
        private ComboBox cmbBrand;
        private Button btnAddModel;
        private TextBox txtNewModel;
        private Button btnBack;
    }
}