using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SampleDatabaseWalkthrough
{
    public partial class Главная : Form
    {
        public Главная()
        {
            InitializeComponent();
        }

        // При открытии главной формы
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Настраиваем заголовок окна
            this.Text = $"Автосервис Механик - {CurrentUser.FullName} ({CurrentUser.RoleCode})";

            // Настраиваем права доступа
            if (CurrentUser.RoleCode == "mechanic")
            {

            }

            // Загружаем все заказы при старте
            LoadOrders("");
        }

        // Метод загрузки заказов с фильтрацией
        private void LoadOrders(string searchText)
        {
            using (var conn = new DatabaseHelper().GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM vw_orders_full";

                    // Если есть текст для поиска, добавляем фильтр
                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        sql += " WHERE client_name LIKE CONCAT('%', @search, '%') OR order_number LIKE CONCAT('%', @search, '%')";
                    }

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(searchText))
                        {
                            cmd.Parameters.AddWithValue("@search", searchText);
                        }

                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvOrders.DataSource = dt;

                            // Оформление таблицы
                            if (dgvOrders.Columns["order_id"] != null) dgvOrders.Columns["order_id"].Visible = false;
                            if (dgvOrders.Columns["client_phone"] != null) dgvOrders.Columns["client_phone"].Visible = false;

                            if (dgvOrders.Columns["order_number"] != null) dgvOrders.Columns["order_number"].HeaderText = "Номер заказа";
                            if (dgvOrders.Columns["client_name"] != null) dgvOrders.Columns["client_name"].HeaderText = "Клиент";
                            if (dgvOrders.Columns["car_brand"] != null) dgvOrders.Columns["car_brand"].HeaderText = "Марка";
                            if (dgvOrders.Columns["car_model"] != null) dgvOrders.Columns["car_model"].HeaderText = "Модель";
                            if (dgvOrders.Columns["license_plate"] != null) dgvOrders.Columns["license_plate"].HeaderText = "Госномер";
                            if (dgvOrders.Columns["status_name"] != null) dgvOrders.Columns["status_name"].HeaderText = "Статус";
                            if (dgvOrders.Columns["manager_name"] != null) dgvOrders.Columns["manager_name"].HeaderText = "Принял";
                            if (dgvOrders.Columns["mechanic_name"] != null) dgvOrders.Columns["mechanic_name"].HeaderText = "Механик";
                            if (dgvOrders.Columns["created_at"] != null) dgvOrders.Columns["created_at"].HeaderText = "Дата";
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Кнопка "Найти"
        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadOrders(txtSearch.Text);
        }

        // Кнопка "Обновить"
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadOrders("");
        }

        // --- НАВИГАЦИЯ ---

        // Меню: Заказы -> Новый заказ
        private void создатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Заказы orderForm = new Заказы(this);
            this.Hide();
            if (orderForm.ShowDialog() == DialogResult.OK)
            {
                LoadOrders(""); // Обновляем таблицу, если заказ создан
            }
        }

        // Меню: Справочники -> Клиенты
        private void клиентыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Клиенты clientForm = new Клиенты(this);
            this.Hide();
            clientForm.ShowDialog();
        }

        // Меню: Справочники -> Сотрудники
        private void сотрудникиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Сотрудники empForm = new Сотрудники(this);
            this.Hide();
            empForm.ShowDialog();
        }

        // Меню: Файл -> Сменить пользователя
        private void сменитьПользователяToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из аккаунта?",
                                                  "Смена пользователя",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Сбрасываем текущего пользователя
                CurrentUser.UserId = 0;
                CurrentUser.FullName = null;
                CurrentUser.RoleCode = null;

                // Открываем форму входа и закрываем главную
                Вход loginForm = new Вход();
                loginForm.Show();
                this.Close();
            }
        }

        // Меню: Файл -> Выход
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // --- ПЕЧАТЬ ---

        // Кнопка "Печать заказа"
        private void btnPrintOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrders.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ из таблицы для печати!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            printDialog1.Document = printDocument1;
            if (printDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        // Отрисовка страницы (привязано к событию printDocument1_PrintPage_1)
        private void printDocument1_PrintPage_1(object sender, PrintPageEventArgs e)
        {
            // Получаем ID заказа из выделенной строки таблицы
            if (dgvOrders.CurrentRow == null) return;
            int orderId = Convert.ToInt32(dgvOrders.CurrentRow.Cells["order_id"].Value);
            string orderNumber = dgvOrders.CurrentRow.Cells["order_number"].Value.ToString();

            Font fontTitle = new Font("Arial", 18, FontStyle.Bold);
            Font fontHeader = new Font("Arial", 12, FontStyle.Bold);
            Font fontText = new Font("Arial", 11);
            Brush brush = Brushes.Black;

            int y = 50;
            int x = 50;

            // Заголовок
            e.Graphics.DrawString("АВТОСЕРВИС «МЕХАНИК»", fontTitle, brush, x, y); y += 40;
            e.Graphics.DrawString("Заказ-наряд № " + orderNumber, fontHeader, brush, x, y); y += 30;
            e.Graphics.DrawLine(Pens.Black, x, y, 750, y); y += 20;

            // Данные из БД
            using (var conn = new DatabaseHelper().GetConnection())
            {
                conn.Open();
                string sql = "SELECT * FROM vw_orders_full WHERE order_id = " + orderId;
                using (var cmd = new MySqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        e.Graphics.DrawString("Клиент: " + reader["client_name"].ToString(), fontText, brush, x, y); y += 25;
                        e.Graphics.DrawString("Телефон: " + reader["client_phone"].ToString(), fontText, brush, x, y); y += 25;
                        e.Graphics.DrawString("Автомобиль: " + reader["car_brand"].ToString() + " " + reader["car_model"].ToString(), fontText, brush, x, y); y += 25;
                        e.Graphics.DrawString("Госномер: " + reader["license_plate"].ToString(), fontText, brush, x, y); y += 25;
                        e.Graphics.DrawString("Статус: " + reader["status_name"].ToString(), fontText, brush, x, y); y += 25;
                        e.Graphics.DrawString("Принял: " + reader["manager_name"].ToString(), fontText, brush, x, y); y += 25;
                        e.Graphics.DrawString("Механик: " + reader["mechanic_name"].ToString(), fontText, brush, x, y); y += 25;
                        e.Graphics.DrawString("Дата: " + reader["created_at"].ToString(), fontText, brush, x, y); y += 40;
                    }
                }
            }

            // Подписи
            e.Graphics.DrawLine(Pens.Black, x, y, 750, y); y += 20;
            e.Graphics.DrawString("Подпись мастера: ____________________", fontText, brush, x, y);
            e.Graphics.DrawString("Подпись клиента: ____________________", fontText, brush, 450, y);
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void автомобилиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Проверка прав: только админ и менеджер могут менять справочник
            if (CurrentUser.RoleCode == "mechanic")
            {
                MessageBox.Show("У вас нет прав на редактирование справочника автомобилей!", "Доступ запрещен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Автомобили carsForm = new Автомобили(this);
            this.Hide();
            carsForm.ShowDialog();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (dgvOrders.Rows.Count == 0)
            {
                MessageBox.Show("В таблице нет данных для экспорта!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Открываем диалоговое окно для сохранения файла
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            sfd.FileName = "Заказы_Автосервис_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 2. Записываем данные в файл с разделителем ';' (чтобы Excel правильно открыл русские буквы)
                    using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                    {
                        // Заголовки столбцов
                        for (int i = 0; i < dgvOrders.Columns.Count; i++)
                        {
                            sw.Write(dgvOrders.Columns[i].HeaderText);
                            if (i < dgvOrders.Columns.Count - 1) sw.Write(";");
                        }
                        sw.WriteLine();

                        // Данные строк
                        foreach (DataGridViewRow row in dgvOrders.Rows)
                        {
                            if (!row.IsNewRow) // Пропускаем пустую последнюю строку
                            {
                                for (int i = 0; i < dgvOrders.Columns.Count; i++)
                                {
                                    string cellValue = row.Cells[i].Value != null ? row.Cells[i].Value.ToString() : "";

                                    // Если в тексте есть точки с запятой, кавычки или переносы строк, оборачиваем в кавычки
                                    if (cellValue.Contains(";") || cellValue.Contains("\"") || cellValue.Contains("\n"))
                                    {
                                        cellValue = "\"" + cellValue.Replace("\"", "\"\"") + "\"";
                                    }

                                    sw.Write(cellValue);
                                    if (i < dgvOrders.Columns.Count - 1) sw.Write(";");
                                }
                                sw.WriteLine();
                            }
                        }
                    }
                    MessageBox.Show("Данные успешно экспортированы!\nФайл: " + sfd.FileName, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void складToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Проверка прав: механикам вход запрещен
            if (CurrentUser.RoleCode == "mechanic")
            {
                MessageBox.Show("Доступ только для администраторов и мастеров!", "Доступ запрещен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Создаем форму "Склад" и передаем ей ссылку на текущую (Главную) форму
            Склад warehouseForm = new Склад(this);

            // Скрываем главную форму и открываем склад
            this.Hide();
            warehouseForm.ShowDialog();
        }

        private void заказыToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Проверка прав: механикам вход запрещен
            if (CurrentUser.RoleCode == "mechanic")
            {
                MessageBox.Show("Доступ только для администраторов и мастеров!", "Доступ запрещен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Создаем форму "Закупки" и передаем ей ссылку на главную форму
            Закупки supplyForm = new Закупки(this);

            // Скрываем главную форму и открываем закупки
            this.Hide();
            supplyForm.ShowDialog();
        }
    }
}