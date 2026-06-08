using HighwayInspection.Application.Subdomain.QualityInspection;
using HighwayInspection.EntityFrameworkCore;
using HighwayInspection.EntityFrameworkCore.Subdomain.QualityInspection;
using HighwayInspection.Domain.Subdomain.QualityInspection;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 配置 MySQL 数据库
builder.Services.AddDbContext<HighwayInspectionDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("Default"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("Default"))));

// 注册仓储和服务
builder.Services.AddScoped<IInspectionReportRepository, InspectionReportRepository>();
builder.Services.AddScoped<IInspectionReportAppService, InspectionReportAppService>();

// 配置 CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// 配置 Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "HighwayInspection API", Version = "v1" });
});

var app = builder.Build();

// 启用 Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "HighwayInspection API v1");
    c.RoutePrefix = string.Empty;
});

app.UseCors("AllowAll");
app.MapControllers();

app.Run();
