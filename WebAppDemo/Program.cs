using Microsoft.EntityFrameworkCore;
using WebAppDemo.Models;
using WebAppDemo.Services;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

var privateKey = builder.Configuration["RsaPrivateKey"];

builder.Services.AddSingleton(new RsaCryptoService(privateKey));
builder.Services.AddSingleton<ConnectionStringProvider>();
builder.Services.AddDbContextFactory<ApplicationDbContext>((provider, options) =>
{
    var connectionStringProvider = provider.GetRequiredService<ConnectionStringProvider>();
    options.UseSqlServer(connectionStringProvider.ConnectionString);
});
builder.Services.AddHttpClient<WebDemoApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7029/");
});

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMonHocService, MonHocService>();
builder.Services.AddScoped<IDbContextFactory<ApplicationDbContext>, DynamicDbContextFactory>();
builder.Services.AddControllersWithViews();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();