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
    public partial class AddPiketDialog : Window
    {
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";

        public AddPiketDialog()
        {
            InitializeComponent();
            LoadRoutes();
        }

        private void LoadRoutes()
        {
            string query = @"SELECT r.ID_router, a.Name_Area AS RouteName 
                            FROM Routes_Area r
                            LEFT JOIN Areas a ON r.Area = a.ID_Area";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    cmbRoute.ItemsSource = dt.DefaultView;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbRoute.SelectedValue == null)
            {
                MessageBox.Show("Выберите маршрут!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCoordinates.Text))
            {
                MessageBox.Show("Введите координаты!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMeasurement.Text))
            {
                MessageBox.Show("Введите измерения!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                string query = "INSERT INTO Piket (ID_Rout_Area, coordinates, measurement) VALUES (@route, @coords, @meas)";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@route", Convert.ToInt32(cmbRoute.SelectedValue));
                        cmd.Parameters.AddWithValue("@coords", txtCoordinates.Text);
                        cmd.Parameters.AddWithValue("@meas", txtMeasurement.Text);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Пикет успешно добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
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