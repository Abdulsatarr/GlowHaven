using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowHaven.Domain.Entities
{
    public class Product : EntityBase
    {
       public string Name { get; private set; }

       public string Description { get; private set; }

         public decimal Price { get; private set; }     
        public decimal? DiscountPrice { get; private set; }

        public int StockQuntity { get; private set; }

        public Guid CategoryId { get; private set; }
        public Category Category { get; private set; }

        public string ImageUrl { get; private set; }
        public bool IsActive { get; private set; }
        public ICollection<ProductVariant> Variants { get; private set; }
        public ICollection<ProductImage> Images { get; private set; }
        public Product(string name, decimal price, decimal discountPrice, Guid categoryId)
        {
            Name = name;
            Price = price;
            DiscountPrice = discountPrice;
            CategoryId = categoryId;
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        //Behavior
        public void UpdateStock(int quantity)
            {
                if (quantity < 0)
                    throw new ArgumentException("Stock cannot be negative.");
    
                StockQuntity += quantity;
        }
        public decimal GetEffectivePrice()
        {
            return DiscountPrice ?? Price;
        }
    }
}
