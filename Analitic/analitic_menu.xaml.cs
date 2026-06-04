using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BD_P.Analitic
{
    public partial class analitic_menu : Window
    {
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private int selectedHikeId = -1;

        public analitic_menu()
        {
            InitializeComponent();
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

        private void lvHikes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvHikes.SelectedValue != null)
                selectedHikeId = Convert.ToInt32(lvHikes.SelectedValue);
        }

        private void btnBuildGraph_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ComboBoxItem selectedItem = cmbChartType.SelectedItem as ComboBoxItem;
                string chartType = selectedItem?.Content.ToString();

                if (string.IsNullOrEmpty(chartType))
                {
                    MessageBox.Show("Выберите тип графика!", "Внимание",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                List<HikeData> hikeData = LoadHikeDataForCharts();

                if (hikeData.Count == 0)
                {
                    MessageBox.Show("Нет данных для построения графика!", "Внимание",
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                analitic_graphic graphicWindow = new analitic_graphic(hikeData, chartType);
                graphicWindow.Owner = this;
                graphicWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при построении графика: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private List<HikeData> LoadHikeDataForCharts()
        {
            List<HikeData> hikes = new List<HikeData>();

            // Исправленный запрос - получаем данные только из Hikes, Areas, Workers
            // Для радиационных данных используем 0 (заглушку), т.к. структура БД не позволяет их корректно связать
            string query = @"
        SELECT 
            h.ID_Hike,
            ISNULL(a.Name_Area, 'Не указана') AS Territory,
            h.Start_dates,
            h.Start_time,
            h.End_dates,
            h.End_time,
            ISNULL(w.full_name_worker, 'Не указан') AS WorkerName,
            ISNULL(h.Weather, 'Не указано') AS Weather,
            ISNULL(h.Notes, '') AS Notes
        FROM Hikes h
        LEFT JOIN Routes_Area ra ON h.Routes_area = ra.ID_router
        LEFT JOIN Areas a ON ra.Area = a.ID_Area
        LEFT JOIN Workers w ON h.Worker = w.ID_Worker
        ORDER BY h.Start_dates, h.Start_time";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime startDate = reader.GetDateTime(2);
                            DateTime startDateTime = startDate;

                            if (!reader.IsDBNull(3))
                            {
                                try
                                {
                                    string timeStr = reader.GetValue(3).ToString();
                                    if (TimeSpan.TryParse(timeStr, out TimeSpan startTime))
                                    {
                                        startDateTime = startDate.Add(startTime);
                                    }
                                }
                                catch { }
                            }

                            DateTime endDate = reader.GetDateTime(4);
                            DateTime endDateTime = endDate;

                            if (!reader.IsDBNull(5))
                            {
                                try
                                {
                                    string timeStr = reader.GetValue(5).ToString();
                                    if (TimeSpan.TryParse(timeStr, out TimeSpan endTime))
                                    {
                                        endDateTime = endDate.Add(endTime);
                                    }
                                }
                                catch { }
                            }

                            HikeData hike = new HikeData
                            {
                                Id = reader.GetInt32(0),
                                Territory = reader.GetString(1),
                                StartDate = startDateTime,
                                EndDate = endDateTime,
                                FullName = reader.GetString(6),
                                WeatherCondition = reader.GetString(7),
                                Notes = reader.GetString(8),
                                GammaRadiation = 0,  // Заглушка, т.к. нет связи с измерениями
                                ExposureDoseRate = 0 // Заглушка
                            };

                            hikes.Add(hike);
                        }
                    }
                }
            }

            return hikes;
        }
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            BD_P.MainWindow mainWindow = new BD_P.MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            // При закрытии окна ничего не делаем
        }
    }

    public class HikeData
    {
        public int Id { get; set; }
        public string Territory { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string FullName { get; set; }
        public string WeatherCondition { get; set; }
        public string Notes { get; set; }
        public double GammaRadiation { get; set; }
        public double ExposureDoseRate { get; set; }

        public double Duration => (EndDate - StartDate).TotalDays;
        public string DayOfWeek => StartDate.DayOfWeek.ToString();
    }
}