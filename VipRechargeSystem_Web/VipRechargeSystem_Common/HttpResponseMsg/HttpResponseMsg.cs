using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Common.HttpResponseMsg
{
    public class HttpResponseMsg
    {
        public string Msg { get; set; }
        public int StatusCode { get; set; }
        public dynamic Data { get; set; }
    }
}
