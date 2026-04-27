using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowHaven.Domain.Entities
{
    public class Cart : EntityBase
    {
        public Guid UserId { get; private set; }
        public ICollection<CartItem> Items { get; private set; }


        public decimal GetTotalPrice()
        {
            return Items.Sum(i => i.GetTotalPrice());
        }
    }
}
