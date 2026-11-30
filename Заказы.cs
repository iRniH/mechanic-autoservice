using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1.Cmp;
using System;
using System.Windows.Forms;

namespace SampleDatabaseWalkthrough
{
    public partial class Заказы : Form
    {
        public Заказы()
        {
            InitializeComponent();
        }

        private Главная _mainForm; // Ссылка на главную форму

        public Заказы(Главная mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }

        // При открытии формы
        private void OrderForm_Load(object sender, EventArgs e)
        {
            // 1. Генерируем номер заказа
            txtOrderNumber.Text = GenerateOrderNumber();

            // 2. Загружаем списки в ComboBox
            LoadComboBoxes();
        }

        // Генерация номера вида ZN-20231120-001
        private string GenerateOrderNumber()
        {
            string datePart = DateTime.Now.ToString("yyyyMMdd");
            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();
                // Считаем, сколько заказов создано сегодня
                string query = "SELECT COUNT(*) FROM orders WHERE DATE(created_at) = CURDATE()";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return $"ZN-{datePart}-{(count + 1):D3}";
                }
            }
        }

        // Заполнение ComboBox-ов данными
        private void LoadComboBoxes()
        {
            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();

                // 1. Загружаем клиентов
                string sqlClients = "SELECT client_id, CONCAT(last_name, ' ', first_name) AS name FROM clients";
                using (var cmd = new MySqlCommand(sqlClients, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbClient.Items.Add(new ComboBoxItem
                        {
                            Id = reader.GetInt32("client_id"),
                            Text = reader.GetString("name")
                        });
                    }
                }

                // 2. Загружаем механиков (роль mechanic)
                string sqlMech = "SELECT user_id, full_name FROM users WHERE role_id = 3";
                using (var cmd = new MySqlCommand(sqlMech, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbMechanic.Items.Add(new ComboBoxItem
                        {
                            Id = reader.GetInt32("user_id"),
                            Text = reader.GetString("full_name")
                        });
                    }
                }

                // 3. Загружаем статусы
                string sqlStatus = "SELECT status_id, status_name FROM order_statuses";
                using (var cmd = new MySqlCommand(sqlStatus, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbStatus.Items.Add(new ComboBoxItem
                        {
                            Id = reader.GetInt32("status_id"),
                            Text = reader.GetString("status_name")
                        });
                    }
                }
            }
            // Выбираем первый элемент по умолчанию
            if (cmbClient.Items.Count > 0) cmbClient.SelectedIndex = 0;
            if (cmbMechanic.Items.Count > 0) cmbMechanic.SelectedIndex = 0;
            if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;
        }

        // Событие: при выборе клиента подгружаем ЕГО машины
        private void cmbClient_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClient.SelectedItem == null) return;

            cmbCar.Items.Clear();
            int clientId = ((ComboBoxItem)cmbClient.SelectedItem).Id;

            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();
                // Достаем машины только этого клиента
                string sql = "SELECT c.car_id, CONCAT(b.brand_name, ' ', m.model_name, ' (', c.license_plate, ')') AS car_info " +
                             "FROM cars c " +
                             "JOIN car_models m ON c.model_id = m.model_id " +
                             "JOIN car_brands b ON m.brand_id = b.brand_id " +
                             "WHERE c.client_id = " + clientId;

                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbCar.Items.Add(new ComboBoxItem
                        {
                            Id = reader.GetInt32("car_id"),
                            Text = reader.GetString("car_info")
                        });
                    }
                }
            }
            if (cmbCar.Items.Count > 0) cmbCar.SelectedIndex = 0;
        }

        // Кнопка "Сохранить"
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Проверки на заполненность
            if (cmbClient.SelectedItem == null || cmbCar.SelectedItem == null || cmbMechanic.SelectedItem == null || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int clientId = ((ComboBoxItem)cmbClient.SelectedItem).Id;
            int carId = ((ComboBoxItem)cmbCar.SelectedItem).Id;
            int mechanicId = ((ComboBoxItem)cmbMechanic.SelectedItem).Id;
            int statusId = ((ComboBoxItem)cmbStatus.SelectedItem).Id;
            string orderNum = txtOrderNumber.Text;

            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    // Вставляем заказ в БД
                    string sql = "INSERT INTO orders (order_number, client_id, car_id, status_id, manager_id, mechanic_id, created_at) " +
                                 "VALUES ('" + orderNum + "', " + clientId + ", " + carId + ", " + statusId + ", " + CurrentUser.UserId + ", " + mechanicId + ", NOW())";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Заказ успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Указываем, что всё прошло успешно, чтобы главная форма обновила таблицу
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении заказа: " + ex.Message);
                }
            }
        }

        // Кнопка "Отмена"
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void OrderForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_mainForm != null)
            {
                _mainForm.Show(); // Возвращаем главную форму
            }
        }

        private void cmbCar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }

    // Вспомогательный класс для ComboBox (чтобы хранить ID и отображать текст)
    public class ComboBoxItem
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public override string ToString() => Text;
    }
}