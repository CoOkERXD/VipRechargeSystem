using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.WriteOffApp.Dtos
{
    public class WriteOffDto
    {
        public long Id { get; set; }
        public decimal? Money { get; set; }
        public int? Times { get; set; }
        public string MemberName { get; set; }
        public string StoreName { get; set; }
        public string UserName { get; set; }
        public string ImgUrl { get; set; }
        public DateTime Date { get; set; }
        public long CardId { get; set; }
        public long UserId { get; set; }
        public long StoreId { get; set; }
        public bool IsRecharge { get; set; }
        //public string MemberGuid { get; set; }
    }
}
