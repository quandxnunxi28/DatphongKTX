using HostelProject.Controllers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedMemoryCache(); // 1. Cấu hình Cache phân tán
builder.Services.AddSession(options =>
{
    // 2. Cấu hình tùy chọn Session
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Đặt thời gian chờ của Session
    options.Cookie.HttpOnly = true; // Bảo mật Cookie Session
    options.Cookie.IsEssential = true; // Cookie Session cần thiết cho ứng dụng
});
// Add services to the container.
builder.Services.AddControllersWithViews();
//builder.Services.AddControllersWithViews(options =>
//{
//    options.Filters.Add(new LoginRequiredAttribute());
//});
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
app.UseSession(); 
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
