using Microsoft.EntityFrameworkCore;
using ScanidSystem;
using ScanidSystem.Configurations;
using ScanidSystem.Controllers;
using ScanidSystem.DBContext;
using ScanidSystem.Email;
using ScanidSystem.IRepository;
using ScanidSystem.Models;
using ScanidSystem.Services;
using EmailService = ScanidSystem.Services.EmailService;
//using OtpService = ScanidSystem.Services.OtpService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<WeatherForecast>();

// Add services to the container.
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ERPDB")));
builder.Services.AddScoped<ISqlConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IOtpService, OtpService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IOtpRepository, OtpRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<I_errorLogger, _errorLogger>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<RequestAuditMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();
