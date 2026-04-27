using GlowHaven.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowHaven.Domain.Entities
{
    public class Payment
    {
       public Guid OrderId { get; private set; }
        public decimal Amount { get; private set; }
        public string TransactionId { get; private set; }
        public string PaymentMethod { get; private set; }
       public DateTime PaymentDate { get; private set; }
        public PaymentStatus Status { get; private set; }

        public Payment(Guid orderId, decimal amount, string paymentMethod)
       {
           OrderId = orderId;
           Amount = amount;
           PaymentMethod = paymentMethod;
           PaymentDate = DateTime.UtcNow;
       }
    }
}
