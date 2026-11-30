using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SampleDatabaseWalkthrough
{
    public partial class Сотрудники : Form
    {
        public Сотрудники()
        {
            InitializeComponent();
        }

        private Главная _mainForm;

        public Сотрудники(Главная mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }

        private void EmployeesForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();

            // Проверка роли: только администратор может удалять сотрудников
            if (CurrentUser.RoleCode != "admin")
            {
                btnDeleteEmployee.Enabled = false;
                btnDeleteEmployee.Text = "Удалять может только админ";
            }
        }

        private void LoadEmployees()
        {
            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    // Запрос с JOIN, чтобы вместо role_id показать название роли
                    string sql = @"SELECT u.user_id, u.full_name AS 'ФИО', u.login AS 'Логин', 
                                   r.role_name AS 'Роль', u.phone AS 'Телефон' 
                                   FROM users u 
                                   JOIN roles r ON u.role_id = r.role_id 
                                   ORDER BY u.user_id";

                    using (var adapter = new MySqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvEmployees.DataSource = dt;

                        // Скрываем ID, он нужен только программно
                        if (dgvEmployees.Columns["user_id"] != null)
                            dgvEmployees.Columns["user_id"].Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message);
                }
            }
        }

        // Кнопка "Удалить сотрудника"
        private void btnDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.CurrentRow == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Дополнительная проверка на администратора
            if (CurrentUser.RoleCode != "admin")
            {
                MessageBox.Show("У вас нет прав на удаление сотрудников!", "Доступ запрещен", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int userId = Convert.ToInt32(dgvEmployees.CurrentRow.Cells["user_id"].Value);
            string userName = dgvEmployees.CurrentRow.Cells["ФИО"].Value.ToString();

            // Запрещаем удалять самого себя
            if (userId == CurrentUser.UserId)
            {
                MessageBox.Show("Вы не можете удалить самого себя!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show($"Вы уверены, что хотите удалить сотрудника {userName}?",
                                                  "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (var conn = new DatabaseHelper().GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string sql = "DELETE FROM users WHERE user_id = " + userId;
                        using (var cmd = new MySqlCommand(sql, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Сотрудник удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEmployees(); // Обновляем таблицу
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void EmployeesForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_mainForm != null)
            {
                _mainForm.Show();
            }
        }
    }
}