using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Service.QRCoderApp.Dtos
{
    public class CreateQRCodeDto
    {
        public decimal? Money { get; set; }
        public int? Times { get; set; }
        public DateOnly ExpirationTime { get; set; }
        public long UserId { get; set; }
        public long StoreId { get; set; }
    }
}
