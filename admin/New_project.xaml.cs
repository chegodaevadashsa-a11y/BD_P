using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BD_P.admin
{
    public partial class New_project : Window
    {
        private All_projects _allProjectsWindow;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";

        public New_project(All_projects allProjectsWindow)
        {
            InitializeComponent();
            _allProjectsWindow = allProjectsWindow;
            LoadClients();
            LoadHikes();
        }

        private void LoadClients()
        {
            try
            {
                string query = "SELECT ID_Client, full_name_clients, Company FROM Clients ORDER BY ID_Client";
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }
                cmbClient.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadHikes()
        {
            try
            {
                string query = @"
                    SELECT h.ID_Hike, h.Start_dates, h.Start_time, h.Routes_area, 
                           w.full_name_worker AS WorkerName
                    FROM Hikes h
                    LEFT JOIN Workers w ON h.Worker = w.ID_Worker
                    ORDER BY h.Start_dates DESC";

                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }

                // Добавляем отображаемый текст
                dt.Columns.Add("DisplayText", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    string hikeId = row["ID_Hike"].ToString();
                    string startDate = row["Start_dates"] != DBNull.Value ? Convert.ToDateTime(row["Start_dates"]).ToShortDateString() : "—";
                    string route = row["Routes_area"] != DBNull.Value ? row["Routes_area"].ToString() : "—";
                    row["DisplayText"] = $"ID: {hikeId} | {startDate} | Маршрут: {route}";
                }

                cmbHike.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки походов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Проверка выбора клиента
            if (cmbClient.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbClient.Focus();
                return;
            }

            // Проверка выбора похода
            if (cmbHike.SelectedValue == null)
            {
                MessageBox.Show("Выберите поход!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbHike.Focus();
                return;
            }

            // Проверка дат
            if (dpStartDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату начала!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                dpStartDate.Focus();
                return;
            }

            if (dpEndDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату окончания!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                dpEndDate.Focus();
                return;
            }

            // Проверка, что дата окончания не раньше даты начала
            if (dpEndDate.SelectedDate < dpStartDate.SelectedDate)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int clientId = Convert.ToInt32(cmbClient.SelectedValue);
                int hikeId = Convert.ToInt32(cmbHike.SelectedValue);
                DateTime startDate = dpStartDate.SelectedDate.Value;
                DateTime endDate = dpEndDate.SelectedDate.Value;
                string description = string.IsNullOrWhiteSpace(txtDescription.Text) ? "" : txtDescription.Text;

                string query = @"
                    INSERT INTO Projects (ID_Client, ID_Hike, Start_dates, End_dates, Descriptions) 
                    VALUES (@clientId, @hikeId, @startDate, @endDate, @description)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@clientId", clientId);
                        cmd.Parameters.AddWithValue("@hikeId", hikeId);
                        cmd.Parameters.AddWithValue("@startDate", startDate);
                        cmd.Parameters.AddWithValue("@endDate", endDate);
                        cmd.Parameters.AddWithValue("@description", description);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Проект успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                _allProjectsWindow?.RefreshProjects();
                _allProjectsWindow?.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении проекта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            _allProjectsWindow?.Show();
            this.Close();
        }

        private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                btnAdd_Click(sender, e);
            }
        }
    }
}