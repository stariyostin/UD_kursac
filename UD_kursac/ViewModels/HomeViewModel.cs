using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UD_kursac.Models;
using UD_kursac.DTO;

namespace UD_kursac.ViewModels
{
    public class HomeViewModel
    {
        public ObservableCollection<OfferCard> Offers { get; } = new ObservableCollection<OfferCard>();

        private List<OfferCard> _allOffers = new List<OfferCard>();

        public void Load()
        {
            using (var db = new AppDbContext())
            {
                var query =
                    from sp in db.SupplierProducts
                    join s in db.Suppliers on sp.SupplierId equals s.SupplierId
                    join p in db.Products on sp.ProductId equals p.ProductId
                    where s.IsActive == true
                       && p.IsActive == true
                       && sp.IsAvailable == true
                    orderby sp.Price, sp.LeadTimeDays
                    select new OfferCard
                    {
                        SupplierProductID = sp.SupplierProductId,
                        ProductName = p.Name,
                        SupplierName = s.Name,
                        Price = sp.Price,
                        MinOrderQty = sp.MinOrderQty,
                        LeadTimeDays = sp.LeadTimeDays,
                        IsAvailable = sp.IsAvailable ?? false
                    };

                _allOffers = query.Take(500).ToList(); // можно 200/500/1000
            }

            ApplyFilter("");
        }

        public void ApplyFilter(string text)
        {
            var q = (text ?? "").Trim().ToLower();

            var filtered = string.IsNullOrWhiteSpace(q)
                ? _allOffers
                : _allOffers.Where(o => (o.ProductName ?? "").ToLower().Contains(q)).ToList();

            Offers.Clear();
            foreach (var item in filtered)
                Offers.Add(item);
        }
    }
}
