using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Service.CardApp.Dtos
{
    public class ChargeModel
    {
        public long CardId { get; set; }
        public decimal? Money { get; set; }
        public int? Times { get; set; }
        public DateOnly ExpirationTime { get; set; }
        public bool IsRecharge { get; set; }
        public long UserId { get; set; }
    }
}
