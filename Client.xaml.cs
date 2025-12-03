using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Test
{
    public partial class Client : Window
    {
        private ListCollectionView _itemsView;

        public Client()
        {
            InitializeComponent();
            LoadUserInfo();
            LoadProducts();
        }

        private void LoadUserInfo()
        {
            if (MainWindow.CurrentUser != null)
            {
                txtWelcome.Text = $"Добро пожаловать, {MainWindow.CurrentUser.фио}!";
                txtUserInfo.Text = $"Роль: {MainWindow.CurrentUser.роль}";
            }
            else
            {
                txtWelcome.Text = "Добро пожаловать, гость!";
                txtUserInfo.Text = "Гостевой доступ";
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (var db = УчебнаяEntities.GetContext())
                {
                    // Безопасная загрузка с обработкой null значений
                    var products = db.Товары
                        .AsNoTracking() // Важно: отключаем отслеживание
                        .ToList()
                        .Select(p => new Товары
                        {
                            артикул = p.артикул ?? "",
                            наименование = p.наименование ?? "",
                            единица_измерения = p.единица_измерения ?? "",
                            стоимость = p.стоимость,
                            макс_скидка = p.макс_скидка,
                            производитель = p.производитель ?? "",
                            поставщик = p.поставщик ?? "",
                            категория = p.категория ?? "",
                            действующая_скидка = p.действующая_скидка,
                            кол_во_на_складе = p.кол_во_на_складе,
                            описание = p.описание ?? "",
                            изображение = p.изображение ?? ""
                        })
                        .ToList();

                    _itemsView = new ListCollectionView(products);
                    DGridSport.ItemsSource = _itemsView;

                    UpdateTotalCount();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.InnerException?.Message ?? ex.Message}", "Ошибка");
            }
        }

        private void ApplySorting()
        {
            if (_itemsView == null) return;

            _itemsView.SortDescriptions.Clear();

            if (rbPriceAsc.IsChecked == true)
            {
                _itemsView.SortDescriptions.Add(
                    new SortDescription("стоимость", ListSortDirection.Ascending));
            }
            else if (rbPriceDesc.IsChecked == true)
            {
                _itemsView.SortDescriptions.Add(
                    new SortDescription("стоимость", ListSortDirection.Descending));
            }

            if (rbNameAsc.IsChecked == true)
            {
                _itemsView.SortDescriptions.Add(
                    new SortDescription("наименование", ListSortDirection.Ascending));
            }
            else if (rbNameDesc.IsChecked == true)
            {
                _itemsView.SortDescriptions.Add(
                    new SortDescription("наименование", ListSortDirection.Descending));
            }

            if (rbStockAsc.IsChecked == true)
            {
                _itemsView.SortDescriptions.Add(
                    new SortDescription("кол_во_на_складе", ListSortDirection.Ascending));
            }
            else if (rbStockDesc.IsChecked == true)
            {
                _itemsView.SortDescriptions.Add(
                    new SortDescription("кол_во_на_складе", ListSortDirection.Descending));
            }

            if (rbCategoryAsc.IsChecked == true)
            {
                _itemsView.SortDescriptions.Add(
                    new SortDescription("категория", ListSortDirection.Ascending));
            }
            else if (rbCategoryDesc.IsChecked == true)
            {
                _itemsView.SortDescriptions.Add(
                    new SortDescription("категория", ListSortDirection.Descending));
            }
        }

        private void btnSort_Click(object sender, RoutedEventArgs e)
        {
            ApplySorting();
            UpdateTotalCount();
        }

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            rbPriceAsc.IsChecked = false;
            rbPriceDesc.IsChecked = false;
            rbNameAsc.IsChecked = false;
            rbNameDesc.IsChecked = false;
            rbStockAsc.IsChecked = false;
            rbStockDesc.IsChecked = false;
            rbCategoryAsc.IsChecked = false;
            rbCategoryDesc.IsChecked = false;

            if (_itemsView != null)
            {
                _itemsView.SortDescriptions.Clear();
                _itemsView.Refresh();
            }

            UpdateTotalCount();
        }

        private void UpdateTotalCount()
        {
            if (_itemsView != null)
            {
                int count = _itemsView.Cast<object>().Count();
                txtTotalCount.Text = $"Всего товаров: {count}";
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}