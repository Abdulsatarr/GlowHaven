using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowHaven.Domain.Entities
{
    public class ProductImage : EntityBase
    {
        public Guid ProductId { get; private set; }
        public string ImageUrl { get; private set; }
        public bool IsPrimary { get; private set; }
    }
}
