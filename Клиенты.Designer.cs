namespace SampleDatabaseWalkthrough
{
    partial class Клиенты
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
            dgvClients = new DataGridView();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            btnAddClient = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnDelete = new Button();
            groupBox1 = new GroupBox();
            btnAddCar = new Button();
            txtVin = new TextBox();
            txtLicensePlate = new TextBox();
            cmbCarModel = new ComboBox();
            txtMiddleName = new TextBox();
            label4 = new Label();
            txtEmail = new TextBox();
            label5 = new Label();
            txtPhone = new MaskedTextBox();
            ((System.ComponentModel.ISupportInitialize)dgvClients).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvClients
            // 
            dgvClients.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClients.Location = new Point(29, 18);
            dgvClients.Margin = new Padding(3, 5, 3, 5);
            dgvClients.Name = "dgvClients";
            dgvClients.RowHeadersWidth = 51;
            dgvClients.Size = new Size(1161, 413);
            dgvClients.TabIndex = 0;
            // 
            // txtLastName
            // 
            txtLastName.BackColor = SystemColors.Menu;
            txtLastName.Location = new Point(322, 467);
            txtLastName.Margin = new Padding(3, 5, 3, 5);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(128, 30);
            txtLastName.TabIndex = 1;
            // 
            // txtFirstName
            // 
            txtFirstName.BackColor = SystemColors.Menu;
            txtFirstName.Location = new Point(83, 467);
            txtFirstName.Margin = new Padding(3, 5, 3, 5);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(128, 30);
            txtFirstName.TabIndex = 2;
            // 
            // btnAddClient
            // 
            btnAddClient.BackColor = Color.FromArgb(42, 92, 145);
            btnAddClient.Cursor = Cursors.Hand;
            btnAddClient.FlatStyle = FlatStyle.Flat;
            btnAddClient.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddClient.ForeColor = Color.White;
            btnAddClient.Location = new Point(29, 616);
            btnAddClient.Margin = new Padding(3, 5, 3, 5);
            btnAddClient.Name = "btnAddClient";
            btnAddClient.Size = new Size(182, 36);
            btnAddClient.TabIndex = 4;
            btnAddClient.Text = "Добавить клиента";
            btnAddClient.UseVisualStyleBackColor = false;
            btnAddClient.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(29, 470);
            label1.Name = "label1";
            label1.Size = new Size(48, 23);
            label1.TabIndex = 5;
            label1.Text = "Имя:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(231, 470);
            label2.Name = "label2";
            label2.Size = new Size(85, 23);
            label2.TabIndex = 6;
            label2.Text = "Фамилия:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(234, 538);
            label3.Name = "label3";
            label3.Size = new Size(82, 23);
            label3.TabIndex = 7;
            label3.Text = "Телефон:";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(42, 92, 145);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(234, 616);
            btnDelete.Margin = new Padding(3, 5, 3, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(163, 36);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Удалить клиента";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAddCar);
            groupBox1.Controls.Add(txtVin);
            groupBox1.Controls.Add(txtLicensePlate);
            groupBox1.Controls.Add(cmbCarModel);
            groupBox1.Location = new Point(749, 465);
            groupBox1.Margin = new Padding(3, 5, 3, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 5, 3, 5);
            groupBox1.Size = new Size(441, 263);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Добавить машину клиенту";
            // 
            // btnAddCar
            // 
            btnAddCar.BackColor = Color.FromArgb(42, 92, 145);
            btnAddCar.Cursor = Cursors.Hand;
            btnAddCar.FlatStyle = FlatStyle.Flat;
            btnAddCar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddCar.ForeColor = Color.White;
            btnAddCar.Location = new Point(20, 151);
            btnAddCar.Margin = new Padding(3, 5, 3, 5);
            btnAddCar.Name = "btnAddCar";
            btnAddCar.Size = new Size(128, 36);
            btnAddCar.TabIndex = 3;
            btnAddCar.Text = "Добавить авто";
            btnAddCar.UseVisualStyleBackColor = false;
            btnAddCar.Click += btnAddCar_Click;
            // 
            // txtVin
            // 
            txtVin.BackColor = SystemColors.Menu;
            txtVin.Location = new Point(20, 92);
            txtVin.Margin = new Padding(3, 5, 3, 5);
            txtVin.Name = "txtVin";
            txtVin.Size = new Size(128, 30);
            txtVin.TabIndex = 2;
            txtVin.Text = "VIN-код";
            // 
            // txtLicensePlate
            // 
            txtLicensePlate.BackColor = SystemColors.Menu;
            txtLicensePlate.Location = new Point(20, 33);
            txtLicensePlate.Margin = new Padding(3, 5, 3, 5);
            txtLicensePlate.Name = "txtLicensePlate";
            txtLicensePlate.Size = new Size(128, 30);
            txtLicensePlate.TabIndex = 1;
            txtLicensePlate.Text = "Госномер";
            // 
            // cmbCarModel
            // 
            cmbCarModel.BackColor = SystemColors.Menu;
            cmbCarModel.FormattingEnabled = true;
            cmbCarModel.Location = new Point(180, 33);
            cmbCarModel.Margin = new Padding(3, 5, 3, 5);
            cmbCarModel.Name = "cmbCarModel";
            cmbCarModel.Size = new Size(155, 31);
            cmbCarModel.TabIndex = 0;
            cmbCarModel.Text = "Модель";
            // 
            // txtMiddleName
            // 
            txtMiddleName.BackColor = SystemColors.Menu;
            txtMiddleName.Location = new Point(560, 465);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(125, 30);
            txtMiddleName.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(467, 468);
            label4.Name = "label4";
            label4.Size = new Size(87, 23);
            label4.TabIndex = 11;
            label4.Text = "Отчество:";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = SystemColors.Menu;
            txtEmail.Location = new Point(83, 535);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(128, 30);
            txtEmail.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 538);
            label5.Name = "label5";
            label5.Size = new Size(55, 23);
            label5.TabIndex = 13;
            label5.Text = "Email:";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = SystemColors.Menu;
            txtPhone.Location = new Point(322, 535);
            txtPhone.Mask = "+7(000) 000-00-00";
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(128, 30);
            txtPhone.TabIndex = 14;
            // 
            // Клиенты
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 251, 247);
            ClientSize = new Size(1225, 792);
            Controls.Add(txtPhone);
            Controls.Add(label5);
            Controls.Add(txtEmail);
            Controls.Add(label4);
            Controls.Add(txtMiddleName);
            Controls.Add(groupBox1);
            Controls.Add(btnDelete);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnAddClient);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(dgvClients);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 5, 3, 5);
            Name = "Клиенты";
            Text = "Клиенты";
            FormClosed += Клиенты_FormClosed;
            Load += Клиенты_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClients).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvClients;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Button btnAddClient;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnDelete;
        private GroupBox groupBox1;
        private Button btnAddCar;
        private TextBox txtVin;
        private TextBox txtLicensePlate;
        private ComboBox cmbCarModel;
        private TextBox txtMiddleName;
        private Label label4;
        private TextBox txtEmail;
        private Label label5;
        private MaskedTextBox txtPhone;
    }
}