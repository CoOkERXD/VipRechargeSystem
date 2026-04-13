using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.UserApp
{
    public partial class UserService
    {
        public async Task<Image> GetImageAsync(string guid)
        {
            var image = await _imageRepository.GetFirst(m => m.OwnerId == guid && !m.IsDeleted).FirstOrDefaultAsync();
            return image;
        }
    }
}
