using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.WriteOffApp
{
    public partial class WriteOffService
    {
        public async Task<List<Image>> GetImages(params long[] ids)
        {
            var imgs = await _imageRepository.GetList(m => ids.Contains(m.Id) && !m.IsDeleted).ToListAsync();
            return imgs;
        }
    }
}
