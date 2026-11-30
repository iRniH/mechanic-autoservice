using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SampleDatabaseWalkthrough
{
    public partial class Закупки : Form
    {
        private Главная _mainForm;

        public Закупки(Главная mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }

        private void Закупки_Load(object sender, EventArgs e)
        {
            LoadComboBoxes();
            LoadHistory();
        }

        private void LoadComboBoxes()
        {
            // Очищаем списки перед загрузкой (важно при обновлении)
            cmbSupplier.Items.Clear();
            cmbPart.Items.Clear();

            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();
                // Поставщики
                using (var cmd = new MySqlCommand("SELECT supplier_id, company_name FROM suppliers", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        cmbSupplier.Items.Add(new ComboBoxItem { Id = reader.GetInt32(0), Text = reader.GetString(1) });
                }
                // Запчасти
                using (var cmd = new MySqlCommand("SELECT part_id, CONCAT(part_name, ' (', article, ')') FROM parts", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        cmbPart.Items.Add(new ComboBoxItem { Id = reader.GetInt32(0), Text = reader.GetString(1) });
                }
            }

            if (cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
            if (cmbPart.Items.Count > 0) cmbPart.SelectedIndex = 0;
        }

        private void LoadHistory()
        {
            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();
                string sql = @"SELECT s.supply_date AS 'Дата', sup.company_name AS 'Поставщик', 
                               p.part_name AS 'Запчасть', s.quantity AS 'Кол-во', s.total_cost AS 'Сумма' 
                               FROM supply_orders s
                               JOIN suppliers sup ON s.supplier_id = sup.supplier_id
                               JOIN parts p ON s.part_id = p.part_id
                               ORDER BY s.supply_date DESC";
                using (var adapter = new MySqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvSupplyHistory.DataSource = dt;
                }
            }
        }

        // Кнопка "Оформить поставку"
        private void btnSupply_Click(object sender, EventArgs e)
        {
            if (cmbSupplier.SelectedItem == null || cmbPart.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика и запчасть!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQuantity.Text) || string.IsNullOrWhiteSpace(txtTotalCost.Text))
            {
                MessageBox.Show("Введите количество и сумму!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int supplierId = ((ComboBoxItem)cmbSupplier.SelectedItem).Id;
            int partId = ((ComboBoxItem)cmbPart.SelectedItem).Id;

            int qty;
            decimal cost;
            if (!int.TryParse(txtQuantity.Text, out qty) || !decimal.TryParse(txtTotalCost.Text, out cost))
            {
                MessageBox.Show("Количество и сумма должны быть числами!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // БЕРЕМ ДАТУ ИЗ DATETIMEPICKER (если у вас он называется иначе - замените имя)
            DateTime date = dtpSupplyDate.Value.Date;

            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Записываем поставку в supply_orders
                        string sqlSupply = "INSERT INTO supply_orders (supplier_id, part_id, quantity, supply_date, total_cost) " +
                                           "VALUES (@sup, @part, @qty, @date, @cost)";
                        using (var cmd = new MySqlCommand(sqlSupply, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@sup", supplierId);
                            cmd.Parameters.AddWithValue("@part", partId);
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@date", date);
                            cmd.Parameters.AddWithValue("@cost", cost);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Обновляем остаток на складе (прибавляем пришедшее количество)
                        string sqlUpdate = "UPDATE parts SET quantity_in_stock = quantity_in_stock + @qty WHERE part_id = @part";
                        using (var cmd = new MySqlCommand(sqlUpdate, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@qty", qty);
                            cmd.Parameters.AddWithValue("@part", partId);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Фиксируем транзакцию
                        transaction.Commit();
                        MessageBox.Show("Поставка оформлена, остаток на складе обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Обновляем историю и очищаем поля
                        LoadHistory();
                        txtQuantity.Clear();
                        txtTotalCost.Clear();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Ошибка при оформлении поставки:\n" + ex.Message, "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Закупки_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_mainForm != null) _mainForm.Show();
        }
    }
}