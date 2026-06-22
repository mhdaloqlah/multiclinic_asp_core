using Microsoft.EntityFrameworkCore;

using Clinic.DataAccess.Repository.IRepository;
using Clinic.DataAccess.Repository;
using Clinic.DataAccess;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddCors(
    c =>
    {
        c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()); ;
    }
    );
builder.Services.AddScoped<IUnitOfwork, UnitOfWork>();
builder.Services.AddHttpContextAccessor();


builder.Services.AddDbContext<ClinicDBContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("ClinicDBConn")));
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(20);//You can set Time   
});
//builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
var app = builder.Build();


// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseDeveloperExceptionPage();
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}
//app.UseDeveloperExceptionPage();
//app.UseDatabaseErrorPage();

//app.UseHttpsRedirection();

app.UseDeveloperExceptionPage();
app.UseDatabaseErrorPage();

app.UseCors("AllowOrigin");
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
