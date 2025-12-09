using App.Repositories.Extentions;
using App.UI.RefitItems;
using Microsoft.Extensions.DependencyInjection;
using Refit;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddRefitClient<IUserClient>().ConfigureHttpClient(s => {
    var refitConnectionToString = builder.Configuration.GetSection(nameof(UrlOptions)).Get<UrlOptions>();
    s.BaseAddress = new Uri(refitConnectionToString!.UserClientUrl);
});

builder.Services.AddRepositoryExtentions(builder.Configuration);
builder.Services.AddServiceExtentions(builder.Configuration);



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
