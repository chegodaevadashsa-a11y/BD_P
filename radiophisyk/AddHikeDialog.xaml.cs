using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace BD_P.radiophisyk
{
    public partial class AddHikeDialog : Window
    {
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";

        public AddHikeDialog()
        {
            InitializeComponent();
            LoadAreas();
            LoadWorkers();
            LoadRoutes();
        }

        private void LoadAreas()
        {
            try
            {
                string query = "SELECT ID_Area, Name_Area FROM Areas ORDER BY Name_Area";
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }

                dt.Columns.Add("DisplayText", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["ID_Area"]);
                    string name = row["Name_Area"].ToString();
                    row["DisplayText"] = $"[{id}] {name}";
                }

                cmbArea.ItemsSource = dt.DefaultView;
                cmbArea.DisplayMemberPath = "DisplayText";
                cmbArea.SelectedValuePath = "ID_Area";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки территорий: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadWorkers()
        {
            try
            {
                string query = @"SELECT ID_Worker, full_name_worker, post_worker 
                                FROM Workers 
                                ORDER BY full_name_worker";
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }

                dt.Columns.Add("DisplayText", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    string name = row["full_name_worker"].ToString();
                    string post = row["post_worker"].ToString();
                    row["DisplayText"] = $"{name} ({post})";
                }

                cmbWorker.ItemsSource = dt.DefaultView;
                cmbWorker.DisplayMemberPath = "DisplayText";
                cmbWorker.SelectedValuePath = "ID_Worker";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки работников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadRoutes()
        {
            try
            {
                string query = @"SELECT r.ID_router, a.ID_Area, a.Name_Area AS RouteName 
                                FROM Routes_Area r
                                LEFT JOIN Areas a ON r.Area = a.ID_Area
                                ORDER BY a.Name_Area";
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }

                dt.Columns.Add("DisplayText", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    int? areaId = row["ID_Area"] != DBNull.Value ? Convert.ToInt32(row["ID_Area"]) : (int?)null;
                    string routeName = row["RouteName"].ToString();

                    if (areaId.HasValue)
                    {
                        row["DisplayText"] = $"[ID:{row["ID_router"]}] [{areaId}] {routeName}";
                    }
                    else
                    {
                        row["DisplayText"] = $"[ID:{row["ID_router"]}] {routeName}";
                    }
                }

                cmbRoute.ItemsSource = dt.DefaultView;
                cmbRoute.DisplayMemberPath = "DisplayText";
                cmbRoute.SelectedValuePath = "ID_router";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки маршрутов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка обязательных полей
                if (cmbArea.SelectedValue == null)
                {
                    MessageBox.Show("Выберите территорию!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (dpStartDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату старта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtStartTime.Text))
                {
                    MessageBox.Show("Введите время старта!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (dpEndDate.SelectedDate == null)
                {
                    MessageBox.Show("Выберите дату окончания!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEndTime.Text))
                {
                    MessageBox.Show("Введите время окончания!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                TimeSpan startTime = TimeSpan.Parse(txtStartTime.Text);
                TimeSpan endTime = TimeSpan.Parse(txtEndTime.Text);
                DateTime startDate = dpStartDate.SelectedDate.Value;
                DateTime endDate = dpEndDate.SelectedDate.Value;
                string weather = (cmbWeather.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не указано";

                // Получаем ID маршрута (если выбран) или создаем новый
                int routeId;
                if (cmbRoute.SelectedValue != null)
                {
                    routeId = Convert.ToInt32(cmbRoute.SelectedValue);
                }
                else
                {
                    // Создаем новый маршрут в Routes_Area
                    string insertRoute = "INSERT INTO Routes_Area (Area, Coordinates) VALUES (@area, NULL); SELECT SCOPE_IDENTITY();";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(insertRoute, conn))
                        {
                            cmd.Parameters.AddWithValue("@area", Convert.ToInt32(cmbArea.SelectedValue));
                            conn.Open();
                            routeId = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }
                }

                // Сохраняем поход
                string query = @"INSERT INTO Hikes (Routes_area, Start_dates, Start_time, End_dates, End_time, Worker, Weather, Notes) 
                                 VALUES (@route, @startDate, @startTime, @endDate, @endTime, @worker, @weather, @notes)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@route", routeId);
                        cmd.Parameters.AddWithValue("@startDate", startDate);
                        cmd.Parameters.AddWithValue("@startTime", startTime);
                        cmd.Parameters.AddWithValue("@endDate", endDate);
                        cmd.Parameters.AddWithValue("@endTime", endTime);
                        cmd.Parameters.AddWithValue("@worker", cmbWorker.SelectedValue != null ? Convert.ToInt32(cmbWorker.SelectedValue) : (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@weather", weather);
                        cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? "" : txtNotes.Text);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Поход успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Неверный формат времени! Используйте HH:MM:SS (например, 09:00:00)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}