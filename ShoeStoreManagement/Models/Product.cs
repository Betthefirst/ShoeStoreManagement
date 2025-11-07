using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStoreManagement.Models
{
    public class Product
    {
        public string Articul { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public string Supplier { get; set; }
        public string Manufacturer { get; set; }
        public string Category { get; set; }
        public decimal Discount { get; set; }
        public int StockQuantity { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }

        // Вычисляемое свойство для итоговой цены
        public decimal FinalPrice => Price * (1 - Discount / 100);

        // Свойство для проверки наличия скидки > 15%
        public bool HasHighDiscount => Discount > 15;

        // Свойство для проверки наличия на складе
        public bool IsOutOfStock => StockQuantity == 0;
    }
}
