using System;
using System.Collections.Generic;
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
using System.Data;
using System.Data.SqlClient;

namespace BD_P.Operator_w
{
    public partial class operator_measurement : Window
    {
        private operator_menu _menu;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private int selectedMeasurementId = -1;

        public operator_measurement(operator_menu menu = null)
        {
            InitializeComponent();
            _menu = menu;
            LoadMeasurements();
        }

        private void LoadMeasurements()
        {
            string query = @"
                SELECT m.ID_Measurements, m.Routes_area, m.ID_Equipment, m.Date_M, m.Time_m,
                       m.gamma_radiation_density, m.exposure_dose_rate, m.Notes,
                       e.name_equ AS EquipmentName,
                       r.ID_router, a.Name_Area AS RouteInfo
                FROM Measurements m
                LEFT JOIN Equipment e ON m.ID_Equipment = e.ID_Equ
                LEFT JOIN Routes_Area r ON m.Routes_area = r.ID_router
                LEFT JOIN Areas a ON r.Area = a.ID_Area
                ORDER BY m.Date_M DESC, m.Time_m DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    lvMeasurements.ItemsSource = dt.DefaultView;
                }
            }
        }

        private void lvMeasurements_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lvMeasurements.SelectedValue != null)
                selectedMeasurementId = Convert.ToInt32(lvMeasurements.SelectedValue);
        }

        private void btnAddData_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddMeasurementDialog();
            if (dialog.ShowDialog() == true)
                LoadMeasurements();
        }

        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            if (selectedMeasurementId == -1)
            {
                MessageBox.Show("Выберите измерение для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить измерение?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                string query = "DELETE FROM Measurements WHERE ID_Measurements = @id";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedMeasurementId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadMeasurements();
                selectedMeasurementId = -1;
                MessageBox.Show("Измерение удалено!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            string[] notes = { "Норма", "Превышение", "Фоновое значение", "Требуется проверка" };

            string query = @"INSERT INTO Measurements (Routes_area, ID_Equipment, Date_M, Time_m, gamma_radiation_density, exposure_dose_rate, Notes) 
                             VALUES (@route, @equip, @date, @time, @gamma, @dose, @notes)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@route", 1);
                    cmd.Parameters.AddWithValue("@equip", 1);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.AddDays(-rnd.Next(0, 30)));
                    cmd.Parameters.AddWithValue("@time", TimeSpan.FromHours(rnd.Next(8, 18)));
                    cmd.Parameters.AddWithValue("@gamma", (double)rnd.Next(50, 500) / 100);
                    cmd.Parameters.AddWithValue("@dose", (double)rnd.Next(10, 100) / 100);
                    cmd.Parameters.AddWithValue("@notes", notes[rnd.Next(notes.Length)]);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LoadMeasurements();
            MessageBox.Show("Измерение сгенерировано!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e) { }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (_menu != null) _menu.Show();
            this.Close();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (_menu != null) _menu.Show();
        }
    }
}