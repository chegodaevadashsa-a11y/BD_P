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
    /// Логика взаимодействия для Edit_Data_Admin.xaml
    /// </summary>

    public partial class All_Users : Window
    {
        private admin_menu _adminMenu;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private int selectedUserId = -1;

        public All_Users(admin_menu adminMenu = null)
        {
            InitializeComponent();
            _adminMenu = adminMenu;
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                string query = @"
            SELECT u.ID_Users, u.Login_users, u.Parol_users, 
                   u.Worker, u.Client,
                   w.full_name_worker AS WorkerName,
                   w.ID_Worker AS WorkerId,
                   c.full_name_clients AS ClientName,
                   c.ID_Client AS ClientId
            FROM Users u
            LEFT JOIN Workers w ON u.Worker = w.ID_Worker
            LEFT JOIN Clients c ON u.Client = c.ID_Client";

                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }

                // Добавляем вычисляемые столбцы для отображения
                dt.Columns.Add("WorkerInfo", typeof(string));
                dt.Columns.Add("ClientInfo", typeof(string));

                foreach (DataRow row in dt.Rows)
                {
                    // Информация о сотруднике
                    if (row["WorkerId"] != DBNull.Value)
                    {
                        row["WorkerInfo"] = $"[{row["WorkerId"]}] {row["WorkerName"]}";
                    }
                    else
                    {
                        row["WorkerInfo"] = "-";
                    }

                    // Информация о клиенте
                    if (row["ClientId"] != DBNull.Value)
                    {
                        row["ClientInfo"] = $"[{row["ClientId"]}] {row["ClientName"]}";
                    }
                    else
                    {
                        row["ClientInfo"] = "-";
                    }
                }

                lvUsers.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void btnAddWorker_Click(object sender, RoutedEventArgs e)
        {
            New_user newUserWindow = new New_user(this);
            newUserWindow.Show();
            this.Hide();
        }

        private void btnAddClient_Click(object sender, RoutedEventArgs e)
        {
            New_client newClientWindow = new New_client(this);
            newClientWindow.Show();
            this.Hide();
        }

        private void lvUsers_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lvUsers.SelectedValue != null)
            {
                selectedUserId = Convert.ToInt32(lvUsers.SelectedValue);
                // Для отладки - можно убрать после проверки
                System.Diagnostics.Debug.WriteLine($"Выбран пользователь с ID: {selectedUserId}");
            }
            else
            {
                selectedUserId = -1;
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

        }

        public void RefreshUsers()
        {
            LoadUsers();
        }
    }
}