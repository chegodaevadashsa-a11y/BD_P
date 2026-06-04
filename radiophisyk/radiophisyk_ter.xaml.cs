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
using BD_P.Operator_w;

namespace BD_P.radiophisyk
{
    public partial class radiophisyk_ter : Window
    {
        private radiophisyk_menu _menu;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private DataTable currentData;
        private int selectedAreaId = -1;

        public radiophisyk_ter(radiophisyk_menu menu = null)
        {
            InitializeComponent();
            _menu = menu;
            LoadAreas();
        }

        private void LoadAreas()
        {
            try
            {
                string query = @"
                    SELECT a.ID_Area, a.Name_Area, a.Coordinates_borders,
                           c.Coordinates AS BorderCoordinates,
                           c.Notes_Point
                    FROM Areas a
                    LEFT JOIN coordinates_cornes_area c ON a.Coordinates_borders = c.ID_Point";

                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }

                dt.Columns.Add("CoordinatesInfo", typeof(string));
                dt.Columns.Add("CornersInfo", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    row["CoordinatesInfo"] = row["BorderCoordinates"] != DBNull.Value ? row["BorderCoordinates"].ToString() : "—";

                    int areaId = Convert.ToInt32(row["ID_Area"]);
                    row["CornersInfo"] = GetCornersInfo(areaId);
                }

                lvAreas.ItemsSource = dt.DefaultView;
                currentData = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetCornersInfo(int areaId)
        {
            string query = @"
                SELECT STRING_AGG(c.Coordinates, '; ') AS AllCoordinates
                FROM coordinates_characteristic_points c
                JOIN Routes_Area r ON c.ID_char_point = r.Coordinates
                WHERE r.Area = @areaId";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@areaId", areaId);
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    string coords = result != null ? result.ToString() : "—";
                    return string.IsNullOrEmpty(coords) ? "—" : coords;
                }
            }
        }

        private void lvAreas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lvAreas.SelectedValue != null)
            {
                selectedAreaId = Convert.ToInt32(lvAreas.SelectedValue);
            }
        }

        private void btnAddData_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new AddAreaDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                LoadAreas();
            }
        }

        private void btnDeleteData_Click(object sender, RoutedEventArgs e)
        {
            if (selectedAreaId == -1)
            {
                MessageBox.Show("Выберите территорию для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить территорию ID {selectedAreaId}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (var trans = conn.BeginTransaction())
                        {
                            string deleteRoutes = "DELETE FROM Routes_Area WHERE Area = @id";
                            using (var cmd = new SqlCommand(deleteRoutes, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@id", selectedAreaId);
                                cmd.ExecuteNonQuery();
                            }

                            string deleteArea = "DELETE FROM Areas WHERE ID_Area = @id";
                            using (var cmd = new SqlCommand(deleteArea, conn, trans))
                            {
                                cmd.Parameters.AddWithValue("@id", selectedAreaId);
                                cmd.ExecuteNonQuery();
                            }

                            trans.Commit();
                        }
                    }
                    LoadAreas();
                    selectedAreaId = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            string[] areaNames = { "Северная зона", "Южная зона", "Центральная зона", "Восточная зона", "Западная зона" };
            string[] coordinates = { "55°45'N 37°37'E", "55°46'N 37°38'E", "55°47'N 37°39'E", "55°48'N 37°40'E" };

            int pointId = AddCoordinatesPoint(coordinates[rnd.Next(coordinates.Length)], "Граница территории");

            string query = "INSERT INTO Areas (Name_Area, Coordinates_borders) VALUES (@name, @borders); SELECT SCOPE_IDENTITY();";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", areaNames[rnd.Next(areaNames.Length)]);
                    cmd.Parameters.AddWithValue("@borders", pointId);
                    conn.Open();
                    cmd.ExecuteScalar();
                }
            }
            LoadAreas();
            MessageBox.Show("Территория сгенерирована!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private int AddCoordinatesPoint(string coords, string notes)
        {
            string query = "INSERT INTO coordinates_cornes_area (Coordinates, Notes_Point) VALUES (@coords, @notes); SELECT SCOPE_IDENTITY();";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@coords", coords);
                    cmd.Parameters.AddWithValue("@notes", notes);
                    conn.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnPiket_Click(object sender, RoutedEventArgs e)
        {
            radiophisyk_piket piketWindow = new radiophisyk_piket(this);
            piketWindow.Show();
            this.Hide();
        }

        private void btnMeasurements_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно измерений оператора
            operator_measurement measurementWindow = new operator_measurement();
            measurementWindow.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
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

        private void Window_Closed(object sender, EventArgs e)
        {
            if (_menu != null) _menu.Show();
        }
    }
}