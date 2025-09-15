using HunterGym.BLL.Mapping;
using HunterGym.BLL.Service.Abstraction;
using HunterGym.BLL.Service.Implementation;
using HunterGym.DAL.DB;
using HunterGym.DAL.Repo.Abstraction;
using HunterGym.DAL.Repo.Implementation;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Microsoft.AspNetCore.Identity;
using HunterGym.Seed;

namespace HunterGym
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //DB
            builder.Services.AddDbContext<ApplicationDBcontext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // repo and service
            builder.Services.AddHttpContextAccessor();
            // Set the EPPlus license context (do this once at application startup)
            builder.Services.AddScoped<IMemberRepo, MemberRepo>();
            builder.Services.AddScoped<IMemberService, MemberService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            // Add AutoMapper for object mapping
            builder.Services.AddAutoMapper(x => x.AddProfile(new MyProfile()));
            //add session to show user name afterlogin
            builder.Services.AddSession();
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDBcontext>()
            .AddDefaultTokenProviders();



            var app = builder.Build();

            // Seed Accounts 

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<Program>>();

                try
                {
                    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                    var dbContext = services.GetRequiredService<ApplicationDBcontext>();

                    await DataSeeder.SeedAsync(userManager, roleManager, dbContext, logger);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while seeding the database.");
                }
            }
            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
