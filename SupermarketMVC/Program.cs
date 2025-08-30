using SupermarketDAL.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<IStockRepository, StockRepository>(); //to mention before build

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
//convention based routing  when we route templates in a single(program .cs)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
//   stock/delete/12
//stock/add
app.MapControllerRoute(
 name: "route2",
 pattern: "Search/{action=Index}/{id?}");


app.Run();
