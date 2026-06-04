using System;
using System.Data.SqlClient;
using System.Windows;

namespace BD_P.radiophisyk
{
    public partial class AddAreaDialog : Window
    {
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";

        public AddAreaDialog()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAreaName.Text))
            {
                MessageBox.Show("Введите название территории!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBorderCoordinates.Text))
            {
                MessageBox.Show("Введите координаты границ!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        // 1. Добавляем координаты границ в таблицу coordinates_cornes_area
                        string insertCoords = @"INSERT INTO coordinates_cornes_area (Coordinates, Notes_Point) 
                                                VALUES (@coords, @notes); SELECT SCOPE_IDENTITY();";
                        int pointId;
                        using (SqlCommand cmd = new SqlCommand(insertCoords, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@coords", txtBorderCoordinates.Text);
                            cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? "Границы территории" : txtNotes.Text);
                            pointId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Добавляем территорию
                        string insertArea = @"INSERT INTO Areas (Name_Area, Coordinates_borders) 
                                              VALUES (@name, @borders); SELECT SCOPE_IDENTITY();";
                        int areaId;
                        using (SqlCommand cmd = new SqlCommand(insertArea, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@name", txtAreaName.Text);
                            cmd.Parameters.AddWithValue("@borders", pointId);
                            areaId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 3. Добавляем маршрут для территории
                        string insertRoute = @"INSERT INTO Routes_Area (Area, Coordinates) 
                                                VALUES (@area, @coordinates); SELECT SCOPE_IDENTITY();";
                        int routeId;
                        using (SqlCommand cmd = new SqlCommand(insertRoute, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@area", areaId);
                            cmd.Parameters.AddWithValue("@coordinates", DBNull.Value);
                            routeId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 4. Добавляем координаты углов (если введены)
                        if (!string.IsNullOrWhiteSpace(txtCornerCoordinates.Text))
                        {
                            string insertCornerPoint = @"INSERT INTO coordinates_characteristic_points (coordinates, signature_coord) 
                                                          VALUES (@coords, @signature); SELECT SCOPE_IDENTITY();";
                            int cornerPointId;
                            using (SqlCommand cmd = new SqlCommand(insertCornerPoint, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@coords", txtCornerCoordinates.Text);
                                cmd.Parameters.AddWithValue("@signature", string.IsNullOrWhiteSpace(txtCornerSignature.Text) ? "Угловая точка" : txtCornerSignature.Text);
                                cornerPointId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // Обновляем маршрут с новой точкой
                            string updateRoute = "UPDATE Routes_Area SET Coordinates = @coord WHERE ID_router = @routeId";
                            using (SqlCommand cmd = new SqlCommand(updateRoute, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@coord", cornerPointId);
                                cmd.Parameters.AddWithValue("@routeId", routeId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("Территория успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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