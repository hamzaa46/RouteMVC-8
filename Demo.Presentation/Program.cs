using BLL;
using BLL.Services.AttachementService;
using BLL.Services.Classes;
using BLL.Services.Interfaces;
using DAL.Data.Contexts;
using DAL.Repositories.Classes;
using DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Demo.Presentation
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            #region configration services 
            builder.Services.AddDbContext<AppDbContext>(op =>
            {
                
                op.UseSqlServer(builder.Configuration.GetConnectionString("DefaultconnectionString"));
                op.UseLazyLoadingProxies();


            });
            builder.Services.AddScoped<IDepartmentRepo,DepartmentRepo>();
            builder.Services.AddScoped<IDepartmentServices,DepartmentServices>();
            builder.Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            builder.Services.AddAutoMapper(E => E.AddProfile(new MappingProfilies()));
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<AttachementService, AttachementService>();
            builder.Services.AddScoped<IAttachementService, AttachementService>();

            #endregion

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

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
