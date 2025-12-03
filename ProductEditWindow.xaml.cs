using System;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using System.Data.Entity.Validation;
using System.Text;

namespace Test
{
    public partial class ProductEditWindow : Window
    {
        private bool _isNew;
        private string _article;

        public ProductEditWindow(bool isNew, string article)
        {
            InitializeComponent();

            _isNew = isNew;
            _article = article;

            if (_isNew)
            {
                txtTitle.Text = "Добавление нового товара";
                txtArticle.IsEnabled = true;
            }
            else
            {
                txtTitle.Text = "Редактирование товара";
                txtArticle.IsEnabled = false;
                LoadProductData();
            }

            LoadCategories();
        }

        private void LoadProductData()
        {
            if (string.IsNullOrEmpty(_article))
                return;

            try
            {
                using (var db = УчебнаяEntities.GetContext())
                {
                    var product = db.Товары.Find(_article);
                    if (product != null)
                    {
                        txtArticle.Text = product.артикул;
                        txtName.Text = product.наименование;
                        txtUnit.Text = product.единица_измерения ?? "";
                        txtPrice.Text = product.стоимость.ToString("F2");
                        txtMaxDiscount.Text = product.макс_скидка.ToString();
                        txtManufacturer.Text = product.производитель ?? "";
                        txtSupplier.Text = product.поставщик ?? "";
                        txtCurrentDiscount.Text = product.действующая_скидка.ToString();
                        txtStock.Text = product.кол_во_на_складе.ToString();
                        txtDescription.Text = product.описание ?? "";
                        txtImage.Text = product.изображение ?? "";
                    }
                    else
                    {
                        MessageBox.Show("Товар не найден", "Ошибка");
                        Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка");
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (var db = УчебнаяEntities.GetContext())
                {
                    // Безопасная загрузка категорий
                    var categories = db.Товары
                        .AsNoTracking() // Добавляем для безопасности
                        .Where(t => t.категория != null && t.категория.Trim() != "")
                        .Select(t => t.категория)
                        .Distinct()
                        .OrderBy(c => c)
                        .ToList();

                    cmbCategory.ItemsSource = categories;

                    // Устанавливаем категорию для редактируемого товара
                    if (!_isNew && !string.IsNullOrEmpty(_article))
                    {
                        var product = db.Товары.Find(_article);
                        if (product != null && product.категория != null)
                        {
                            cmbCategory.SelectedItem = product.категория;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.InnerException?.Message ?? ex.Message}", "Ошибка");
            }
        }

        private void btnBrowseImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.gif|Все файлы|*.*";

            if (dialog.ShowDialog() == true)
            {
                txtImage.Text = dialog.FileName;
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Валидация
            if (string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                MessageBox.Show("Введите артикул", "Ошибка");
                txtArticle.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование", "Ошибка");
                txtName.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Введите корректную стоимость (положительное число)", "Ошибка");
                txtPrice.Focus();
                return;
            }

            try
            {
                using (var db = УчебнаяEntities.GetContext())
                {
                    if (_isNew)
                    {
                        // Проверяем, нет ли дубликата
                        if (db.Товары.Any(t => t.артикул == txtArticle.Text.Trim()))
                        {
                            MessageBox.Show("Товар с таким артикулом уже существует", "Ошибка");
                            return;
                        }

                        var newProduct = new Товары
                        {
                            артикул = txtArticle.Text.Trim(),
                            наименование = txtName.Text.Trim(),
                            единица_измерения = txtUnit.Text.Trim(),
                            стоимость = price,
                            категория = cmbCategory.SelectedItem?.ToString()?.Trim(),
                            производитель = txtManufacturer.Text.Trim(),
                            поставщик = txtSupplier.Text.Trim(),
                            описание = txtDescription.Text.Trim(),
                            изображение = txtImage.Text.Trim(),
                            макс_скидка = 0,
                            действующая_скидка = 0,
                            кол_во_на_складе = 0
                        };

                        // Числовые поля с проверкой
                        if (int.TryParse(txtMaxDiscount.Text, out int maxDiscount) && maxDiscount >= 0 && maxDiscount <= 100)
                            newProduct.макс_скидка = maxDiscount;

                        if (int.TryParse(txtCurrentDiscount.Text, out int currentDiscount) && currentDiscount >= 0 && currentDiscount <= 100)
                            newProduct.действующая_скидка = currentDiscount;

                        if (int.TryParse(txtStock.Text, out int stock) && stock >= 0)
                            newProduct.кол_во_на_складе = stock;

                        // Проверка валидации перед сохранением
                        var validationErrors = db.GetValidationErrors();
                        if (validationErrors.Any())
                        {
                            var errorMessage = new StringBuilder("Ошибки валидации:\n");
                            foreach (var error in validationErrors)
                            {
                                foreach (var err in error.ValidationErrors)
                                {
                                    errorMessage.AppendLine($"- {err.PropertyName}: {err.ErrorMessage}");
                                }
                            }
                            MessageBox.Show(errorMessage.ToString(), "Ошибка валидации");
                            return;
                        }

                        db.Товары.Add(newProduct);
                    }
                    else
                    {
                        var product = db.Товары.Find(txtArticle.Text.Trim());
                        if (product == null)
                        {
                            MessageBox.Show("Товар не найден", "Ошибка");
                            return;
                        }

                        product.наименование = txtName.Text.Trim();
                        product.единица_измерения = txtUnit.Text.Trim();
                        product.стоимость = price;
                        product.категория = cmbCategory.SelectedItem?.ToString()?.Trim();
                        product.производитель = txtManufacturer.Text.Trim();
                        product.поставщик = txtSupplier.Text.Trim();
                        product.описание = txtDescription.Text.Trim();
                        product.изображение = txtImage.Text.Trim();

                        // Числовые поля с проверкой
                        if (int.TryParse(txtMaxDiscount.Text, out int maxDiscount) && maxDiscount >= 0 && maxDiscount <= 100)
                            product.макс_скидка = maxDiscount;

                        if (int.TryParse(txtCurrentDiscount.Text, out int currentDiscount) && currentDiscount >= 0 && currentDiscount <= 100)
                            product.действующая_скидка = currentDiscount;

                        if (int.TryParse(txtStock.Text, out int stock) && stock >= 0)
                            product.кол_во_на_складе = stock;
                    }

                    try
                    {
                        db.SaveChanges();
                        DialogResult = true;
                        Close();
                    }
                    catch (DbEntityValidationException ex)
                    {
                        // Детальная информация об ошибках валидации
                        var errorMessages = new StringBuilder("Ошибки валидации:\n");
                        foreach (var validationResult in ex.EntityValidationErrors)
                        {
                            foreach (var error in validationResult.ValidationErrors)
                            {
                                errorMessages.AppendLine($"- {error.PropertyName}: {error.ErrorMessage}");
                            }
                        }
                        MessageBox.Show(errorMessages.ToString(), "Ошибка валидации");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.InnerException?.Message ?? ex.Message}", "Ошибка");
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}