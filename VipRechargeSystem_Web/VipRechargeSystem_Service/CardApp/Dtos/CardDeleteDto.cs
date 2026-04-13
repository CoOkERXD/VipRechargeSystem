using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Service.CardApp.Dtos
{
    public class CardDeleteDto
    {
        public long MemberId { get; set; }
        public long StoreId { get; set; }
    }
}
