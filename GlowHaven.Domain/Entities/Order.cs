using GlowHaven.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace GlowHaven.Domain.Entities
{
    public class Order : EntityBase
    {
        public string UserId { get; private set; }
        public decimal TotalAmount { get; private set; }
        public OrderStatus Status { get; private set; }

        public ICollection<OrderItem> Items { get; private set; }
        public Order(string userId)
        {
            UserId = userId;
            Status = OrderStatus.Pending;
            Items = new List<OrderItem>();
        }

        public void AddItem(Guid productId, int quantity, decimal price)
        {
            Items.Add(new OrderItem(productId, quantity, price));
            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            TotalAmount = Items.Sum(x => x.UnitPrice * x.Quantity);
        }

        public void MarkAsPaid()
        {
            Status = OrderStatus.Paid;
        }

    }
}
