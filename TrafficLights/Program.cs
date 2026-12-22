using TrafficLights.Options;
using TrafficLights.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Roboflow settings come from configuration (user-secrets, environment variables or appsettings).
// The API key is never stored in source code.
builder.Services.Configure<RoboflowOptions>(
    builder.Configuration.GetSection(RoboflowOptions.SectionName));

builder.Services.AddHttpClient<IDetectionService, RoboflowDetectionService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});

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
