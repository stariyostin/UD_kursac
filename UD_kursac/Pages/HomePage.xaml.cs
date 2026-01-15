using System.Windows.Controls;
using UD_kursac.ViewModels;

namespace UD_kursac.Pages
{
    public partial class HomePage : Page
    {
        private readonly HomeViewModel _vm = new HomeViewModel();

        public HomePage()
        {
            InitializeComponent();
            DataContext = _vm;
            _vm.Load();
        }
        private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            _vm.ApplyFilter(SearchBox.Text);
        }

    }
}
