using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyModel;
using ShardingCore.Core.VirtualRoutes.TableRoutes.RouteTails.Abstractions;
using ShardingCore.Sharding.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Threading.Tasks;
using VipRechargeSystem_Domain;

namespace VipRechargeSystem_Core.Core
{
    public class VipRechargeSystemDbContext : DbContext, IShardingTableDbContext
    {
        public VipRechargeSystemDbContext()
        {

        }
        public VipRechargeSystemDbContext(DbContextOptions<VipRechargeSystemDbContext> options) : base(options)
        {

        }

        public IRouteTail RouteTail { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=VipRechargeSystem;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            try
            {
                var assemblys = DependencyContext.Default.CompileLibraries.Where(l => !l.Serviceable && l.Type != "package" && l.Type == "project");
                foreach (var assembly in assemblys)
                {
                    AssemblyLoadContext.Default.LoadFromAssemblyName(new AssemblyName(assembly.Name))
                            .GetTypes()
                            .Where(t =>
                            t.GetTypeInfo().BaseType != null
                            && t.BaseType == typeof(BaseEntity)
                            && !t.IsAbstract)
                            .ToList().ForEach(t =>
                            {
                                modelBuilder.Entity(t);
                            });
                }
            }
            catch (Exception)
            {

                throw;
            }
            base.OnModelCreating(modelBuilder);
        }
    }
}
