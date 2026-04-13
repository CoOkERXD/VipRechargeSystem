using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Service.LicenseApp
{
    public partial class LicenseService
    {
        private readonly IRepository<LicenseCode> _licenseRepository;

        public LicenseService(IRepository<LicenseCode> licenseRepository)
        {
            this._licenseRepository = licenseRepository;
        }
    }
}
