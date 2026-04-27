using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlowHaven.Domain.Entities
{
    public class Review : EntityBase
    {
        public Guid ProductId { get; private set; }
        public Guid UserId { get; private set; }
        public int Rating { get; private set; } // 1-10
        public string Comment { get; private set; }

    }
}
