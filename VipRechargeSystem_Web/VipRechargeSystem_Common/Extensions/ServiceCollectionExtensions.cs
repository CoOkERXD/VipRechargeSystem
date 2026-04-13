using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using VipRechargeSystem_Common.Enums;
using VipRechargeSystem_Common.IocTags;
using VipRechargeSystem_Core.IocTags;

namespace VipRechargeSystem_Common.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddRepository(this IServiceCollection services)
        {
            var assembly = Assembly.Load("VipRechargeSystem_Core");
            var implementType = assembly.GetTypes().FirstOrDefault(m => m.Name == "Repository`1");
            var interfaceType = implementType.GetInterface("IRepository`1").GetGenericTypeDefinition();
            if (implementType != null && interfaceType != null)
            {
                services.AddScoped(interfaceType, implementType);
            }
            return services;
        }
        public static IServiceCollection AddAppService(this IServiceCollection services)
        {
            var assembly = Assembly.Load("VipRechargeSystem_Service");
            var implementTypes = assembly.GetTypes().Where(m => !m.IsAbstract &&
                                                                !m.IsInterface &&
                                                                 m.IsAssignableTo(typeof(IocTag)));
            foreach (var implementType in implementTypes)
            {
                var interfaceType = implementType.GetInterfaces().Where(m => m != typeof(IocTag)).FirstOrDefault();
                if (interfaceType.IsAssignableTo(typeof(TransientTag))) 
                {
                    services.AddTransient(interfaceType, implementType);
                }
                if (interfaceType.IsAssignableTo(typeof(ScopedTag)))
                {
                    services.AddScoped(interfaceType, implementType);
                }
                if (interfaceType.IsAssignableTo(typeof(SingletonTag)))
                {
                    services.AddSingleton(interfaceType, implementType);
                }
            }
            return services;
        }
    }
}
