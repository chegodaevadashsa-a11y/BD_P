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
    /// Логика взаимодействия для New_client.xaml
    /// </summary>
    public partial class New_client : Window
    {
        private All_Users _allUsersWindow;
        private string connectionString = "Server=.;Database=s_2;Trusted_Connection=True;";

        public New_client(All_Users allUsersWindow)
        {
            InitializeComponent();
            _allUsersWindow = allUsersWindow;
        }

        // Генерация случайных данных для клиента
        private void btnGenerate_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();

            // Массивы для генерации
            string[] firstNames = { "Иван", "Петр", "Сергей", "Алексей", "Дмитрий", "Анна", "Елена", "Мария", "Ольга", "Татьяна" };
            string[] lastNames = { "Иванов", "Петров", "Сидоров", "Козлов", "Соколов", "Кузнецова", "Волкова", "Морозова" };
            string[] patronymics = { "Иванович", "Петрович", "Сергеевич", "Алексеевич", "Дмитриевич", "Ивановна", "Петровна", "Андреевна" };
            string[] companies = { "ООО Ромашка", "ИП Технолайн", "ООО ГлобалТрейд", "ЗАО СтройИнвест",
                                   "ООО АгроХолдинг", "ИП Меркурий", "ООО ТехноСервис", "АО НордВест",
                                   "ООО Альянс", "ИП Горизонт", "Не указана", "ООО ПромТех", "ООО ЛогистикЦентр" };
            string[] logins = { "client", "user", "partner", "company", "firm", "client_new", "customer", "buyer" };

            // Генерируем ФИО
            string lastName = lastNames[rnd.Next(lastNames.Length)];
            string firstName = firstNames[rnd.Next(firstNames.Length)];
            string patronymic = patronymics[rnd.Next(patronymics.Length)];

            // Определяем пол для отчества (если женское имя - женское отчество)
            bool isFemale = firstName == "Анна" || firstName == "Елена" || firstName == "Мария" || firstName == "Ольга" || firstName == "Татьяна";
            if (isFemale && patronymic.EndsWith("ич"))
            {
                patronymic = patronymic.Replace("ич", "на");
                if (patronymic == "Ивановна") patronymic = "Ивановна";
                else if (patronymic == "Петровна") patronymic = "Петровна";
                else if (patronymic == "Сергеевна") patronymic = "Сергеевна";
                else if (patronymic == "Алексеевна") patronymic = "Алексеевна";
                else if (patronymic == "Дмитриевна") patronymic = "Дмитриевна";
            }

            string fullName = $"{lastName} {firstName} {patronymic}";

            // Генерируем логин
            string loginBase = logins[rnd.Next(logins.Length)];
            int randomNum = rnd.Next(100, 999);
            string login = $"{loginBase}{randomNum}";

            // Генерируем пароль
            string[] passwords = { "pass123", "qwerty123", "user2024", "12345678", "client2024", "password" };
            string password = passwords[rnd.Next(passwords.Length)];

            // Генерируем компанию
            string company = companies[rnd.Next(companies.Length)];

            // Заполняем поля
            txtFullName.Text = fullName;
            txtCompany.Text = company;
            txtLogin.Text = login;
            txtPassword.Password = password;

            // Подсвечиваем, что данные сгенерированы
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
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО клиента!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtLogin.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                // 1. Добавляем клиента в таблицу Clients
                string company = string.IsNullOrWhiteSpace(txtCompany.Text) ? "Не указана" : txtCompany.Text;
                int clientId = AddClient(txtFullName.Text, company);

                if (clientId == -1)
                {
                    MessageBox.Show("Ошибка при добавлении клиента в базу данных!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // 2. Добавляем пользователя в таблицу Users
                string query = "INSERT INTO Users (Login_users, Parol_users, Worker, Client) VALUES (@login, @password, NULL, @client)";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", txtLogin.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", txtPassword.Password.Trim());
                        cmd.Parameters.AddWithValue("@client", clientId);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Клиент успешно добавлен!\n\n" +
                    $"ФИО: {txtFullName.Text}\n" +
                    $"Компания: {company}\n" +
                    $"Логин: {txtLogin.Text}",
                    "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Обновляем список в окне All_Users
                _allUsersWindow?.RefreshUsers();

                // Возвращаемся к окну All_Users
                _allUsersWindow?.Show();
                this.Close();
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Ошибка базы данных:\n{sqlEx.Message}\n\nКод ошибки: {sqlEx.Number}",
                    "Ошибка SQL", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении клиента:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private int AddClient(string fullName, string company)
        {
            string query = "INSERT INTO Clients (full_name_clients, Company) VALUES (@name, @company); SELECT SCOPE_IDENTITY();";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", fullName);
                    cmd.Parameters.AddWithValue("@company", company);
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    conn.Close();
                    return result != null ? Convert.ToInt32(result) : -1;
                }
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            _allUsersWindow?.Show();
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