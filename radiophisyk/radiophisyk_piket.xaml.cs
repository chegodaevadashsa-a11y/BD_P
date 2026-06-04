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

namespace BD_P.radiophisyk
{
    public partial class radiophisyk_piket : Window
    {
        private radiophisyk_menu _menu;
        private radiophisyk_ter _terWindow; // Изменено с radiophisyk_menu на radiophisyk_ter
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private int selectedPiketId = -1;

        public radiophisyk_piket(radiophisyk_ter terWindow = null) // Изменен параметр
        {
            InitializeComponent();
            _terWindow = terWindow;
            LoadPikets();
        }

        private void LoadPikets()
        {
            string query = @"
                SELECT p.ID_piket, p.coordinates, p.measurement, p.ID_Rout_Area,
                       r.ID_router, a.Name_Area AS RouteInfo
                FROM Piket p
                LEFT JOIN Routes_Area r ON p.ID_Rout_Area = r.ID_router
                LEFT JOIN Areas a ON r.Area = a.ID_Area";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    lvPikets.ItemsSource = dt.DefaultView;
                }
            }
        }

        private void lvPikets_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lvPikets.SelectedValue != null)
                selectedPiketId = Convert.ToInt32(lvPikets.SelectedValue);
        }

        private void btnAddData_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddPiketDialog();
            if (dialog.ShowDialog() == true)
                LoadPikets();
        }

        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            if (selectedPiketId == -1)
            {
                MessageBox.Show("Выберите пикет для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить пикет?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                string query = "DELETE FROM Piket WHERE ID_piket = @id";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedPiketId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadPikets();
                selectedPiketId = -1;
                MessageBox.Show("Пикет удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            string[] coords = { "55.75°N 37.62°E", "55.76°N 37.63°E", "55.77°N 37.64°E" };
            string[] measurements = { "0.15 мкЗв/ч", "0.22 мкЗв/ч", "0.18 мкЗв/ч", "0.31 мкЗв/ч" };

            string query = "INSERT INTO Piket (ID_Rout_Area, coordinates, measurement) VALUES (@route, @coords, @meas)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@route", 1);
                    cmd.Parameters.AddWithValue("@coords", coords[rnd.Next(coords.Length)]);
                    cmd.Parameters.AddWithValue("@meas", measurements[rnd.Next(measurements.Length)]);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            LoadPikets();
            MessageBox.Show("Пикет сгенерирован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e) { }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            // Возвращаемся в меню радиофизика
            if (_menu != null)
            {
                _menu.Show();
            }
            else
            {
                // Если ссылка потерялась, создаем новое окно меню
                radiophisyk_menu menu = new radiophisyk_menu();
                menu.Show();
            }
            this.Close();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            if (_terWindow != null) _terWindow.Show();
        }
    }
}