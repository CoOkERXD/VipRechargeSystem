using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Service.WriteOffApp.Dtos
{
    public class CardWriteOffDto
    {
        public List<WriteOffDto> WriteOffDtos { get; set; }
        public decimal? SumMoney { get; set; }
        public int ChargeCount { get; set; }
        public int DebitCount { get; set; }
        public long? MemberId { get; set; }
        public long? CardId { get; set; }
    }
}
