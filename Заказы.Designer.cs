namespace SampleDatabaseWalkthrough
{
    partial class Заказы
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
            txtOrderNumber = new TextBox();
            cmbClient = new ComboBox();
            cmbMechanic = new ComboBox();
            btnSave = new Button();
            cmbCar = new ComboBox();
            cmbStatus = new ComboBox();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // txtOrderNumber
            // 
            txtOrderNumber.BackColor = SystemColors.Menu;
            txtOrderNumber.Location = new Point(14, 16);
            txtOrderNumber.Margin = new Padding(3, 4, 3, 4);
            txtOrderNumber.Name = "txtOrderNumber";
            txtOrderNumber.ReadOnly = true;
            txtOrderNumber.Size = new Size(138, 27);
            txtOrderNumber.TabIndex = 0;
            txtOrderNumber.Text = "Номер заказа";
            // 
            // cmbClient
            // 
            cmbClient.BackColor = SystemColors.Menu;
            cmbClient.FormattingEnabled = true;
            cmbClient.Location = new Point(14, 72);
            cmbClient.Margin = new Padding(3, 4, 3, 4);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(138, 28);
            cmbClient.TabIndex = 1;
            cmbClient.Tag = "";
            cmbClient.Text = "Клиент";
            cmbClient.SelectedIndexChanged += cmbClient_SelectedIndexChanged;
            // 
            // cmbMechanic
            // 
            cmbMechanic.BackColor = SystemColors.Menu;
            cmbMechanic.FormattingEnabled = true;
            cmbMechanic.Location = new Point(183, 72);
            cmbMechanic.Margin = new Padding(3, 4, 3, 4);
            cmbMechanic.Name = "cmbMechanic";
            cmbMechanic.Size = new Size(138, 28);
            cmbMechanic.TabIndex = 2;
            cmbMechanic.Text = "Механик";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(42, 92, 145);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(183, 16);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(138, 31);
            btnSave.TabIndex = 3;
            btnSave.Text = "Сохранить заказ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // cmbCar
            // 
            cmbCar.BackColor = SystemColors.Menu;
            cmbCar.FormattingEnabled = true;
            cmbCar.Location = new Point(350, 72);
            cmbCar.Margin = new Padding(3, 4, 3, 4);
            cmbCar.Name = "cmbCar";
            cmbCar.Size = new Size(138, 28);
            cmbCar.TabIndex = 4;
            cmbCar.Text = "Автомобиль";
            cmbCar.SelectedIndexChanged += cmbCar_SelectedIndexChanged;
            // 
            // cmbStatus
            // 
            cmbStatus.BackColor = SystemColors.Menu;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(514, 72);
            cmbStatus.Margin = new Padding(3, 4, 3, 4);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(138, 28);
            cmbStatus.TabIndex = 5;
            cmbStatus.Text = "Статус";
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(42, 92, 145);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(350, 15);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(138, 31);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // Заказы
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 251, 247);
            ClientSize = new Size(697, 235);
            Controls.Add(btnCancel);
            Controls.Add(cmbStatus);
            Controls.Add(cmbCar);
            Controls.Add(btnSave);
            Controls.Add(cmbMechanic);
            Controls.Add(cmbClient);
            Controls.Add(txtOrderNumber);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            Name = "Заказы";
            Text = "Заказы";
            FormClosed += OrderForm_FormClosed;
            Load += OrderForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtOrderNumber;
        private ComboBox cmbClient;
        private ComboBox cmbMechanic;
        private Button btnSave;
        private ComboBox cmbCar;
        private ComboBox cmbStatus;
        private Button btnCancel;
    }
}