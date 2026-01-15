using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using UD_kursac.Models;

namespace UD_kursac.Pages
{
    public partial class SuppliersPage : Page
    {
        private List<Suppliers> _allSuppliers;

        public SuppliersPage()
        {
            InitializeComponent();
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            using (var db = new AppDbContext())
            {
                _allSuppliers = db.Suppliers
                    .OrderBy(s => s.Name)
                    .ToList();
            }

            SuppliersGrid.ItemsSource = _allSuppliers;
            if (_allSuppliers.Count > 0)
                SuppliersGrid.SelectedIndex = 0;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var q = (SearchBox.Text ?? "").Trim().ToLower();

            var filtered = string.IsNullOrWhiteSpace(q)
                ? _allSuppliers
                : _allSuppliers.Where(s => (s.Name ?? "").ToLower().Contains(q)).ToList();

            SuppliersGrid.ItemsSource = filtered;

            if (filtered.Count > 0)
                SuppliersGrid.SelectedIndex = 0;
            else
                SupplierProductsGrid.ItemsSource = null;
        }

        private void SuppliersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(SuppliersGrid.SelectedItem is Suppliers supplier)) return;

            using (var db = new AppDbContext())
            {
                var offers =
                    from sp in db.SupplierProducts
                    join p in db.Products on sp.ProductId equals p.ProductId
                    where sp.SupplierId == supplier.SupplierId
                          && (sp.IsAvailable == true)
                          && (p.IsActive == true)
                    orderby sp.Price, sp.LeadTimeDays
                    select new
                    {
                        ProductName = p.Name,
                        p.Unit,
                        sp.Price,
                        sp.MinOrderQty,
                        sp.LeadTimeDays
                    };

                SupplierProductsGrid.ItemsSource = offers.ToList();
            }
        }
    }
}
