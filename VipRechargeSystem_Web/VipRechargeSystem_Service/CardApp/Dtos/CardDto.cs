using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Service.CardApp.Dtos
{
    public class CardDto
    {
        public long Id { get; set; }
        public string No { get; set; }
        public string MemberName { get; set; }
        public decimal? Money { get; set; }
        public int? Times { get; set; }
        public string StoreName { get; set; }
        public long StateId { get; set; }
        public string StateName { get; set; }
        public DateOnly CreateTime { get; set; }
        public DateOnly ExpirationTime { get; set; }
        public long StoreId { get; set; }
    }
}
