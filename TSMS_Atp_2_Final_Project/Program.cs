using System.Data.Entity;
using System.Linq;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TSMS_Atp_2_Final_Project.Data;
using TSMS_Atp_2_Final_Project.Models.Com.Tsms;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        // ASP.NET MVC 5 wrote JSON property names as declared; keep them (no camelCase).
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.DictionaryKeyPolicy = null;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

// Replaces System.Web session state (Session["..."]).
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// EF6 context, one instance per request (controllers used to create it with "new").
builder.Services.AddSingleton<TsmsDbContextFactory>();
builder.Services.AddScoped(sp => sp.GetRequiredService<TsmsDbContextFactory>().Create());

var app = builder.Build();

// Work of Global.asax Application_Start: database initializer and warm-up query.
Database.SetInitializer(new DBSeeder());
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TsmsDBContext>();
    db.Users.ToList();
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Content/, Scripts/ and fonts/ now live under wwwroot with the same names.
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.MapControllerRoute(
    name: "Default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
