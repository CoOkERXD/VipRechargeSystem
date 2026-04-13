using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.RechargePlanApp.Dtos;
using VipRechargeSystem_Service.RechargePlanApp.Interface;

namespace VipRechargeSystem_Service.RechargePlanApp
{
    public class RechargePlanService : IRechargePlanService
    {
        private readonly IRepository<RechargePlan> _recahrgeRepository;
        private readonly IMapper _mapper;

        public RechargePlanService(IRepository<RechargePlan> recahrgeRepository, IMapper mapper)
        {
            this._recahrgeRepository = recahrgeRepository;
            this._mapper = mapper;
        }
        public async Task<List<RechargePlanDto>> GetRechargePlanDtosAsync(long storeId)
        {
            var recharges = await _recahrgeRepository.GetList(m => m.StoreId == storeId && !m.IsDeleted).OrderBy(m => m.ChargeMoney).ToListAsync();
            var dtos = _mapper.Map<List<RechargePlanDto>>(recharges);
            return dtos;
        }
        public async Task<List<RechargePlan>> GetRechargePlansAsync(params long[] storeId)
        {
            var plans = await _recahrgeRepository.GetList(m => storeId.Contains(m.StoreId) && !m.IsDeleted).ToListAsync();
            return plans;
        }
        public async Task<List<RechargePlan>> GetRechargePlansByGuidAsync(params string[] guid)
        {
            var plans = await _recahrgeRepository.GetList(m => guid.Contains(m.Guid) && !m.IsDeleted).ToListAsync();
            return plans;
        }
        public async Task<bool> AddRechargePlanAsync(List<RechargePlanAdd> rechargePlanAdds)
        {
            //List<RechargePlan> rechargePlans = new List<RechargePlan>();
            using TransactionScope transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                var existPlans = await GetRechargePlansAsync(rechargePlanAdds.Select(m => m.StoreId).ToArray());
                var rechargePlans = _mapper.Map<List<RechargePlan>>(rechargePlanAdds);
                for (int i = existPlans.Count - 1; i >= 0; i-- )
                {
                    var plan = existPlans[i];
                    var samePlan = rechargePlans.Where(m => m.Guid == plan.Guid).FirstOrDefault();
                    if (samePlan != null)
                    {
                        if (plan != samePlan)
                        {
                            var updatePlan = (await GetRechargePlansByGuidAsync(samePlan.Guid)).FirstOrDefault();
                            updatePlan.Times = samePlan.Times;
                            updatePlan.ChargeMoney = samePlan.ChargeMoney;
                            await _recahrgeRepository.UpdateAsync(updatePlan);
                        }
                        existPlans.Remove(plan);
                        rechargePlans.Remove(samePlan);
                    }
                }
                foreach (var plan in existPlans)
                {
                    foreach (var rechargePlan in rechargePlans)
                    {
                        if (plan.Guid == rechargePlan.Guid)
                        {
                            existPlans.Remove(plan);
                            rechargePlans.Remove(rechargePlan);
                            break;
                        }
                    }
                }

                foreach (var rechargePlan in rechargePlans)
                {
                    rechargePlan.Guid = Guid.NewGuid().ToString();
                    await _recahrgeRepository.AddAsync(rechargePlan);
                }

                foreach (var plan in existPlans)
                {
                    plan.IsDeleted = true;
                    await _recahrgeRepository.UpdateAsync(plan);
                }
                transactionScope.Complete();
                return true;
            }
            catch (Exception)
            {
                return false;
                throw;
            }
        }
    }
}
