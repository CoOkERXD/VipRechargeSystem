using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Domain;
using VipRechargeSystem_Service.IncomeApp.Interface;

namespace VipRechargeSystem_Service.IncomeApp
{
    public class IncomeService : IIncomeService
    {
        private readonly IRepository<Income> _incomeRepository;

        public IncomeService(IRepository<Income> _incomeRepository)
        {
            this._incomeRepository = _incomeRepository;
        }
        public async Task<Income> GetTodayIncomeAsync(DateOnly date)
        {
            var todayIncome = await _incomeRepository.GetFirst(m => m.Date == date).FirstOrDefaultAsync();
            if (todayIncome == null)
            {
                Income income = new Income()
                {
                    Date = DateOnly.FromDateTime(DateTime.Now),
                    Money = 0,
                    Times = 0,
                };
                await _incomeRepository.AddAsync(income);
            }
            return todayIncome;
        }
    }
}
