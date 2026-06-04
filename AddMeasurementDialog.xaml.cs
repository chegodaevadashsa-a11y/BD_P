using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows;

namespace BD_P.Operator_w
{
    public partial class AddMeasurementDialog : Window
    {
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";

        public AddMeasurementDialog()
        {
            InitializeComponent();
            LoadRoutes();
            LoadEquipment();
        }

        private void LoadRoutes()
        {
            try
            {
                string query = @"SELECT r.ID_router, a.Name_Area AS RouteName 
                                FROM Routes_Area r
                                LEFT JOIN Areas a ON r.Area = a.ID_Area
                                ORDER BY a.Name_Area";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        cmbRoute.ItemsSource = dt.DefaultView;
                        cmbRoute.DisplayMemberPath = "RouteName";
                        cmbRoute.SelectedValuePath = "ID_router";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки маршрутов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadEquipment()
        {
            try
            {
                string query = "SELECT ID_Equ, name_equ FROM Equipment ORDER BY name_equ";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        cmbEquipment.ItemsSource = dt.DefaultView;
                        cmbEquipment.DisplayMemberPath = "name_equ";
                        cmbEquipment.SelectedValuePath = "ID_Equ";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки оборудования: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Проверка выбора маршрута
            if (cmbRoute.SelectedValue == null)
            {
                MessageBox.Show("Выберите маршрут!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbRoute.Focus();
                return;
            }

            // Проверка выбора оборудования
            if (cmbEquipment.SelectedValue == null)
            {
                MessageBox.Show("Выберите оборудование!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbEquipment.Focus();
                return;
            }

            // Проверка даты
            if (dpDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату измерения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                dpDate.Focus();
                return;
            }

            // Проверка времени
            if (string.IsNullOrWhiteSpace(txtTime.Text))
            {
                MessageBox.Show("Введите время измерения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTime.Focus();
                return;
            }

            // Проверка плотности гамма-излучения
            if (string.IsNullOrWhiteSpace(txtGammaDensity.Text))
            {
                MessageBox.Show("Введите плотность гамма-излучения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtGammaDensity.Focus();
                return;
            }

            // Проверка мощности дозы
            if (string.IsNullOrWhiteSpace(txtDoseRate.Text))
            {
                MessageBox.Show("Введите мощность дозы!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDoseRate.Focus();
                return;
            }

            try
            {
                // Парсинг времени с поддержкой разных форматов
                TimeSpan time;
                string timeText = txtTime.Text.Trim();

                // Пробуем разные форматы
                if (!TimeSpan.TryParse(timeText, out time))
                {
                    // Пробуем формат HH:MM
                    if (TimeSpan.TryParseExact(timeText, @"hh\:mm", CultureInfo.InvariantCulture, out time))
                    {
                        // Успешно
                    }
                    // Пробуем формат HH:MM:SS
                    else if (TimeSpan.TryParseExact(timeText, @"hh\:mm\:ss", CultureInfo.InvariantCulture, out time))
                    {
                        // Успешно
                    }
                    // Пробуем формат H:MM:SS
                    else if (TimeSpan.TryParseExact(timeText, @"h\:mm\:ss", CultureInfo.InvariantCulture, out time))
                    {
                        // Успешно
                    }
                    else
                    {
                        MessageBox.Show("Неверный формат времени! Используйте форматы: HH:MM, HH:MM:SS (например, 14:30 или 14:30:00)",
                                      "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        txtTime.Focus();
                        return;
                    }
                }

                DateTime date = dpDate.SelectedDate.Value;

                // Парсинг числовых значений с поддержкой разных культур
                double gammaDensity;
                string gammaText = txtGammaDensity.Text.Trim().Replace(',', '.');
                if (!double.TryParse(gammaText, NumberStyles.Any, CultureInfo.InvariantCulture, out gammaDensity))
                {
                    MessageBox.Show("Неверный формат плотности гамма-излучения! Используйте числа (например, 0.15 или 0,15)",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtGammaDensity.Focus();
                    return;
                }

                double doseRate;
                string doseText = txtDoseRate.Text.Trim().Replace(',', '.');
                if (!double.TryParse(doseText, NumberStyles.Any, CultureInfo.InvariantCulture, out doseRate))
                {
                    MessageBox.Show("Неверный формат мощности дозы! Используйте числа (например, 0.08 или 0,08)",
                                  "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtDoseRate.Focus();
                    return;
                }

                string query = @"INSERT INTO Measurements (Routes_area, ID_Equipment, Date_M, Time_m, gamma_radiation_density, exposure_dose_rate, Notes) 
                                 VALUES (@route, @equip, @date, @time, @gamma, @dose, @notes)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@route", Convert.ToInt32(cmbRoute.SelectedValue));
                        cmd.Parameters.AddWithValue("@equip", Convert.ToInt32(cmbEquipment.SelectedValue));
                        cmd.Parameters.AddWithValue("@date", date);
                        cmd.Parameters.AddWithValue("@time", time);
                        cmd.Parameters.AddWithValue("@gamma", gammaDensity);
                        cmd.Parameters.AddWithValue("@dose", doseRate);
                        cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? "" : txtNotes.Text);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Измерение успешно добавлено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}