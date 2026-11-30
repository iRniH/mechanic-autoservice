using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SampleDatabaseWalkthrough
{
    public partial class Автомобили : Form
    {
        private Главная _mainForm; // Ссылка на главную форму

        // Конструктор, принимающий главную форму
        public Автомобили(Главная mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }

        private void CarsCatalogForm_Load(object sender, EventArgs e)
        {
            LoadBrands(); // Загружаем марки в ComboBox
            LoadModels(); // Загружаем таблицу
        }

        // Загрузка марок в ComboBox
        private void LoadBrands()
        {
            cmbBrand.Items.Clear();
            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();
                string sql = "SELECT brand_id, brand_name FROM car_brands ORDER BY brand_name";
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbBrand.Items.Add(new ComboBoxItem
                        {
                            Id = Convert.ToInt32(reader["brand_id"]),
                            Text = reader["brand_name"].ToString()
                        });
                    }
                }
            }
            if (cmbBrand.Items.Count > 0) cmbBrand.SelectedIndex = 0;
        }

        // Загрузка моделей в таблицу
        private void LoadModels()
        {
            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT b.brand_name AS 'Марка', m.model_name AS 'Модель' FROM car_models m JOIN car_brands b ON m.brand_id = b.brand_id ORDER BY b.brand_name, m.model_name";
                    using (var adapter = new MySqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvCarsList.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки моделей: " + ex.Message);
                }
            }
        }

        // Кнопка "Добавить марку"
        private void btnAddBrand_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewBrand.Text))
            {
                MessageBox.Show("Введите название марки!");
                return;
            }

            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO car_brands (brand_name) VALUES ('" + txtNewBrand.Text + "')";
                    using (var cmd = new MySqlCommand(sql, conn)) cmd.ExecuteNonQuery();

                    MessageBox.Show("Марка добавлена!");
                    txtNewBrand.Clear();
                    LoadBrands(); // Обновляем ComboBox
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: возможно, такая марка уже есть. " + ex.Message);
                }
            }
        }

        // Кнопка "Добавить модель"
        private void btnAddModel_Click(object sender, EventArgs e)
        {
            if (cmbBrand.SelectedItem == null || string.IsNullOrWhiteSpace(txtNewModel.Text))
            {
                MessageBox.Show("Выберите марку и введите название модели!");
                return;
            }

            int brandId = ((ComboBoxItem)cmbBrand.SelectedItem).Id;

            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO car_models (brand_id, model_name) VALUES (" + brandId + ", '" + txtNewModel.Text + "')";
                    using (var cmd = new MySqlCommand(sql, conn)) cmd.ExecuteNonQuery();

                    MessageBox.Show("Модель добавлена!");
                    txtNewModel.Clear();
                    LoadModels(); // Обновляем таблицу
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: возможно, такая модель уже есть. " + ex.Message);
                }
            }
        }

        // Закрытие формы (возврат в главное меню)
        private void btnBack_Click(object sender, EventArgs e)
        {
            // 1. Показываем главную форму
            if (_mainForm != null)
            {
                _mainForm.Show();
            }

            // 2. Закрываем текущую форму (справочник)
            this.Close();
        }
    }
}