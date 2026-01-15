using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using UD_kursac.Models;

namespace UD_kursac
{
    public partial class AdminWindow : Window
    {
        private AppDbContext _db;

        public AdminWindow()
        {
            InitializeComponent();
            InitDbAndBind();
        }

        private void InitDbAndBind()
        {
            _db?.Dispose();
            _db = new AppDbContext();

            // Загружаем данные в трекинг EF
            _db.Suppliers.Load();
            _db.Products.Load();

            SuppliersGrid.ItemsSource = _db.Suppliers.Local.ToObservableCollection();
            ProductsGrid.ItemsSource = _db.Products.Local.ToObservableCollection();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // Завершаем редактирование в гриде (иначе последняя ячейка может не примениться)
            SuppliersGrid.CommitEdit(DataGridEditingUnit.Row, true);
            ProductsGrid.CommitEdit(DataGridEditingUnit.Row, true);

            // Быстрая валидация: Name обязателен
            if (_db.Suppliers.Local.Any(s => string.IsNullOrWhiteSpace(s.Name)))
            {
                MessageBox.Show("Заполните поле Name у всех поставщиков.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_db.Products.Local.Any(p => string.IsNullOrWhiteSpace(p.Name)))
            {
                MessageBox.Show("Заполните поле Name у всех товаров.", "Проверка данных",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            foreach (var s in _db.Suppliers.Local)
                if (s.IsActive == null) s.IsActive = true;

            foreach (var p in _db.Products.Local)
                if (p.IsActive == null) p.IsActive = true;

            try
            {
                _db.SaveChanges();
                MessageBox.Show("Сохранено", "OK", MessageBoxButton.OK, MessageBoxImage.Information);

                InitDbAndBind();
            }
            catch (DbUpdateConcurrencyException)
            {
                MessageBox.Show("Данные были изменены/удалены. Нажмите 'Загрузить' и попробуйте снова.",
                    "Concurrency", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show(BuildExceptionText(ex), "Ошибка при сохранении",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(BuildExceptionText(ex), "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            SuppliersGrid.CommitEdit(DataGridEditingUnit.Row, true);
            ProductsGrid.CommitEdit(DataGridEditingUnit.Row, true);

            var header = (AdminTabs.SelectedItem as TabItem)?.Header?.ToString();

            if (header == "Поставщики")
            {
                if (!(SuppliersGrid.SelectedItem is Suppliers s))
                {
                    MessageBox.Show("Выберите строку поставщика для удаления.", "Удаление",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (MessageBox.Show($"Удалить поставщика: {s.Name} ?", "Удаление",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;

                _db.Suppliers.Remove(s);

                TrySaveAfterDelete();
                return;
            }

            if (header == "Товары")
            {
                if (!(ProductsGrid.SelectedItem is Products p))
                {
                    MessageBox.Show("Выберите строку товара для удаления.", "Удаление",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (MessageBox.Show($"Удалить товар: {p.Name} ?", "Удаление",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                    return;

                _db.Products.Remove(p);

                // Автосейв
                TrySaveAfterDelete();
                return;
            }

            MessageBox.Show("Не удалось определить активную вкладку.", "Удаление",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        private void TrySaveAfterDelete()
        {
            try
            {
                _db.SaveChanges();
                MessageBox.Show("Удалено", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
                InitDbAndBind(); // перезагрузим, чтобы обновить таблицы
            }
            catch (DbUpdateException ex)
            {
                MessageBox.Show(BuildExceptionText(ex),
                    "Ошибка удаления (возможны зависимости по внешним ключам)",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                foreach (var entry in _db.ChangeTracker.Entries().Where(e => e.State != EntityState.Unchanged))
                    entry.State = EntityState.Unchanged;

                InitDbAndBind();
            }
            catch (Exception ex)
            {
                MessageBox.Show(BuildExceptionText(ex), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                InitDbAndBind();
            }
        }


        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _db?.Dispose();
            base.OnClosed(e);
        }

        private void SuppliersGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "SupplierId" || e.PropertyName == "CreatedAt")
                e.Column.IsReadOnly = true;
        }

        private void ProductsGrid_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "ProductId" || e.PropertyName == "CreatedAt")
                e.Column.IsReadOnly = true;
        }

        private static string BuildExceptionText(Exception ex)
        {
            var sb = new StringBuilder();
            sb.AppendLine(ex.Message);

            var inner = ex.InnerException;
            while (inner != null)
            {
                sb.AppendLine();
                sb.AppendLine(inner.Message);
                inner = inner.InnerException;
            }

            return sb.ToString();
        }
    }
}