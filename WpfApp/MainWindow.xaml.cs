using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using pgDataAccess.Data;
using pgDataAccess.Models;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        private AppDbContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadProducts();
        }

        private void LoadProducts()
        {
            var products = _context.Products.ToList();
            string imageFolder = @"C:\Users\Admin\Desktop\exam_20260411-main\WpfApp\images";

            foreach (var p in products)
            {
                if (!string.IsNullOrEmpty(p.PhotoPath))
                {
                    p.FullPhotoPath = System.IO.Path.Combine(imageFolder, p.PhotoPath);
                }
                else
                {
                    p.FullPhotoPath = System.IO.Path.Combine(imageFolder, "picture.png");
                }
            }

            ProductsGrid.ItemsSource = products;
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