
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Authorization;
using Blazored.LocalStorage;
using Toolbelt.Blazor.Extensions.DependencyInjection;
using SharedClassLibrary.Identity;
using SharedClassLibrary.AppModels;
using MudBlazor.Services;
using LowCode_App.Components;
using LowCode_App.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddServerSideBlazor();

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddHeadElementHelper();

// builder.Services.AddRadzenComponents();
builder.Services.AddMudServices();


string  connStr = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new Exception("Нет строки подключения для Identity");

builder.Services.AddDbContextFactory<ApplicationContext>(options =>
    options.UseNpgsql(string.Format(connStr, Servers.DatabaseServer))
    .EnableDetailedErrors()       // Детализированные ошибки
    .LogTo(Console.WriteLine, LogLevel.Information)); // Логи в консоль

builder.Services.AddLogging(logging => 
{
    logging.AddConsole()
        .AddFilter("Microsoft.EntityFrameworkCore.Database.Command", LogLevel.Debug)
        .AddFilter("Npgsql", LogLevel.Debug);
});

builder.Services.AddIdentity<User, RoleCustom>(o =>
{
    o.Password.RequiredLength = 5;
    o.Password.RequireDigit = false;
    o.Password.RequireLowercase = false;
    o.Password.RequireUppercase = false;
    o.Password.RequireNonAlphanumeric = false;
}).AddEntityFrameworkStores<ApplicationContext>();


builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<HttpContextAccessor>();

builder.Services.AddScoped<ErrorHandlingService>();
builder.Services.AddScoped<ErrorHandlingHttpMessageHandler>();

builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

builder.Services.AddHttpClient(Servers.IndentityService, client =>
{
    client.BaseAddress = new Uri(Servers.IdentityUrl);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});

builder.Services.AddControllersWithViews();



var app = builder.Build();

app.UseExceptionHandler("/error/500");
app.UseStatusCodePagesWithReExecute("/error/{0}");

app.UseHeadElementServerPrerendering();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCookiePolicy();
app.UseRouting();
app.UseCors(builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.UseWebSockets();

app.MapControllers();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
    
app.Run();
