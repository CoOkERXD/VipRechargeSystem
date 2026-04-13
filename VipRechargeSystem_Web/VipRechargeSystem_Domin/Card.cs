using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class Card : BaseEntity
    {
        public string No { get; set; }
        public decimal? Money { get; set; } = 0;
        public int? Times { get; set; } = 0;
        public DateOnly CreateTime { get; set; }
        public DateOnly ExpirationTime { get; set; }
        public long StateId { get; set; }
        public long MemberId { get; set; }
        public long StoreId { get; set; }
    }
}
