using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Service.MemberApp.Dtos
{
    public class CardForeMore
    {
        public long Id { get; set; }
        public decimal? Money { get; set; } = 0;
        public int? Times { get; set; } = 0;
        public DateOnly ExpirationTime { get; set; }
    }
}
