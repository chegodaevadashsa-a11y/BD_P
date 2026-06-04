using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows;

namespace BD_P.radiophisyk
{
    public partial class radiophisyk_pohod : Window
    {
        private radiophisyk_menu _menu;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private int selectedHikeId = -1;

        public radiophisyk_pohod(radiophisyk_menu menu = null)
        {
            InitializeComponent();
            _menu = menu;
            LoadHikes();
        }

        private void LoadHikes()
        {
            try
            {
                string query = @"
                    SELECT 
                        h.ID_Hike,
                        ISNULL(a.ID_Area, 0) AS ID_Area,
                        ISNULL(a.Name_Area, 'Не указана') AS AreaName,
                        CASE 
                            WHEN a.ID_Area IS NOT NULL THEN CONCAT('[', a.ID_Area, '] ', a.Name_Area)
                            ELSE 'Не указана'
                        END AS TerritoryDisplay,
                        h.Start_dates,
                        h.Start_time,
                        h.End_dates,
                        h.End_time,
                        ISNULL(h.Weather, 'Не указано') AS Weather,
                        ISNULL(h.Notes, '') AS Notes,
                        ISNULL(w.full_name_worker, 'Не указан') AS WorkerName,
                        CONCAT(CAST(h.Start_dates AS VARCHAR), ' ', CAST(h.Start_time AS VARCHAR)) AS StartDateTime,
                        CONCAT(CAST(h.End_dates AS VARCHAR), ' ', CAST(h.End_time AS VARCHAR)) AS EndDateTime
                    FROM Hikes h
                    LEFT JOIN Routes_Area ra ON h.Routes_area = ra.ID_router
                    LEFT JOIN Areas a ON ra.Area = a.ID_Area
                    LEFT JOIN Workers w ON h.Worker = w.ID_Worker
                    ORDER BY h.Start_dates DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        lvHikes.ItemsSource = dt.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void lvHikes_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lvHikes.SelectedValue != null)
                selectedHikeId = Convert.ToInt32(lvHikes.SelectedValue);
        }

        private void btnAddData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new AddHikeDialog();
                if (dialog.ShowDialog() == true)
                    LoadHikes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (selectedHikeId == -1)
                {
                    MessageBox.Show("Выберите поход для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (MessageBox.Show("Удалить поход?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    string query = "DELETE FROM Hikes WHERE ID_Hike = @id";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedHikeId);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadHikes();
                    selectedHikeId = -1;
                    MessageBox.Show("Поход удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Random rnd = new Random();
                string[] weather = { "Солнечно", "Облачно", "Дождь", "Туман", "Ветрено", "Снег" };

                // Получаем список существующих маршрутов (ID_router из Routes_Area)
                List<int> routeIds = new List<int>();
                string getRoutesQuery = "SELECT ID_router FROM Routes_Area";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(getRoutesQuery, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                routeIds.Add(reader.GetInt32(0));
                            }
                        }
                    }
                }

                if (routeIds.Count == 0)
                {
                    // Если нет маршрутов, создаем новый
                    string insertRouteQuery = @"
                        INSERT INTO Routes_Area (Area, Coordinates) 
                        VALUES (1, NULL);
                        SELECT SCOPE_IDENTITY();";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(insertRouteQuery, conn))
                        {
                            int newRouteId = Convert.ToInt32(cmd.ExecuteScalar());
                            routeIds.Add(newRouteId);
                        }
                    }
                }

                // Получаем список работников
                List<int> workerIds = new List<int>();
                string getWorkersQuery = "SELECT ID_Worker FROM Workers";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(getWorkersQuery, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                workerIds.Add(reader.GetInt32(0));
                            }
                        }
                    }
                }

                if (workerIds.Count == 0)
                {
                    MessageBox.Show("Нет доступных работников! Сначала добавьте работников.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                int randomRouteId = routeIds[rnd.Next(routeIds.Count)];
                int randomWorkerId = workerIds[rnd.Next(workerIds.Count)];

                // Генерируем даты
                DateTime startDate = DateTime.Now.AddDays(-rnd.Next(1, 30));
                DateTime endDate = DateTime.Now;

                // Генерируем время
                int startHour = rnd.Next(8, 18);
                int startMinute = rnd.Next(0, 60);
                int startSecond = rnd.Next(0, 60);

                int endHour = rnd.Next(12, 20);
                int endMinute = rnd.Next(0, 60);
                int endSecond = rnd.Next(0, 60);

                TimeSpan startTime = new TimeSpan(startHour, startMinute, startSecond);
                TimeSpan endTime = new TimeSpan(endHour, endMinute, endSecond);

                string query = @"INSERT INTO Hikes (Routes_area, Start_dates, Start_time, End_dates, End_time, Worker, Weather, Notes) 
                                 VALUES (@route, @startDate, @startTime, @endDate, @endTime, @worker, @weather, @notes)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@route", randomRouteId);
                        cmd.Parameters.AddWithValue("@startDate", startDate);
                        cmd.Parameters.AddWithValue("@startTime", startTime);
                        cmd.Parameters.AddWithValue("@endDate", endDate);
                        cmd.Parameters.AddWithValue("@endTime", endTime);
                        cmd.Parameters.AddWithValue("@worker", randomWorkerId);
                        cmd.Parameters.AddWithValue("@weather", weather[rnd.Next(weather.Length)]);
                        cmd.Parameters.AddWithValue("@notes", "Сгенерированный поход");

                        cmd.ExecuteNonQuery();
                    }
                }

                LoadHikes();
                MessageBox.Show("Поход успешно сгенерирован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Метод сохранения (если нужен)
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_menu != null)
                {
                    _menu.Show();
                }
                else
                {
                    radiophisyk_menu menu = new radiophisyk_menu();
                    menu.Show();
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (_menu != null) _menu.Show();
        }
    }
}