using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.MemberApp
{
    public partial class MemberService
    {
        public async Task<List<Image>> GetMemberImagesAsync(params long[] ids)
        {
            var images = await _imageRepository.GetList(m => ids.Contains(m.Id) && !m.IsDeleted).ToListAsync();
            return images;
        }
    }
}
