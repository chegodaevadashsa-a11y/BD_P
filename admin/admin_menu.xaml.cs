using System;
using System.Collections.Generic;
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
    /// Логика взаимодействия для admin_menu.xaml
    /// </summary>
    public partial class admin_menu : Window
    {
        public admin_menu()
        {
            InitializeComponent();
        }

        // Кнопка "Проекты" - открывает All_projects.xaml
        private void btnProjects_Click(object sender, RoutedEventArgs e)
        {
            All_projects projectsWindow = new All_projects();
            projectsWindow.Show();
            this.Hide(); // Скрываем admin_menu
        }

        // Кнопка "Пользователи" - открывает All_Users.xaml
        private void btnUsers_Click(object sender, RoutedEventArgs e)
        {
            All_Users usersWindow = new All_Users();
            usersWindow.Show();
            this.Hide(); // Скрываем admin_menu
        }

        // Кнопка "Клиенты" - открывает All_clients.xaml
        private void btnClients_Click(object sender, RoutedEventArgs e)
        {
            All_clients clientsWindow = new All_clients();
            clientsWindow.Show();
            this.Hide(); // Скрываем admin_menu
        }

        // Кнопка "Сотрудники" - открывает All_works.xaml
        private void btnWorkers_Click(object sender, RoutedEventArgs e)
        {
            All_works workersWindow = new All_works();
            workersWindow.Show();
            this.Hide(); // Скрываем admin_menu
        }

        // Кнопка "Оборудование" - открывает All_Equ.xaml
        private void btnEquipment_Click(object sender, RoutedEventArgs e)
        {
            All_Equ equipmentWindow = new All_Equ();
            equipmentWindow.Show();
            this.Hide(); // Скрываем admin_menu
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
