using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Service.CardApp.Dtos
{
    public class CardUpdateDate
    {
        public long CardId { get; set; }
        public DateOnly Date { get; set; }
    }
}
