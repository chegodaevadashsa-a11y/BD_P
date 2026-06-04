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
    /// Логика взаимодействия для new_clients.xaml
    /// </summary>
    public partial class All_clients : Window
    {
        private admin_menu _adminMenu;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private int selectedClientId = -1;

        public All_clients(admin_menu adminMenu = null)
        {
            InitializeComponent();
            _adminMenu = adminMenu;
            LoadClients();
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

                lvClients.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void lvClients_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lvClients.SelectedValue != null)
            {
                selectedClientId = Convert.ToInt32(lvClients.SelectedValue);
            }
            else
            {
                selectedClientId = -1;
            }
        }

        private void btnDeleteClient_Click(object sender, RoutedEventArgs e)
        {
            if (selectedClientId == -1)
            {
                MessageBox.Show("Выберите клиента для удаления!\n\nДля этого кликните на строку с клиентом в таблице.",
                    "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Получаем ФИО клиента для сообщения
            string clientName = "";
            if (lvClients.SelectedItem != null)
            {
                var row = (DataRowView)lvClients.SelectedItem;
                clientName = row["full_name_clients"].ToString();
            }

            MessageBoxResult result = MessageBox.Show($"Вы уверены, что хотите удалить клиента?\n\n" +
                $"ID: {selectedClientId}\nФИО: {clientName}\n\n" +
                $"ВНИМАНИЕ! Будут также удалены:\n" +
                $"- Все проекты этого клиента\n" +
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
                                // 1. Удаляем связанные проекты
                                string deleteProjectsQuery = "DELETE FROM Projects WHERE ID_Client = @clientId";
                                using (SqlCommand cmd = new SqlCommand(deleteProjectsQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@clientId", selectedClientId);
                                    cmd.ExecuteNonQuery();
                                }

                                // 2. Удаляем запись из Users (если есть)
                                string deleteUserQuery = "DELETE FROM Users WHERE Client = @clientId";
                                using (SqlCommand cmd = new SqlCommand(deleteUserQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@clientId", selectedClientId);
                                    cmd.ExecuteNonQuery();
                                }

                                // 3. Удаляем самого клиента
                                string deleteClientQuery = "DELETE FROM Clients WHERE ID_Client = @clientId";
                                using (SqlCommand cmd = new SqlCommand(deleteClientQuery, conn, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@clientId", selectedClientId);
                                    int rowsAffected = cmd.ExecuteNonQuery();

                                    if (rowsAffected == 0)
                                    {
                                        transaction.Rollback();
                                        MessageBox.Show($"Клиент с ID {selectedClientId} не найден в базе данных!", "Ошибка",
                                            MessageBoxButton.OK, MessageBoxImage.Error);
                                        return;
                                    }
                                }

                                transaction.Commit();

                                MessageBox.Show($"Клиент \"{clientName}\" и все связанные с ним данные успешно удалены!", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);

                                // Обновляем список
                                LoadClients();
                                selectedClientId = -1;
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

        public void RefreshClients()
        {
            LoadClients();
        }
    }
}