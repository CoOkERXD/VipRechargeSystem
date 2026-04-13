using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.CardApp
{
    public partial class CardService
    {
        public async Task<List<Image>> GetImagesAsync(params string[] guids)
        {
            var images = await _imageRepository.GetList(m => guids.Contains(m.OwnerId) && !m.IsDeleted).ToListAsync();
            return images;
        }
    }
}
