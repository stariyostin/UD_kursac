using System.Windows;

namespace UD_kursac
{
    public partial class AdminLoginWindow : Window
    {
        public AdminLoginWindow() => InitializeComponent();

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (Pwd.Password == "123")
            {
                var admin = new AdminWindow();
                admin.Owner = Owner;
                admin.ShowDialog();
                Close();
            }
            else
            {
                MessageBox.Show("Неверный пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
