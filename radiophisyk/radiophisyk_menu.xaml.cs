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

namespace BD_P.radiophisyk
{
    public partial class radiophisyk_menu : Window
    {
        public radiophisyk_menu()
        {
            InitializeComponent();
        }

        private void btnPiket_Click(object sender, RoutedEventArgs e)
        {
            radiophisyk_piket piketWindow = new radiophisyk_piket();
            piketWindow.Show();
            this.Hide();
        }

        private void btnPohod_Click(object sender, RoutedEventArgs e)
        {
            radiophisyk_pohod pohodWindow = new radiophisyk_pohod();
            pohodWindow.Show();
            this.Hide();
        }

        private void btnTerritory_Click(object sender, RoutedEventArgs e)
        {
            radiophisyk_ter territoryWindow = new radiophisyk_ter();
            territoryWindow.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}