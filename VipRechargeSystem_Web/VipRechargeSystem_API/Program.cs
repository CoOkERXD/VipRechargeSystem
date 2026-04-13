
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ShardingCore;
using VipRechargeSystem_Common.TokenModule;
using VipRechargeSystem_Core.Core;
using VipRechargeSystem_Core.Repository;
using VipRechargeSystem_Service.MemberApp;
using VipRechargeSystem_Service.MemberApp.Interface;
using AutoMapper;
using VipRechargeSystem_Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using VipRechargeSystem_Service.UserApp.@interface;
using VipRechargeSystem_Service.UserApp;
using VipRechargeSystem_Service.WriteOffApp.Interface;
using VipRechargeSystem_Service.WriteOffApp;
using VipRechargeSystem_Service.CardApp.Interface;
using VipRechargeSystem_Service.CardApp;
using VipRechargeSystem_Service.RechargePlanApp;
using VipRechargeSystem_Service.RechargePlanApp.Interface;
using VipRechargeSystem_Common.Extensions;
using QRCoder;
using VipRechargeSystem_Common.LocalEventModul;
using VipRechargeSystem_API.Middleware;
using Serilog;

namespace VipRechargeSystem_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration) // 从 appsettings.json 读取配置（可选）
    .MinimumLevel.Information()                    // 设置最低日志级别
    .WriteTo.Console()                             // 同时输出到控制台（方便开发调试）
    .WriteTo.File(
        path: "logs/log-.txt",                     // 文件路径
        rollingInterval: RollingInterval.Day,      // 按天分割文件（每天生成一个新文件）
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}" // 自定义输出格式
    )
);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddRepository();
            builder.Services.AddAppService();
            builder.Services.AddScoped(typeof(LocalEventBus<>));
            builder.Services.AddTransient(typeof(QRCodeGenerator));
            builder.Services.AddCors(option => option.AddPolicy("Default", policy => policy.AllowAnyHeader().AllowAnyHeader().AllowAnyOrigin()));
            builder.Services.AddDbContext<VipRechargeSystemDbContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
            });
            builder.Configuration.GetSection("Jwt").Get<JwtTokenModel>();
            builder.Services.AddAutoMapper(typeof(VipRechargeSystemProfile));

            var token = builder.Configuration.GetSection("Jwt").Get<JwtTokenModel>();
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).
    AddJwtBearer(opt =>
    {
        opt.RequireHttpsMetadata = false;
        opt.SaveToken = true;
        opt.TokenValidationParameters = new()
        {
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(token.Security)),
            ValidIssuer = token.Issuer,
            ValidAudience = token.Audience,
            ValidateLifetime = true,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role,
        };
        opt.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                var result = "{\"code\":401,\"error\":\"无权限\"}";
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.WriteAsync(result);
                return Task.FromResult(0);
            }
        };
    }
);

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "VipRechargeSystem.Web", Version = "v1" });

                // 添加安全定义
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "格式：Bearer {token}",
                    Name = "Authorization", // 默认的参数名
                    In = ParameterLocation.Header,// 放于请求头中
                    Type = SecuritySchemeType.ApiKey,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                // 添加安全要求
                c.AddSecurityRequirement(new OpenApiSecurityRequirement{
                   {
                        new OpenApiSecurityScheme{
                             Reference = new OpenApiReference{
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    }, new string[]{}
                   }
                });
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseCors("Default");
            app.UseHttpsRedirection();
            app.UseMiddleware<GlobalExceptionMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
