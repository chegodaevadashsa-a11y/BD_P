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
    /// <summary>
    /// Логика взаимодействия для new_works.xaml
    /// </summary>
    public partial class All_works : Window
    {
        private admin_menu _adminMenu;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private int selectedWorkerId = -1;

        public All_works(admin_menu adminMenu = null)
        {
            InitializeComponent();
            _adminMenu = adminMenu;
            LoadWorkers();
        }

        private void LoadWorkers()
        {
            try
            {
                string query = "SELECT ID_Worker, full_name_worker, post_worker, age_worker, gender FROM Workers ORDER BY ID_Worker";

                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }

                lvWorkers.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void lvWorkers_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lvWorkers.SelectedValue != null)
            {
                selectedWorkerId = Convert.ToInt32(lvWorkers.SelectedValue);
            }
            else
            {
                selectedWorkerId = -1;
            }
        }

        private void btnDeleteWorker_Click(object sender, RoutedEventArgs e)
        {
            if (selectedWorkerId == -1)
            {
                MessageBox.Show("Выберите сотрудника для удаления!\n\nДля этого кликните на строку с сотрудником в таблице.",
                    "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем ФИО сотрудника для сообщения
            string workerName = "";
            if (lvWorkers.SelectedItem != null)
            {
                var row = (DataRowView)lvWorkers.SelectedItem;
                workerName = row["full_name_worker"].ToString();
            }

            MessageBoxResult result = MessageBox.Show($"Вы уверены, что хотите удалить сотрудника?\n\n" +
                $"ID: {selectedWorkerId}\nФИО: {workerName}\n\n" +
                $"ВНИМАНИЕ! Будут также удалены:\n" +
                $"- Все походы, связанные с этим сотрудником\n" +
                $"- Связанные записи в таблице Users",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlTransaction transaction = conn.BeginTransaction())
                        {
                            try
                            {
                                // 1. Удаляем связанные походы (Hikes)
                                string deleteHikesQuery = "DELETE FROM Hikes WHERE Worker = @workerId";
                                using (SqlCommand cmd = new SqlCommand(deleteHikesQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@workerId", selectedWorkerId);
                                    cmd.ExecuteNonQuery();
                                }

                                // 2. Удаляем запись из Users (если есть)
                                string deleteUserQuery = "DELETE FROM Users WHERE Worker = @workerId";
                                using (SqlCommand cmd = new SqlCommand(deleteUserQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@workerId", selectedWorkerId);
                                    cmd.ExecuteNonQuery();
                                }

                                // 3. Удаляем самого сотрудника
                                string deleteWorkerQuery = "DELETE FROM Workers WHERE ID_Worker = @workerId";
                                using (SqlCommand cmd = new SqlCommand(deleteWorkerQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@workerId", selectedWorkerId);
                                    int rowsAffected = cmd.ExecuteNonQuery();

                                    if (rowsAffected == 0)
                                    {
                                        transaction.Rollback();
                                        MessageBox.Show($"Сотрудник с ID {selectedWorkerId} не найден в базе данных!", "Ошибка",
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                                        return;
                                    }
                                }

                                transaction.Commit();

                                MessageBox.Show($"Сотрудник \"{workerName}\" и все связанные с ним данные успешно удалены!", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);

                                // Обновляем список
                                LoadWorkers();
                                selectedWorkerId = -1;
                            }
                            catch (Exception ex)
                            {
                                transaction.Rollback();
                                throw ex;
                            }
                        }
                    }
                }
                catch (SqlException sqlEx)
                {
                    MessageBox.Show($"Ошибка базы данных при удалении:\n{sqlEx.Message}\n\n" +
                        $"Код ошибки: {sqlEx.Number}",
                        "Ошибка SQL", MessageBoxButton.OK, MessageBoxImage.Error);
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

        public void RefreshWorkers()
        {
            LoadWorkers();
        }
    }
}