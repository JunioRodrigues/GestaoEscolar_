using GestaoEscolarContext.DataLayer;
using GestaoEscolarContext.DataLayer.Configuration;
using GestaoEscolarContext.DataLayer.IRepository;
using GestaoEscolarContext.DataLayer.Repositories;
using GestaoEscolarModelo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.AddSession();

// Add services to the container.
builder.Services.AddControllersWithViews();

// Confirmar página
builder.Services.AddDbContext<EscolaContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("EscolarContext")));

// regista o Repository como servico
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Configurte middleware for identity with default password
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequiredLength = 5;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;

    // Isto permite bolquear a conta se tentar entrar varias vezes, determinando o numero de tentativas, os minutos e tambem aplicar para os novos utilizadores
    options.Lockout.MaxFailedAccessAttempts = 3;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
    options.Lockout.AllowedForNewUsers = true;

}).AddEntityFrameworkStores<EscolaContext>().AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    // Tempos de Inatividade
    //options.ExpireTimeSpan = TimeSpan.FromMinutes(1);
    options.SlidingExpiration = true;

    // Caminhos de Redirecionamento
    options.LoginPath = "/Account/Login";

    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Configure app to use authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

var scopeFactory = app.Services.GetRequiredService<IServiceScopeFactory>();
using (var scope = scopeFactory.CreateScope())
{
    var services = scope.ServiceProvider;
    await ConfigureIdentity.CriarUtilizadorAdminAsync(services);
}

app.MapStaticAssets();

app.UseSession();

app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "Admin/{controller=Home}/{action=Index}/{id?}"
    );

app.MapControllerRoute(
    name: "login",
    pattern: "{controller=Account}/{action=LogIn}"
    );

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
