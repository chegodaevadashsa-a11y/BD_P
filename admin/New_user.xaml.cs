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
    /// Логика взаимодействия для New_Personxaml.xaml
    /// </summary>
    public partial class New_user : Window
    {
        private All_Users _allUsersWindow;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";

        public New_user(All_Users allUsersWindow)
        {
            InitializeComponent();
            _allUsersWindow = allUsersWindow;
        }

        // Генерация случайных данных
        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            string[] names = { "Иванов Иван Иванович", "Петров Петр Петрович", "Сидорова Анна Сергеевна",
                               "Козлов Дмитрий Алексеевич", "Соколова Екатерина Владимировна" };
            string[] logins = { "user" + rnd.Next(100, 999), "worker" + rnd.Next(100, 999),
                                "admin" + rnd.Next(10, 99), "operator" + rnd.Next(10, 99) };
            string[] passwords = { "pass123", "qwerty", "123456", "password" };

            txtFullName.Text = names[rnd.Next(names.Length)];
            txtLogin.Text = logins[rnd.Next(logins.Length)];
            txtPassword.Password = passwords[rnd.Next(passwords.Length)];
            cmbPost.Text = GetRandomPost(); // Устанавливаем текст должности
            dpBirthDate.SelectedDate = new DateTime(rnd.Next(1970, 2005), rnd.Next(1, 13), rnd.Next(1, 28));
            cmbGender.SelectedIndex = rnd.Next(0, 2);
        }

        private string GetRandomPost()
        {
            string[] posts = { "оператор", "аналитик", "администратор", "радиофизик" };
            Random rnd = new Random();
            return posts[rnd.Next(posts.Length)];
        }

        // Добавление пользователя
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Заполните логин и пароль!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbPost.Text))
            {
                MessageBox.Show("Введите должность!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // 1. Получаем данные из формы
                string fullName = string.IsNullOrWhiteSpace(txtFullName.Text) ? "Не указано" : txtFullName.Text;
                string postName = cmbPost.Text.Trim(); // Должность текстом
                string gender = (cmbGender.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Не указан";
                DateTime birthDate = dpBirthDate.SelectedDate ?? DateTime.Now.AddYears(-30);
                int age = DateTime.Now.Year - birthDate.Year;
                if (birthDate > DateTime.Now.AddYears(-age)) age--;

                // 2. Добавляем сотрудника в таблицу Workers
                int workerId = AddWorker(fullName, postName, age, gender);

                if (workerId == -1)
                {
                    MessageBox.Show("Ошибка при добавлении сотрудника!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 3. Добавляем пользователя в таблицу Users
                string query = "INSERT INTO Users (Login_users, Parol_users, Worker, Client) VALUES (@login, @password, @worker, NULL)";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", txtLogin.Text);
                        cmd.Parameters.AddWithValue("@password", txtPassword.Password);
                        cmd.Parameters.AddWithValue("@worker", workerId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Пользователь успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Обновляем список в окне All_Users
                _allUsersWindow?.RefreshUsers();

                // Возвращаемся к окну All_Users
                _allUsersWindow?.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int AddWorker(string fullName, string postName, int age, string gender)
        {
            // Обновленный запрос без внешнего ключа - просто текстовая должность
            string query = "INSERT INTO Workers (full_name_worker, post_worker, age_worker, gender) VALUES (@name, @post, @age, @gender); SELECT SCOPE_IDENTITY();";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", fullName);
                    cmd.Parameters.AddWithValue("@post", postName); // Теперь текст, а не ID
                    cmd.Parameters.AddWithValue("@age", age);
                    cmd.Parameters.AddWithValue("@gender", gender);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            _allUsersWindow?.Show();
            this.Close();
        }

        // Enter - добавляем пользователя
        private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                btnAdd_Click(sender, e);
            }
        }
    }
}