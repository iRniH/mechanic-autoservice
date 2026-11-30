using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SampleDatabaseWalkthrough
{
    public partial class Регистрация : Form
    {
        public Регистрация()
        {
            InitializeComponent();
        }

        // Загрузка формы: заполняем ComboBox ролями из БД
        private void RegisterForm_Load(object sender, EventArgs e)
        {
            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT role_id, role_name FROM roles";
                    using (var cmd = new MySqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbRegRole.Items.Add(new ComboBoxItem
                            {
                                Id = Convert.ToInt32(reader["role_id"]),
                                Text = reader["role_name"].ToString()
                            });
                        }
                    }
                    if (cmbRegRole.Items.Count > 0) cmbRegRole.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки ролей: " + ex.Message);
                }
            }
        }

        // Кнопка "Зарегистрироваться"
        private void btnDoRegister_Click(object sender, EventArgs e)
        {
            // 1. Проверка на заполнение всех полей (включая телефон)
            if (string.IsNullOrWhiteSpace(txtRegFullName.Text) ||
                string.IsNullOrWhiteSpace(txtRegLogin.Text) ||
                string.IsNullOrWhiteSpace(txtRegPassword.Text) ||
                string.IsNullOrWhiteSpace(txtRegPhone.Text))
            {
                MessageBox.Show("Заполните ФИО, Логин, Пароль и Телефон!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRegRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int roleId = ((ComboBoxItem)cmbRegRole.SelectedItem).Id;

            // 2. Хешируем пароль
            var result = PasswordHasher.HashPassword(txtRegPassword.Text);

            // 3. Сохраняем в БД
            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();

                    // Проверка уникальности логина
                    string checkSql = "SELECT COUNT(*) FROM users WHERE login = '" + txtRegLogin.Text + "'";
                    using (var checkCmd = new MySqlCommand(checkSql, conn))
                    {
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Вставка нового пользователя (добавлена колонка phone)
                    string sql = "INSERT INTO users (full_name, login, password_hash, password_salt, phone, role_id) " +
                                 "VALUES ('" + txtRegFullName.Text + "', '" + txtRegLogin.Text + "', '" + result.hash + "', '" + result.salt + "', '" + txtRegPhone.Text + "', " + roleId + ")";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Сотрудник успешно зарегистрирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при регистрации: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Кнопка "Отмена"
        private void btnCancelReg_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            if (txtRegPassword.PasswordChar == '*')
            {
                txtRegPassword.PasswordChar = '\0'; // Показываем пароль
                btnToggleRegPassword.Text = "🔒";   // Меняем иконку на замок
            }
            else
            {
                txtRegPassword.PasswordChar = '*';  // Скрываем пароль звездочками
                btnToggleRegPassword.Text = "👁";   // Меняем иконку обратно на глаз
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
    }
}