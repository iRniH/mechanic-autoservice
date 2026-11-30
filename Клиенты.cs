using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SampleDatabaseWalkthrough
{
    public partial class Клиенты : Form
    {
        private Главная _mainForm;

        public Клиенты(Главная mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }

        // Загрузка формы
        private void Клиенты_Load(object sender, EventArgs e)
        {
            LoadClients();
            LoadCarModels();

            if (cmbCarModel.Items.Count > 0)
            {
                cmbCarModel.Items.Insert(0, new ComboBoxItem { Id = 0, Text = "--- Выберите модель ---" });
                cmbCarModel.SelectedIndex = 0;
            }
        }

        // Загрузка списка клиентов (с расшифровкой телефона)
        private void LoadClients()
        {
            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT client_id, last_name AS 'Фамилия', first_name AS 'Имя', " +
                                 "middle_name AS 'Отчество', phone AS 'Телефон', email AS 'Email' " +
                                 "FROM clients ORDER BY last_name";

                    using (var adapter = new MySqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // РАСШИФРОВЫВАЕМ ТЕЛЕФОНЫ ПЕРЕД ПОКАЗОМ
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["Телефон"] != DBNull.Value)
                            {
                                string encrypted = row["Телефон"].ToString();
                                row["Телефон"] = CryptoHelper.Decrypt(encrypted);
                            }
                        }

                        dgvClients.DataSource = dt;

                        if (dgvClients.Columns["client_id"] != null)
                            dgvClients.Columns["client_id"].Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
                }
            }
        }

        // Загрузка моделей для добавления авто
        private void LoadCarModels()
        {
            cmbCarModel.Items.Clear();
            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();
                string sql = "SELECT m.model_id, CONCAT(b.brand_name, ' ', m.model_name) AS full_name " +
                             "FROM car_models m JOIN car_brands b ON m.brand_id = b.brand_id ORDER BY b.brand_name";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbCarModel.Items.Add(new ComboBoxItem
                        {
                            Id = reader.GetInt32("model_id"),
                            Text = reader.GetString("full_name")
                        });
                    }
                }
            }
        }

        // Кнопка "Добавить клиента" (с шифрованием телефона)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Фамилия и Телефон обязательны для заполнения!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка на наличие @ и точки
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
                {
                    MessageBox.Show("Введите корректный Email! Пример: user@mail.ru", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }
            }

            // ШИФРУЕМ ТЕЛЕФОН ПЕРЕД СОХРАНЕНИЕМ
            string encryptedPhone = CryptoHelper.Encrypt(txtPhone.Text);

            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO clients (last_name, first_name, middle_name, phone, email) " +
                                 "VALUES (@ln, @fn, @mn, @ph, @em)";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ln", txtLastName.Text);
                        cmd.Parameters.AddWithValue("@fn", txtFirstName.Text);
                        cmd.Parameters.AddWithValue("@mn", txtMiddleName.Text);
                        cmd.Parameters.AddWithValue("@ph", encryptedPhone); // <-- Зашифровано
                        cmd.Parameters.AddWithValue("@em", txtEmail.Text);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Клиент успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtLastName.Clear();
                    txtFirstName.Clear();
                    txtMiddleName.Clear();
                    txtPhone.Clear();
                    txtEmail.Clear();

                    LoadClients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Кнопка "Добавить авто"
        private void btnAddCar_Click(object sender, EventArgs e)
        {
            if (dgvClients.CurrentRow == null)
            {
                MessageBox.Show("Сначала выберите клиента в таблице!");
                return;
            }
            if (cmbCarModel.SelectedIndex <= 0)
            {
                MessageBox.Show("Выберите модель автомобиля!");
                return;
            }

            int clientId = Convert.ToInt32(dgvClients.CurrentRow.Cells["client_id"].Value);
            int modelId = ((ComboBoxItem)cmbCarModel.SelectedItem).Id;
            string licensePlate = txtLicensePlate.Text;
            string vin = txtVin.Text;

            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO cars (client_id, model_id, license_plate, vin) " +
                                 "VALUES (@cid, @mid, @lp, @vin)";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cid", clientId);
                        cmd.Parameters.AddWithValue("@mid", modelId);
                        cmd.Parameters.AddWithValue("@lp", licensePlate);
                        cmd.Parameters.AddWithValue("@vin", vin);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Автомобиль успешно добавлен клиенту!");
                    txtLicensePlate.Clear();
                    txtVin.Clear();
                    cmbCarModel.SelectedIndex = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка добавления авто: " + ex.Message);
                }
            }
        }

        // Возврат на главную форму при закрытии
        private void Клиенты_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_mainForm != null) _mainForm.Show();
        }
    }
}