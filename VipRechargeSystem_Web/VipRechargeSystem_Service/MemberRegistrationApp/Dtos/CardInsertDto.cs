using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Service.MemberRegistrationApp.Dtos
{
    public class CardInsertDto
    {
        public decimal? Money { get; set; } = 0;
        public int? Times { get; set; } = 0;
        public DateOnly ExpirationTime { get; set; }
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public char Gender { get; set; }
        public long UserId { get; set; }
        public long StoreId { get; set; }
    }
}
