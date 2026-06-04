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
    /// Логика взаимодействия для Edit_Data_Equ.xaml
    /// </summary>
    public partial class All_Equ : Window
    {
        private admin_menu _adminMenu;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";
        private int selectedEquId = -1;

        public All_Equ(admin_menu adminMenu = null)
        {
            InitializeComponent();
            _adminMenu = adminMenu;
            LoadEquipment();
        }

        private void LoadEquipment()
        {
            try
            {
                string query = "SELECT ID_Equ, name_equ, serial_number_equ FROM Equipment ORDER BY ID_Equ";

                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }

                lvEquipment.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void lvEquipment_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lvEquipment.SelectedValue != null)
            {
                selectedEquId = Convert.ToInt32(lvEquipment.SelectedValue);
            }
            else
            {
                selectedEquId = -1;
            }
        }

        private void btnAddEqu_Click(object sender, RoutedEventArgs e)
        {
            New_Equ newEquWindow = new New_Equ(this);
            newEquWindow.Show();
            this.Hide();
        }

        private void btnDeleteEqu_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEquId == -1)
            {
                MessageBox.Show("Выберите оборудование для удаления!\n\nДля этого кликните на строку с оборудованием в таблице.",
                    "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string equName = "";
            if (lvEquipment.SelectedItem != null)
            {
                var row = (DataRowView)lvEquipment.SelectedItem;
                equName = row["name_equ"].ToString();
            }

            MessageBoxResult result = MessageBox.Show($"Вы уверены, что хотите удалить оборудование?\n\n" +
                $"ID: {selectedEquId}\nНазвание: {equName}",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM Equipment WHERE ID_Equ = @id";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedEquId);
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show($"Оборудование \"{equName}\" успешно удалено!", "Успех",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                                LoadEquipment();
                                selectedEquId = -1;
                            }
                            else
                            {
                                MessageBox.Show($"Оборудование с ID {selectedEquId} не найдено!", "Ошибка",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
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

        public void RefreshEquipment()
        {
            LoadEquipment();
        }
    }
}