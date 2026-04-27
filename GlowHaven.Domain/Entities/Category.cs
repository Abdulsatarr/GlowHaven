using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowHaven.Domain.Entities
{
    public class Category : EntityBase
    {
        public string Name { get; private set; }
        public string Description { get; private set; }

        public ICollection<Product> Products { get; private set; }
    }
}