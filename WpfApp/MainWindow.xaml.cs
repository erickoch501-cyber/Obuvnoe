using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using pgDataAccess.Models;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        private List<Product> _products;

        public MainWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            _products = GetTestData();
            RefreshImages();
            ProductsGrid.ItemsSource = _products;
        }

        private void RefreshImages()
        {
            string imageFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

            foreach (var p in _products)
            {
                if (!string.IsNullOrEmpty(p.PhotoPath))
                {
                    string fullPath = System.IO.Path.Combine(imageFolder, p.PhotoPath);
                    p.FullPhotoPath = System.IO.File.Exists(fullPath) ? fullPath : System.IO.Path.Combine(imageFolder, "picture.png");
                }
                else
                {
                    p.FullPhotoPath = System.IO.Path.Combine(imageFolder, "picture.png");
                }
            }
        }

        private void RefreshGrid()
        {
            ProductsGrid.ItemsSource = null;
            ProductsGrid.ItemsSource = _products;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditProductWindow();
            if (editWindow.ShowDialog() == true)
            {
                editWindow.Product.Article = GenerateNewArticle();
                _products.Add(editWindow.Product);
                RefreshImages();
                RefreshGrid();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var product = button?.Tag as Product;
            if (product == null) return;

            var editWindow = new EditProductWindow(product);
            if (editWindow.ShowDialog() == true)
            {
                // Обновляем данные
                var index = _products.FindIndex(p => p.Article == product.Article);
                if (index >= 0)
                {
                    _products[index] = editWindow.Product;
                }
                RefreshImages();
                RefreshGrid();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var product = button?.Tag as Product;
            if (product == null) return;

            var result = MessageBox.Show($"Удалить товар '{product.Name}'?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _products.Remove(product);
                RefreshGrid();
            }
        }

        private string GenerateNewArticle()
        {
            var lastArticle = _products.OrderByDescending(p => p.Article).FirstOrDefault()?.Article;
            if (string.IsNullOrEmpty(lastArticle)) return "A001";

            var numericPart = System.Text.RegularExpressions.Regex.Match(lastArticle, @"\d+").Value;
            if (int.TryParse(numericPart, out int num))
            {
                return $"{lastArticle.Substring(0, lastArticle.Length - numericPart.Length)}{(num + 1).ToString().PadLeft(numericPart.Length, '0')}";
            }
            return lastArticle + "1";
        }

        private List<Product> GetTestData()
        {
            return new List<Product>
            {
                new Product { Article = "D329H3", Name = "Туфли", Unit = "шт", Price = 1890.00m, DiscountPercent = 4, StockQuantity = 0, Description = "Туфли JHefsef стильные", PhotoPath = "8.jpg" },
                new Product { Article = "J384T6", Name = "Ботинки", Unit = "шт", Price = 3800.00m, DiscountPercent = 20, StockQuantity = 16, Description = "Женские белые ботинки", PhotoPath = "5.jpg" },
                new Product { Article = "D572U8", Name = "Туфли", Unit = "шт", Price = 4100.00m, DiscountPercent = 3, StockQuantity = 6, Description = "Туфли от студии DANEK", PhotoPath = "6.jpg" },
                new Product { Article = "F572H7", Name = "Ботинки", Unit = "шт", Price = 2700.00m, DiscountPercent = 2, StockQuantity = 14, Description = "Ботинки демисезонные мужские", PhotoPath = "7.jpg" },
                new Product { Article = "B320R5", Name = "Кроссовки", Unit = "шт", Price = 4300.00m, DiscountPercent = 2, StockQuantity = 6, Description = "Кроссовки NORM", PhotoPath = "9.jpg" },
                new Product { Article = "G432E4", Name = "Ботинки", Unit = "шт", Price = 2800.00m, DiscountPercent = 3, StockQuantity = 15, Description = "Ботинки супер", PhotoPath = "10.jpg" },
                new Product { Article = "F635R4", Name = "Туфли", Unit = "шт", Price = 3244.00m, DiscountPercent = 2, StockQuantity = 13, Description = "Красные Туфли Deffezzy стильные", PhotoPath = "2.jpg" },
                new Product { Article = "G783F5", Name = "Зимние кроссовки", Unit = "шт", Price = 5900.00m, DiscountPercent = 2, StockQuantity = 8, Description = "Зимние кроссовки HOLOD", PhotoPath = "4.jpg" },
                new Product { Article = "H782T5", Name = "Туфли", Unit = "шт", Price = 4499.00m, DiscountPercent = 4, StockQuantity = 5, Description = "Туфли Kareman высокие", PhotoPath = "3.jpg" },
                new Product { Article = "А112Т4", Name = "Ботинки", Unit = "шт", Price = 4990.00m, DiscountPercent = 3, StockQuantity = 6, Description = "Ботинки демисезонные Karatel", PhotoPath = "1.jpg" }
            };
        }

        private void ProductsGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var product = e.Row.Item as Product;
            if (product != null)
            {
                if (product.HasHighDiscount)
                {
                    e.Row.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2E8B57"));
                    e.Row.Foreground = Brushes.White;
                }
                else if (product.IsOutOfStock)
                {
                    e.Row.Background = Brushes.LightBlue;
                    e.Row.Foreground = Brushes.Black;
                }
                else
                {
                    e.Row.Background = Brushes.White;
                    e.Row.Foreground = Brushes.Black;
                }
            }
        }
    }
}