using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Test
{
    public partial class Admin : Window
    {
        public Admin()
        {
            InitializeComponent();
            LoadUserInfo();
            LoadProducts();
        }

        private void LoadUserInfo()
        {
            if (MainWindow.CurrentUser != null)
            {
                txtUserInfo.Text = $"{MainWindow.CurrentUser.фио} ({MainWindow.CurrentUser.логин})";
            }
        }

        private void LoadProducts()
        {
            try
            {
                using (var db = УчебнаяEntities.GetContext())
                {
                    // Безопасная загрузка с AsNoTracking
                    var products = db.Товары
                        .AsNoTracking()
                        .ToList();

                    DGridSport.ItemsSource = products;
                    txtStatus.Text = $"Всего товаров: {products.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.InnerException?.Message ?? ex.Message}");
            }
        }

        private void DGridSport_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = DGridSport.SelectedItem as Товары;
            if (selected != null)
            {
                txtSelectedInfo.Text = $"Выбран: {selected.наименование}";
            }
            else
            {
                txtSelectedInfo.Text = "";
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new ProductEditWindow(true, null);
            if (editWindow.ShowDialog() == true)
            {
                LoadProducts();
                MessageBox.Show("Товар успешно добавлен!", "Успех");
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selected = DGridSport.SelectedItem as Товары;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар для редактирования", "Внимание");
                return;
            }

            var editWindow = new ProductEditWindow(false, selected.артикул);
            if (editWindow.ShowDialog() == true)
            {
                LoadProducts();
                MessageBox.Show("Товар успешно обновлен!", "Успех");
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = DGridSport.SelectedItem as Товары;
            if (selected == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Внимание");
                return;
            }

            if (MessageBox.Show($"Удалить товар '{selected.наименование}'?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = УчебнаяEntities.GetContext())
                    {
                        var product = db.Товары.Find(selected.артикул);
                        if (product != null)
                        {
                            db.Товары.Remove(product);
                            db.SaveChanges();
                            LoadProducts();
                            MessageBox.Show("Товар успешно удален!", "Успех");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка");
                }
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = УчебнаяEntities.GetContext())
                {
                    var count = db.Товары.Count();
                    MessageBox.Show($"Всего товаров в базе: {count}", "Информация");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnEditRow_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                var article = button.Tag.ToString();
                var selected = DGridSport.ItemsSource?
                    .Cast<Товары>()
                    .FirstOrDefault(p => p.артикул == article);

                if (selected != null)
                {
                    var editWindow = new ProductEditWindow(false, selected.артикул);
                    if (editWindow.ShowDialog() == true)
                    {
                        LoadProducts();
                        MessageBox.Show("Товар успешно обновлен!", "Успех");
                    }
                }
            }
        }

        private void btnDeleteRow_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                var article = button.Tag.ToString();
                var selected = DGridSport.ItemsSource?
                    .Cast<Товары>()
                    .FirstOrDefault(p => p.артикул == article);

                if (selected != null)
                {
                    if (MessageBox.Show($"Удалить товар '{selected.наименование}'?",
                        "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                    {
                        try
                        {
                            using (var db = УчебнаяEntities.GetContext())
                            {
                                var product = db.Товары.Find(selected.артикул);
                                if (product != null)
                                {
                                    db.Товары.Remove(product);
                                    db.SaveChanges();
                                    LoadProducts();
                                    MessageBox.Show("Товар успешно удален!", "Успех");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка");
                        }
                    }
                }
            }
        }

        private void btnViewRow_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                var article = button.Tag.ToString();
                var selected = DGridSport.ItemsSource?
                    .Cast<Товары>()
                    .FirstOrDefault(p => p.артикул == article);

                if (selected != null)
                {
                    MessageBox.Show(
                        $"Артикул: {selected.артикул}\n" +
                        $"Наименование: {selected.наименование}\n" +
                        $"Стоимость: {selected.стоимость:C}\n" +
                        $"Категория: {selected.категория}\n" +
                        $"На складе: {selected.кол_во_на_складе}\n" +
                        $"Описание: {selected.описание}",
                        "Просмотр товара",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
            }
        }
    }
}