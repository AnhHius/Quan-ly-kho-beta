using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuanLyKho.Api.Data;
using QuanLyKho.Api.Middleware;
using QuanLyKho.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

// === CSDL trung tâm (Neon) - chứa danh sách công ty (Organizations) ===
builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("CatalogConnection")));

// === Nhóm 1: Đăng nhập & phân quyền ===
builder.Services.AddScoped<TenantResolver>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CurrentTenant>();

// TenantDbContext: connection string được chọn LÚC CHẠY (theo CurrentTenant, do TenantMiddleware điền vào)
builder.Services.AddDbContext<TenantDbContext>((sp, options) =>
{
    var currentTenant = sp.GetRequiredService<CurrentTenant>();
    var connStr = currentTenant.ConnectionString
        ?? builder.Configuration.GetConnectionString("CatalogConnection"); // fallback khi chưa xác định được tenant
    options.UseNpgsql(connStr);
});

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? "doi-chuoi-nay-trong-appsettings-Development-json-truoc-khi-dung-that";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "QuanLyKho.Api",
            ValidateAudience = true,
            ValidAudience = "QuanLyKho.Client",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true
        };
    });
builder.Services.AddAuthorization();

// Nhóm 2 (Nhập kho): // (để trống, nhóm 2 tự thêm dòng đăng ký của mình ở đây)
// Nhóm 3 (Xuất kho): // (để trống, nhóm 3 tự thêm dòng đăng ký của mình ở đây)
// Nhóm 4 (Dashboard): // (để trống, nhóm 4 tự thêm dòng đăng ký của mình ở đây)

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TenantMiddleware>(); // phải đứng SAU UseAuthentication/UseAuthorization

app.MapControllers();

app.Run();
