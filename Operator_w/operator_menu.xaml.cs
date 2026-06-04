using System.Windows;

namespace BD_P.Operator_w
{
    public partial class operator_menu : Window
    {
        public operator_menu()
        {
            InitializeComponent();
        }

        private void btnMeasurements_Click(object sender, RoutedEventArgs e)
        {
            operator_measurement measurementWindow = new operator_measurement(this);
            measurementWindow.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            BD_P.MainWindow mainWindow = new BD_P.MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}