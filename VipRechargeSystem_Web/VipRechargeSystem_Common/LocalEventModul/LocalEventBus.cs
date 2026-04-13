using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VipRechargeSystem_Common.LocalEventModul
{
    public class LocalEventBus<T>
    {
        public delegate Task LocalEvent(T t);
        public event LocalEvent LocalEventHandle;
        public async Task Publish(T t)
        {
            await LocalEventHandle.Invoke(t);
        }
        public async Task Publish(T t, bool isExist)
        {
            await LocalEventHandle.Invoke(t);
        }
    }
}
