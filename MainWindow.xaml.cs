using BD_P.admin;
using BD_P.Analitic;
using BD_P.Operator_w;
using BD_P.radiophisyk;
using OxyPlot;
using OxyPlot.Series;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BD_P
{
    public partial class MainWindow : Window
    {
        private DatabaseHelper dbHelper;

        public MainWindow()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            // Проверка на пустые поля
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // *** СПЕЦИАЛЬНАЯ ПРОВЕРКА ДЛЯ ТЕСТОВОГО ЛОГИНА/ПАРОЛЯ "admin/admin" ***
            if (login == "admin" && password == "admin")
            {
                // Открываем окно admin_menu из папки admin
                admin_menu adminWindow = new admin_menu();
                adminWindow.Show();
                this.Close(); // Закрываем окно входа
                return; // Выходим из метода, дальше не проверяем
            }

            // ДЛЯ ВСЕХ ОСТАЛЬНЫХ ПОЛЬЗОВАТЕЛЕЙ - ищем в БД
            DataTable userData = dbHelper.GetUserByLoginAndPassword(login, password);

            if (userData.Rows.Count == 0)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка входа",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Пользователь найден в БД
            DataRow user = userData.Rows[0];

            // Проверяем поле Worker
            if (user["Worker"] != DBNull.Value)
            {
                int workerId = Convert.ToInt32(user["Worker"]);

                // Получаем информацию о работнике
                DataTable workerInfo = dbHelper.GetWorkerInfo(workerId);

                if (workerInfo.Rows.Count > 0)
                {
                    DataRow worker = workerInfo.Rows[0];
                    // Используем post_worker (текстовое поле), так как таблицы Posts больше нет
                    string postName = worker["post_worker"].ToString().ToLower();

                    // Открываем окно в зависимости от должности
                    switch (postName)
                    {
                        case "администратор":
                            admin_menu adminWindow = new admin_menu();
                            adminWindow.Show();
                            this.Close();
                            break;
                        case "оператор":
                            operator_menu operatorWindow = new operator_menu();
                            operatorWindow.Show();
                            this.Close();
                            break;
                        case "аналитик":
                            analitic_menu analiticWindow = new analitic_menu();
                            analiticWindow.Show();
                            this.Close();
                            break;
                        case "радиофизик":
                            radiophisyk_menu radiophisykWindow = new radiophisyk_menu();
                            radiophisykWindow.Show();
                            this.Close();
                            break;
                        default:
                            MessageBox.Show($"Неизвестная должность: {postName}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            break;
                    }
                }
                else
                {
                    MessageBox.Show("Информация о работнике не найдена!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            // Проверяем поле Client
            else if (user["Client"] != DBNull.Value)
            {
                int clientId = Convert.ToInt32(user["Client"]);
                DataTable clientInfo = dbHelper.GetClientInfo(clientId);

                if (clientInfo.Rows.Count > 0)
                {
                    DataRow client = clientInfo.Rows[0];
                    string clientName = client["full_name_clients"].ToString();

                    MessageBox.Show($"Добро пожаловать, клиент!\n\n" +
                        $"Найдено совпадение для клиента: {clientName}\n" +
                        $"Окно для клиентов будет доступно позже.",
                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Информация о клиенте не найдена!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Пользователь не является ни работником, ни клиентом!\n" +
                    "Обратитесь к администратору.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}