using System.Windows;
using UD_kursac.Pages;

namespace UD_kursac
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new HomePage());
        }

        private void Home_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new HomePage());
        private void Products_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new ProductsPage());
        private void Suppliers_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new SuppliersPage());

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            var w = new AdminLoginWindow();
            w.Owner = this;
            w.ShowDialog();
        }
    }
}
