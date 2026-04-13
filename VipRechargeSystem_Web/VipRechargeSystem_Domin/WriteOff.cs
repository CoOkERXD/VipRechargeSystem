using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class WriteOff : BaseEntity
    {
        public decimal? Money { get; set; }
        public int? Times { get; set; }
        public DateTime Date { get; set; }
        public long UserId { get; set; }
        public long CardId { get; set; }
        public long StoreId { get; set; }
        public bool IsRecharge { get; set; }
    }
}