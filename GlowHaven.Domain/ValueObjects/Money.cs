using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowHaven.Domain.ValueObjects
{
    public class Money : EntityBase
    {
        public decimal Amount { get; private set; }
        public string Currency { get; private set; }
        public Money(decimal amount, string currency)
        {
            if(amount < 0)
                throw new ArgumentException("Amount cannot be negative.");
            Amount = amount;

            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency cannot be empty.");
            Currency = currency;

        }
    }
}
