using Microsoft.EntityFrameworkCore;
using BooKStoreDiHon.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// 1. BẮT BUỘC THÊM DÒNG NÀY: Để hệ thống đăng ký và nhận diện các API Controller
builder.Services.AddControllers();

builder.Services.AddDbContext<BookStoreContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BookStoreConn")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

// 2. BẮT BUỘC THÊM DÒNG NÀY: Mở đường dẫn định tuyến (Routing) cho các file Controller của bạn
app.MapControllers();

app.Run();