namespace SampleDatabaseWalkthrough
{
    partial class Регистрация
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
            txtRegFullName = new TextBox();
            txtRegLogin = new TextBox();
            txtRegPassword = new TextBox();
            cmbRegRole = new ComboBox();
            btnCancelReg = new Button();
            btnDoRegister = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtRegPhone = new TextBox();
            btnToggleRegPassword = new Button();
            SuspendLayout();
            // 
            // txtRegFullName
            // 
            txtRegFullName.BackColor = SystemColors.Menu;
            txtRegFullName.Location = new Point(154, 172);
            txtRegFullName.Name = "txtRegFullName";
            txtRegFullName.Size = new Size(125, 27);
            txtRegFullName.TabIndex = 0;
            // 
            // txtRegLogin
            // 
            txtRegLogin.BackColor = SystemColors.Menu;
            txtRegLogin.Location = new Point(154, 83);
            txtRegLogin.Name = "txtRegLogin";
            txtRegLogin.Size = new Size(125, 27);
            txtRegLogin.TabIndex = 1;
            // 
            // txtRegPassword
            // 
            txtRegPassword.BackColor = SystemColors.Menu;
            txtRegPassword.Location = new Point(154, 127);
            txtRegPassword.Name = "txtRegPassword";
            txtRegPassword.PasswordChar = '*';
            txtRegPassword.Size = new Size(125, 27);
            txtRegPassword.TabIndex = 2;
            // 
            // cmbRegRole
            // 
            cmbRegRole.BackColor = SystemColors.Menu;
            cmbRegRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegRole.FormattingEnabled = true;
            cmbRegRole.Location = new Point(154, 258);
            cmbRegRole.Name = "cmbRegRole";
            cmbRegRole.Size = new Size(125, 28);
            cmbRegRole.TabIndex = 3;
            // 
            // btnCancelReg
            // 
            btnCancelReg.BackColor = Color.FromArgb(42, 92, 145);
            btnCancelReg.Cursor = Cursors.Hand;
            btnCancelReg.FlatStyle = FlatStyle.Flat;
            btnCancelReg.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancelReg.ForeColor = Color.White;
            btnCancelReg.Location = new Point(233, 305);
            btnCancelReg.Name = "btnCancelReg";
            btnCancelReg.Size = new Size(102, 29);
            btnCancelReg.TabIndex = 4;
            btnCancelReg.Text = "Отмена";
            btnCancelReg.UseVisualStyleBackColor = false;
            btnCancelReg.Click += btnCancelReg_Click;
            // 
            // btnDoRegister
            // 
            btnDoRegister.BackColor = Color.FromArgb(42, 92, 145);
            btnDoRegister.Cursor = Cursors.Hand;
            btnDoRegister.FlatStyle = FlatStyle.Flat;
            btnDoRegister.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDoRegister.ForeColor = Color.White;
            btnDoRegister.Location = new Point(35, 305);
            btnDoRegister.Name = "btnDoRegister";
            btnDoRegister.Size = new Size(176, 29);
            btnDoRegister.TabIndex = 5;
            btnDoRegister.Text = "Зарегистрироваться";
            btnDoRegister.UseVisualStyleBackColor = false;
            btnDoRegister.Click += btnDoRegister_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(71, 86);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 6;
            label1.Text = "Логин:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(61, 130);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 7;
            label2.Text = "Пароль:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(81, 179);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 8;
            label3.Text = "ФИО:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(81, 261);
            label4.Name = "label4";
            label4.Size = new Size(45, 20);
            label4.TabIndex = 9;
            label4.Text = "Роль:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(253, 251, 247);
            label5.Location = new Point(91, 34);
            label5.Name = "label5";
            label5.Size = new Size(233, 20);
            label5.TabIndex = 10;
            label5.Text = "Регистрация нового сотрудника";
            label5.TextAlign = ContentAlignment.TopCenter;
            label5.Click += label5_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(54, 218);
            label6.Name = "label6";
            label6.Size = new Size(72, 20);
            label6.TabIndex = 11;
            label6.Text = "Телефон:";
            // 
            // txtRegPhone
            // 
            txtRegPhone.BackColor = SystemColors.Menu;
            txtRegPhone.Location = new Point(154, 215);
            txtRegPhone.Name = "txtRegPhone";
            txtRegPhone.Size = new Size(125, 27);
            txtRegPhone.TabIndex = 12;
            // 
            // btnToggleRegPassword
            // 
            btnToggleRegPassword.FlatStyle = FlatStyle.Flat;
            btnToggleRegPassword.Font = new Font("Segoe UI Emoji", 6F);
            btnToggleRegPassword.Location = new Point(255, 127);
            btnToggleRegPassword.Name = "btnToggleRegPassword";
            btnToggleRegPassword.Size = new Size(24, 27);
            btnToggleRegPassword.TabIndex = 13;
            btnToggleRegPassword.Text = "👁";
            btnToggleRegPassword.UseVisualStyleBackColor = true;
            btnToggleRegPassword.Click += btnTogglePassword_Click;
            // 
            // Регистрация
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(253, 251, 247);
            ClientSize = new Size(401, 407);
            Controls.Add(btnToggleRegPassword);
            Controls.Add(txtRegPhone);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnDoRegister);
            Controls.Add(btnCancelReg);
            Controls.Add(cmbRegRole);
            Controls.Add(txtRegPassword);
            Controls.Add(txtRegLogin);
            Controls.Add(txtRegFullName);
            Name = "Регистрация";
            Text = "Регистрация";
            Load += RegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtRegFullName;
        private TextBox txtRegLogin;
        private TextBox txtRegPassword;
        private ComboBox cmbRegRole;
        private Button btnCancelReg;
        private Button btnDoRegister;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtRegPhone;
        private Button btnToggleRegPassword;
    }
}