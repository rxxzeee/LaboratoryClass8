using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace LaboratoryClass8
{
    public partial class Form1 : Form
    {
        private string dbFileName = "Passengers.db";
        private string connectionString;

        public Form1()
        {
            InitializeComponent();
            connectionString = $"Data Source={dbFileName};Version=3;";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeDatabase();
            LoadData();
        }

        // Автоматичне створення бази та заповнення 5 записами
        private void InitializeDatabase()
        {
            if (!File.Exists(dbFileName))
            {
                SQLiteConnection.CreateFile(dbFileName);

                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string createTableQuery = @"
                        CREATE TABLE Passengers (
                            Code INTEGER PRIMARY KEY AUTOINCREMENT,
                            FullName TEXT NOT NULL,
                            Departure TEXT NOT NULL,
                            Destination TEXT NOT NULL,
                            TravelDate TEXT NOT NULL,
                            TravelTime TEXT NOT NULL,
                            Carriage INTEGER NOT NULL,
                            Seat INTEGER NOT NULL,
                            HasLuggage INTEGER NOT NULL
                        )";

                    using (SQLiteCommand cmd = new SQLiteCommand(createTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string insertDataQuery = @"
                        INSERT INTO Passengers (FullName, Departure, Destination, TravelDate, TravelTime, Carriage, Seat, HasLuggage) VALUES 
                        ('Шевченко Тарас Григорович', 'Київ', 'Львів', '2026-05-10', '08:30:00', 5, 12, 1),
                        ('Франко Іван Якович', 'Львів', 'Одеса', '2026-05-11', '14:15:00', 3, 24, 1),
                        ('Леся Українка', 'Київ', 'Харків', '2026-05-12', '09:00:00', 1, 5, 0),
                        ('Коцюбинський Михайло Михайлович', 'Вінниця', 'Чернігів', '2026-05-13', '18:45:00', 7, 34, 1),
                        ('Сковорода Григорій Савич', 'Полтава', 'Київ', '2026-05-14', '07:20:00', 2, 11, 0)";

                    using (SQLiteCommand cmd = new SQLiteCommand(insertDataQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        // Завантаження даних у таблицю
        private void LoadData()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                string query = "SELECT * FROM Passengers";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                DataTable dt = new DataTable();

                try
                {
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка завантаження даних: " + ex.Message);
                }
            }
        }

        // Перенесення даних з обраного рядка у поля
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];

                txtCode.Text = row.Cells["Code"].Value.ToString();
                txtFullName.Text = row.Cells["FullName"].Value.ToString();
                txtDeparture.Text = row.Cells["Departure"].Value.ToString();
                txtDestination.Text = row.Cells["Destination"].Value.ToString();

                if (DateTime.TryParse(row.Cells["TravelDate"].Value.ToString(), out DateTime date))
                    dtpDate.Value = date;

                if (TimeSpan.TryParse(row.Cells["TravelTime"].Value.ToString(), out TimeSpan time))
                    dtpTime.Value = DateTime.Today.Add(time);

                txtCarriage.Text = row.Cells["Carriage"].Value.ToString();
                txtSeat.Text = row.Cells["Seat"].Value.ToString();
                chkHasLuggage.Checked = Convert.ToInt32(row.Cells["HasLuggage"].Value) == 1;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                string query = @"INSERT INTO Passengers (FullName, Departure, Destination, TravelDate, TravelTime, Carriage, Seat, HasLuggage) 
                                 VALUES (@FullName, @Departure, @Destination, @TravelDate, @TravelTime, @Carriage, @Seat, @HasLuggage)";

                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                AddParameters(cmd);
                ExecuteQuery(cmd, "Запис успішно додано!");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBox.Show("Оберіть запис для оновлення!");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                string query = @"UPDATE Passengers SET 
                                 FullName=@FullName, Departure=@Departure, Destination=@Destination, 
                                 TravelDate=@TravelDate, TravelTime=@TravelTime, Carriage=@Carriage, 
                                 Seat=@Seat, HasLuggage=@HasLuggage 
                                 WHERE Code=@Code";

                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                AddParameters(cmd);
                cmd.Parameters.AddWithValue("@Code", txtCode.Text);

                ExecuteQuery(cmd, "Запис успішно оновлено!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCode.Text))
            {
                MessageBox.Show("Оберіть запис для видалення!");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                string query = "DELETE FROM Passengers WHERE Code=@Code";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@Code", txtCode.Text);

                ExecuteQuery(cmd, "Запис успішно видалено!");
                ClearFields();
            }
        }

        private void AddParameters(SQLiteCommand cmd)
        {
            cmd.Parameters.AddWithValue("@FullName", txtFullName.Text);
            cmd.Parameters.AddWithValue("@Departure", txtDeparture.Text);
            cmd.Parameters.AddWithValue("@Destination", txtDestination.Text);
            cmd.Parameters.AddWithValue("@TravelDate", dtpDate.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@TravelTime", dtpTime.Value.ToString("HH:mm:ss"));

            // Перевірка, щоб програма не падала, якщо ввели текст замість цифр у вагон/місце
            int.TryParse(txtCarriage.Text, out int carriage);
            int.TryParse(txtSeat.Text, out int seat);

            cmd.Parameters.AddWithValue("@Carriage", carriage);
            cmd.Parameters.AddWithValue("@Seat", seat);
            cmd.Parameters.AddWithValue("@HasLuggage", chkHasLuggage.Checked ? 1 : 0);
        }

        private void ExecuteQuery(SQLiteCommand cmd, string successMessage)
        {
            try
            {
                cmd.Connection.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show(successMessage);
                LoadData(); // Оновлюємо грід
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtCode.Clear();
            txtFullName.Clear();
            txtDeparture.Clear();
            txtDestination.Clear();
            txtCarriage.Clear();
            txtSeat.Clear();
            chkHasLuggage.Checked = false;
        }
    }
}