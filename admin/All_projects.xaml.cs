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
    public partial class All_projects : Window
    {
        private admin_menu _adminMenu;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private int selectedProjectId = -1;

        public All_projects(admin_menu adminMenu = null)
        {
            InitializeComponent();
            _adminMenu = adminMenu;
            LoadProjects();
        }

        private void LoadProjects()
        {
            try
            {
                string query = @"
                    SELECT p.ID_Projects, p.ID_Client, p.ID_Hike, 
                           p.Start_dates, p.End_dates, p.Descriptions,
                           c.full_name_clients AS ClientName,
                           h.Start_dates AS HikeStartDate,
                           h.Routes_area AS HikeRoute
                    FROM Projects p
                    LEFT JOIN Clients c ON p.ID_Client = c.ID_Client
                    LEFT JOIN Hikes h ON p.ID_Hike = h.ID_Hike";

                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }

                // Добавляем вычисляемый столбец для информации о походе
                dt.Columns.Add("HikeInfo", typeof(string));
                foreach (DataRow row in dt.Rows)
                {
                    string hikeId = row["ID_Hike"].ToString();
                    string hikeDate = row["HikeStartDate"] != DBNull.Value ? Convert.ToDateTime(row["HikeStartDate"]).ToShortDateString() : "—";
                    string hikeRoute = row["HikeRoute"] != DBNull.Value ? row["HikeRoute"].ToString() : "—";
                    row["HikeInfo"] = $"ID: {hikeId} | {hikeDate} | Маршрут: {hikeRoute}";
                }

                lvProjects.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void lvProjects_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lvProjects.SelectedValue != null)
            {
                selectedProjectId = Convert.ToInt32(lvProjects.SelectedValue);
            }
            else
            {
                selectedProjectId = -1;
            }
        }

        private void btnAddProject_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                New_project newProjectWindow = new New_project(this);
                newProjectWindow.Owner = this; // Устанавливаем владельца
                newProjectWindow.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна добавления проекта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                this.Show(); // Показываем окно обратно в случае ошибки
            }
        }

        private void btnDeleteProject_Click(object sender, RoutedEventArgs e)
        {
            if (selectedProjectId == -1)
            {
                MessageBox.Show("Выберите проект для удаления!\n\nДля этого кликните на строку с проектом в таблице.",
                    "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show($"Вы уверены, что хотите удалить проект с ID = {selectedProjectId}?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Projects WHERE ID_Projects = @id";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedProjectId);
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show($"Проект с ID {selectedProjectId} успешно удален!", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                                LoadProjects();
                                selectedProjectId = -1;
                            }
                            else
                            {
                                MessageBox.Show($"Проект с ID {selectedProjectId} не найден!", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            // Показываем admin_menu
            if (_adminMenu != null)
            {
                _adminMenu.Show();
            }
            else
            {
                // Если по какой-то причине ссылка потерялась, создаем новое окно
                admin_menu adminMenu = new admin_menu();
                adminMenu.Show();
            }

            // Закрываем текущее окно All_Users
            this.Close();
        }


        private void Window_Closed(object sender, EventArgs e)
        {
            if (_adminMenu != null)
            {
                _adminMenu.Show();
            }
        }

        public void RefreshProjects()
        {
            LoadProjects();
        }
    }
}