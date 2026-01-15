using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;
using UD_kursac.Models;

namespace UD_kursac.Pages
{
    public partial class ProductsPage : Page
    {
        private List<Products> _allProducts;

        public ProductsPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            using (var db = new AppDbContext())
            {
                _allProducts = db.Products
                    .OrderBy(p => p.Name)
                    .ToList();
            }

            ProductsGrid.ItemsSource = _allProducts;
            if (_allProducts.Count > 0)
                ProductsGrid.SelectedIndex = 0;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var q = (SearchBox.Text ?? "").Trim().ToLower();

            var filtered = string.IsNullOrWhiteSpace(q)
                ? _allProducts
                : _allProducts.Where(p => (p.Name ?? "").ToLower().Contains(q)).ToList();

            ProductsGrid.ItemsSource = filtered;

            if (filtered.Count > 0)
                ProductsGrid.SelectedIndex = 0;
            else
                ProductSuppliersGrid.ItemsSource = null;
        }

        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(ProductsGrid.SelectedItem is Products product)) return;

            using (var db = new AppDbContext())
            {
                var offers =
                    from sp in db.SupplierProducts
                    join s in db.Suppliers on sp.SupplierId equals s.SupplierId
                    where sp.ProductId == product.ProductId
                          && (sp.IsAvailable == true)
                          && (s.IsActive == true)
                    orderby sp.Price, sp.LeadTimeDays
                    select new
                    {
                        SupplierName = s.Name,
                        sp.Price,
                        sp.MinOrderQty,
                        sp.LeadTimeDays
                    };

                ProductSuppliersGrid.ItemsSource = offers.ToList();
            }
        }
    }
}
