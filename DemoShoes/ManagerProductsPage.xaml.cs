using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DemoShoes
{
    public partial class ManagerProductsPage : Page
    {
        public ManagerProductsPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                List<Product> products = Core.Context.Product.ToList();
                List<ProductDisplayItem> items = products.Select(p => ProductDisplayItem.FromEntity(p)).ToList();
                ProductsListView.ItemsSource = items;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Раздел просмотра заказов будет реализован на следующем этапе.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
