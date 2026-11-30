using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SampleDatabaseWalkthrough
{
    public partial class Вход : Form
    {
        public Вход()
        {
            InitializeComponent();
            txtLogin.Clear();     // Очищаем поле логина
            txtPassword.Clear();  // Очищаем поле пароля
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sqlUser = "SELECT user_id, full_name, role_id, password_hash, password_salt FROM users WHERE login = '" + txtLogin.Text + "'";

                    using (var cmdUser = new MySqlCommand(sqlUser, conn))
                    {
                        using (var readerUser = cmdUser.ExecuteReader())
                        {
                            if (readerUser.Read())
                            {
                                string storedHash = readerUser["password_hash"].ToString();
                                string storedSalt = readerUser["password_salt"].ToString();

                                if (PasswordHasher.VerifyPassword(txtPassword.Text, storedHash, storedSalt))
                                {
                                    CurrentUser.UserId = Convert.ToInt32(readerUser["user_id"]);
                                    CurrentUser.FullName = readerUser["full_name"].ToString();
                                    int roleId = Convert.ToInt32(readerUser["role_id"]);
                                    readerUser.Close();

                                    string sqlRole = "SELECT role_code FROM roles WHERE role_id = " + roleId;
                                    using (var cmdRole = new MySqlCommand(sqlRole, conn))
                                    {
                                        CurrentUser.RoleCode = cmdRole.ExecuteScalar()?.ToString() ?? "unknown";
                                    }

                                    Главная main = new Главная();
                                    main.Show();
                                    this.Hide();
                                }
                                else
                                {
                                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при работе с БД: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Регистрация regForm = new Регистрация();

            regForm.ShowDialog();
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '*')
            {
                txtPassword.PasswordChar = '\0'; // Показываем
                btnTogglePassword.Text = "🔒"; // Меняем на замок
            }
            else
            {
                txtPassword.PasswordChar = '*'; // Скрываем
                btnTogglePassword.Text = "👁"; // Меняем на глаз
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}