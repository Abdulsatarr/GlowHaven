using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowHaven.Domain.Entities
{
    public class ProductVariant : EntityBase
    {
        public Guid ProductId { get; private set; }
        public Product Product { get; private set; }
        public string Size { get; private set; }
        public string Color { get; private set; }
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }

    }
}
