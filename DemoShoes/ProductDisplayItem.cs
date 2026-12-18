using System;
using System.IO;
using System.Windows;
using System.Windows.Media;

namespace DemoShoes
{
    public class ProductDisplayItem
    {
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string CategoryAndName { get; set; }
        public string DescriptionText { get; set; }
        public string ManufacturerText { get; set; }
        public string SupplierText { get; set; }
        public decimal BasePrice { get; set; }
        public decimal FinalPrice { get; set; }
        public bool HasDiscount { get; set; }
        public string BasePriceFormatted { get; set; }
        public string FinalPriceFormatted { get; set; }
        public Visibility BasePriceVisibility { get; set; }
        public string UnitText { get; set; }
        public int TotalQuantity { get; set; }
        public string StockText { get; set; }
        public int DiscountPercent { get; set; }
        public string DiscountText { get; set; }
        public string ImagePath { get; set; }
        public Brush RowBackground { get; set; }

        public static ProductDisplayItem FromEntity(Product product)
        {
            ProductDisplayItem item = new ProductDisplayItem();
            item.ProductId = product.ID;
            item.Article = product.Articl;

            string categoryName = product.ProductCategory != null ? product.ProductCategory.Name : string.Empty;
            item.CategoryAndName = categoryName + " | " + product.Name;

            string description = string.IsNullOrWhiteSpace(product.Description) ? "Описание отсутствует" : product.Description;
            item.DescriptionText = "Описание товара: " + description;

            string manufacturer = product.Manufactures != null ? product.Manufactures.Name : string.Empty;
            item.ManufacturerText = "Производитель: " + manufacturer;

            string supplier = product.Supliers != null ? product.Supliers.Name : string.Empty;
            item.SupplierText = "Поставщик: " + supplier;

            decimal price = Convert.ToDecimal(product.Price);
            int discount = Convert.ToInt32(product.Discount);

            item.BasePrice = price;
            item.DiscountPercent = discount;
            item.HasDiscount = discount > 0;

            if (item.HasDiscount)
            {
                decimal discountFactor = 1m - (discount / 100m);
                item.FinalPrice = Math.Round(price * discountFactor, 2);
                item.BasePriceFormatted = price.ToString("N2") + " руб.";
                item.FinalPriceFormatted = item.FinalPrice.ToString("N2") + " руб.";
                item.BasePriceVisibility = Visibility.Visible;
            }
            else
            {
                item.FinalPrice = price;
                item.BasePriceFormatted = string.Empty;
                item.FinalPriceFormatted = price.ToString("N2") + " руб.";
                item.BasePriceVisibility = Visibility.Collapsed;
            }

            string unitName = string.IsNullOrWhiteSpace(product.UnitMeasurement_) ? "шт." : product.UnitMeasurement_;
            item.UnitText = "Единица измерения: " + unitName;

            int stockSum = Convert.ToInt32(product.QuantityStocke);
            item.TotalQuantity = stockSum;
            item.StockText = "Количество на складе: " + stockSum;
            item.DiscountText = discount + "%";

            item.ImagePath = ResolvePhotoPath(product.CoverPath);
            item.RowBackground = ResolveRowBackground(stockSum, discount);

            return item;
        }

        private static string ResolvePhotoPath(string photoFileName)
        {
            if (!string.IsNullOrWhiteSpace(photoFileName))
            {
                string trimmedName = photoFileName.Trim();
                string diskPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", trimmedName);
                if (File.Exists(diskPath))
                    return diskPath;
                return "/Resources/" + trimmedName;
            }

            string placeholderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "picture.png");
            if (File.Exists(placeholderPath))
                return placeholderPath;

            return "/Resources/picture.png";
        }

        private static Brush ResolveRowBackground(int totalQuantity, int discountPercent)
        {
            BrushConverter converter = new BrushConverter();
            if (totalQuantity <= 0)
                return (Brush)converter.ConvertFromString("#ADD8E6");     // нет на складе
            if (discountPercent > 15)
                return (Brush)converter.ConvertFromString("#2E8B57");     // скидка больше 15%
            return (Brush)converter.ConvertFromString("#FFFFFF");
        }
    }
}