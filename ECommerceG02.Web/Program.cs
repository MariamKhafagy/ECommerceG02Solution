
using ECommerce.Persistence.Contexts;
using ECommerceG02.Domain.Models.Identity;
using ECommerce.Persistence.Repos;
using ECommerce.Persistence.Seed;
using ECommerce.Persistence.UOW;
using ECommerceG02.Abstruction.IServices;
using ECommerceG02.Domain.Contracts.Repos;
using ECommerceG02.Domain.Contracts.Seed;
using ECommerceG02.Domain.Contracts.UOW;
using ECommerceG02.Service.MappingProfiles;
using ECommerceG02.Service.Services;
using ECommerceG02.Shared.ErrorModels;
using ECommerceG02.Web.Custom_MiddleWares;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Threading.Tasks;

namespace ECommerceG02.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            #region Starts with AddOPenApi
            //  builder.Services.AddOpenApi();
            #endregion
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            #region DataBases Connections
            builder.Services.AddDbContext<StoreDbContext>(options => 
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            
            });

            //Security
            builder.Services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));

            });
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
                            .AddEntityFrameworkStores<StoreIdentityDbContext>();

            builder.Services.AddSingleton<IConnectionMultiplexer>((_) =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection"));
            });
            #endregion
            #region Businesses  Services
            builder.Services.AddScoped<IDataSeeding, DataSeeding>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            #endregion

            builder.Services.Configure<ApiBehaviorOptions>((options) =>
            {
                options.InvalidModelStateResponseFactory = (context) =>
                {
                    var Errors = context.ModelState.Where(M => M.Value.Errors.Any())
                               .Select(M => new ValidationError()
                               { 
                                 Field = M.Key,
                                 Errors=M.Value.Errors.Select(e=>e.ErrorMessage)
                               
                               });
                    var Response = new ValidationErrorToReturn()
                    {
                        ValidationErrors = Errors
                    };
                    return new BadRequestObjectResult(Response);

                };
            
            });
            builder.Services.AddAutoMapper(m => m.AddProfile(new ProjectProfile(builder.Configuration)));

            

            var app = builder.Build();
            #region Dataseeding replaced by he Sentence after that 
            // var Scope = app.Services.CreateScope();
            // var ObjectSeeding = Scope.ServiceProvider.GetRequiredService<IDataSeeding>();

            //await ObjectSeeding.DataSeedAsync();
            #endregion
            await InitializeDBAsync(app);

            // Configure the HTTP request pipeline.
            #region Start withopenApi
            //if (app.Environment.IsDevelopment())
            //{
            //    app.MapOpenApi();
            //}
            #endregion

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            app.UseMiddleware<CustomExceptionMiddleware>();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.MapControllers();

            app.Run();


        }
        public static async Task InitializeDBAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();

            await dataSeeding.DataSeedAsync();
            await dataSeeding.IdentityIntializeAsync();
           
        }
    }
}
