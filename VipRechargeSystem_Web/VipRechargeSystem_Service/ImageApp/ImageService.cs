using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.ImageApp
{
    public partial class ImageService
    {
        private readonly IRepository<Image> _imageRepository;

        public ImageService(IRepository<Image> imageRepository)
        {
            this._imageRepository = imageRepository;
        }
    }
}
