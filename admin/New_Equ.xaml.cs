using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для New_Equxaml.xaml
    /// </summary>
    public partial class New_Equ : Window
    {
        private All_Equ _allEquWindow;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";

        public New_Equ(All_Equ allEquWindow)
        {
            InitializeComponent();
            _allEquWindow = allEquWindow;
        }

        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();

            // Массив названий оборудования
            string[] names = {
        "Спектрометр", "Дозиметр", "Радиометр", "Сцинтиллятор",
        "Ионизационная камера", "Гамма-спектрометр", "Детектор нейтронов",
        "Бета-спектрометр", "Альфа-спектрометр", "Рентгенометр",
        "СРП (Сцинтилляционный радиометр)", "РКС-01", "ДКС-96", "МКС-У"
    };

            // Массив буквенных префиксов (3 буквы)
            string[] prefixes = { "СРП", "РКС", "ДКС", "МКС", "СРМ", "РПМ", "ИКС", "РУП" };

            // Генерируем название
            string name = names[rnd.Next(names.Length)];

            // Генерируем серийный номер в формате XXX-88 (3 буквы, дефис, 2 цифры)
            string prefix = prefixes[rnd.Next(prefixes.Length)];
            int number = rnd.Next(10, 100); // Двузначное число от 10 до 99
            string serialNumber = $"{prefix}-{number:D2}"; // D2 гарантирует две цифры (например: СРП-08, а не СРП-8)

            txtName.Text = name;
            txtSerialNumber.Text = serialNumber;

            // Подсветка кнопки
            btnGenerate.Background = System.Windows.Media.Brushes.LightGreen;
            System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(500);
            timer.Tick += (s, args) =>
            {
                btnGenerate.Background = System.Windows.Media.Brushes.Transparent;
                timer.Stop();
            };
            timer.Start();
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название оборудования!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSerialNumber.Text))
            {
                MessageBox.Show("Введите серийный номер!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtSerialNumber.Focus();
                return;
            }

            try
            {
                string query = "INSERT INTO Equipment (name_equ, serial_number_equ) VALUES (@name, @serial);";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@serial", txtSerialNumber.Text.Trim());
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Оборудование успешно добавлено!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                _allEquWindow?.RefreshEquipment();
                _allEquWindow?.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            _allEquWindow?.Show();
            this.Close();
        }

        private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                btnAdd_Click(sender, e);
            }
        }
    }
}