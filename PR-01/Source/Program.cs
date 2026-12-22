using WebApplication2;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

var app = builder.Build();
if (app.Configuration.GetValue<bool>("OpenBrowser")) LocalLaunch.OpenWhenReady(app);
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.Run();
