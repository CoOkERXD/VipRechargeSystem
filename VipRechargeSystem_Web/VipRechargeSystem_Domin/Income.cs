using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Domain
{
    public class Income : BaseEntity
    {
        public decimal? Money { get; set; }
        public int? Times { get; set; }
        public DateOnly Date { get; set; }
    }
}
