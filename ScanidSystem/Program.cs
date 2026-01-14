using Microsoft.EntityFrameworkCore;
using ScanidSystem.Configurations;
using ScanidSystem.DBContext;
using ScanidSystem.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// DbContext
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ERPDB")));

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactCorsPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// 🔥 All services in one place

builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 🔥 ORDER MAT BADALNA (VERY IMPORTANT)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("ReactCorsPolicy");

// 🔐 JWT auth (mandatory if JWT used)
// 🔥 THESE TWO LINES ARE MUST
app.UseAuthentication();
app.UseAuthorization();

// 🔥 Custom middlewares (after auth, before controllers)
app.UseApplicationMiddleware();

app.MapControllers();

app.Run();
