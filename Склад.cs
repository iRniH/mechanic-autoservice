using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SampleDatabaseWalkthrough
{
    // ВАЖНО: Класс теперь называется "Склад", как и ваша форма
    public partial class Склад : Form
    {
        // Ссылка на главную форму (она теперь называется "Главная")
        private Главная _mainForm;

        // Конструктор принимает Главную форму
        public Склад(Главная mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
        }

        private void Склад_Load(object sender, EventArgs e)
        {
            LoadParts();

            // Проверка роли: механик только смотрит
            if (CurrentUser.RoleCode == "mechanic")
            {
                btnAddPart.Enabled = false;
            }
        }

        private void LoadParts()
        {
            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT article AS 'Артикул', part_name AS 'Название', " +
                                 "purchase_price AS 'Цена закупки', retail_price AS 'Цена продажи', " +
                                 "quantity_in_stock AS 'Остаток' FROM parts ORDER BY part_name";

                    using (var adapter = new MySqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // --- ОТЛАДКА ---
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("Внимание: Запрос выполнен, но таблица 'parts' пуста. Добавьте запчасти.");
                        }
                        // -------------

                        dgvParts.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ОШИБКА при загрузке склада:\n" + ex.Message, "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArticle.Text) || string.IsNullOrWhiteSpace(txtPartName.Text))
            {
                MessageBox.Show("Заполните артикул и название!");
                return;
            }

            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO parts (article, part_name, purchase_price, retail_price, quantity_in_stock) " +
                                 "VALUES (@art, @name, @pPrice, @rPrice, @qty)";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@art", txtArticle.Text);
                        cmd.Parameters.AddWithValue("@name", txtPartName.Text);
                        cmd.Parameters.AddWithValue("@pPrice", decimal.Parse(txtPurchasePrice.Text));
                        cmd.Parameters.AddWithValue("@rPrice", decimal.Parse(txtRetailPrice.Text));
                        cmd.Parameters.AddWithValue("@qty", int.Parse(txtQuantity.Text));
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Запчасть добавлена на склад!");
                    LoadParts();
                }
                catch (Exception ex) { MessageBox.Show("Ошибка добавления: " + ex.Message); }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadParts();

        // Возврат на главную форму при закрытии
        private void Склад_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_mainForm != null)
            {
                _mainForm.Show();
            }
        }

        private void btnDeletePart_Click(object sender, EventArgs e)
        {
            // 1. Проверяем, выбрана ли строка в таблице
            if (dgvParts.CurrentRow == null)
            {
                MessageBox.Show("Выберите запчасть из таблицы для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Получаем артикул (так как part_id скрыт, мы ищем по артикулу)
            string article = dgvParts.CurrentRow.Cells["Артикул"].Value.ToString();
            string partName = dgvParts.CurrentRow.Cells["Название"].Value.ToString();

            // 3. Спрашиваем подтверждение
            DialogResult result = MessageBox.Show($"Вы уверены, что хотите удалить запчасть:\n{partName} (Артикул: {article})?",
                                                  "Подтверждение удаления",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (var conn = new DatabaseHelper().GetConnection())
                {
                    try
                    {
                        conn.Open();

                        // 4. Проверяем, используется ли эта запчасть в заказах (order_parts)
                        string checkSql = "SELECT COUNT(*) FROM order_parts op " +
                                          "JOIN parts p ON op.part_id = p.part_id " +
                                          "WHERE p.article = @article";

                        using (var checkCmd = new MySqlCommand(checkSql, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@article", article);
                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (count > 0)
                            {
                                MessageBox.Show("Невозможно удалить запчасть, так как она уже используется в заказах!\n" +
                                                "Сначала удалите её из заказ-нарядов.",
                                                "Ошибка удаления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return; // Прерываем удаление
                            }
                        }

                        // 5. Если не используется - удаляем
                        string deleteSql = "DELETE FROM parts WHERE article = @article";
                        using (var deleteCmd = new MySqlCommand(deleteSql, conn))
                        {
                            deleteCmd.Parameters.AddWithValue("@article", article);
                            deleteCmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Запчасть успешно удалена со склада!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadParts(); // Обновляем таблицу
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}