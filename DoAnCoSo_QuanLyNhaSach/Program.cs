using AppAPI.IServices;
using DoAnCoSo_QuanLyNhaSach.EFRepositories;
using DoAnCoSo_QuanLyNhaSach.IRepositories;
using DoAnCoSo_QuanLyNhaSach.Models;
using DoAnCoSo_QuanLyNhaSach.ViewModels.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

var AllowSpecificOrigins = "_allowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("https://localhost:5001").AllowAnyHeader()
            .AllowAnyMethod();
        });
});
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo()
    {
        Title = "Example API",
        Version = "v1",
        Description = "An example of an ASP.NET Core Web API",
        Contact = new OpenApiContact
        {
            Name = "Example Contact",
            Email = "example@example.com",
            Url = new Uri("https://example.com/contact"),
        },
    });
});


builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));

builder.Services.AddScoped<IChiTietHoaDonRepository, EFChiTietHoaDonRepository>();
builder.Services.AddScoped<IChiTietGioHangRepository, EFChiTietGioHangRepository>();
builder.Services.AddScoped<IGioHangRepository, EFGioHangRepository>();
builder.Services.AddScoped<IQuyDoiDiemRepository, EFQuyDoiDiemRepository>();
builder.Services.AddScoped<IKhuyenMaiRepository, EFKhuyenMaiRepository>();
builder.Services.AddScoped<IHoaDonRepository, EFHoaDonRepository>();
builder.Services.AddScoped<IKhachHangRepository, EFKhachHangRepository>();
builder.Services.AddScoped<ILishSuTichDiemRepository, EFLishSuTichDiemRepository>();
builder.Services.AddScoped<ILoaiSPRepository, EFLoaiSPRepository>();
builder.Services.AddScoped<INhanVienRepository, EFNhanVienRepository>();
builder.Services.AddScoped<IQuanLyNguoiDungRopository, EFQuanLyNguoiDungRepository>();
builder.Services.AddScoped<ISanPhamRepository, EFSanPhamRepository>();
builder.Services.AddScoped<IVoucherRepository, EFVoucherRepository>();
builder.Services.AddScoped<IThongKeRepository, EFThongKeRepository>();
builder.Services.AddScoped<IVaiTroRepository, EFVaiTroRepository>();
builder.Services.AddScoped<ILoaiSPRepository, EFLoaiSPRepository>();
builder.Services.AddScoped<ITacGiaRepository, EFTacGiaRepository>();
builder.Services.AddScoped<IDanhGiaRepository, EFDanhGiaRepository>();
builder.Services.AddScoped<IMailRepository, EFMailRepository>();


builder.Services.AddControllersWithViews().AddNewtonsoftJson(options => options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(option =>
    {
        option.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
    });
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCors(AllowSpecificOrigins);

app.MapControllers();


app.Run();