using Blazored.LocalStorage;
using Blazored.SessionStorage;
using Blazored.Toast;
using Microsoft.AspNetCore.Authentication.Cookies;
using Radzen;
using SHI.UI.Configuration;
using SHI.UI.Services;
using SHI.UI.Services.Base;


var builder = WebApplication.CreateBuilder(args);
var Configuration = builder.Configuration;

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
//builder.Services.AddSingleton<WeatherForecastService>();
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddHttpClient<IClient, Client>(cl => cl.BaseAddress = new Uri(Configuration["API_URL"])).ConfigurePrimaryHttpMessageHandler(_ => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; }
    });
}
else
{
    builder.Services.AddHttpClient<IClient, Client>(cl => cl.BaseAddress = new Uri(Configuration["API_URL"]));
}

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
builder.Services.AddBlazoredToast();
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
//builder.Services.AddAutoMapper(Assembly.GetEntryAssembly());
builder.Services.AddAutoMapper(typeof(MapperConfig));
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddScoped<MetricsService>();
builder.Services.AddRadzenComponents();
builder.Services.AddScoped<Radzen.DialogService>();
builder.Services.AddScoped<Radzen.NotificationService>();
builder.Services.AddScoped<Radzen.TooltipService>();
builder.Services.AddScoped<Radzen.ContextMenuService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Add Content Security Policy
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("Content-Security-Policy", "frame-ancestors 'self'");
    await next();
});

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();


app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
            name: "default",
            pattern: "{controller}/{action}");
    endpoints.MapControllers();
    endpoints.MapRazorPages();

});

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// Admin
//app.UseAuthentication();
//app.UseAuthorization();


app.Run();
