using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ScanidSystem.DBContext;
using ScanidSystem.Extensions;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

/* ======================================================
   CONTROLLERS
====================================================== */
builder.Services.AddControllers();
// 🔥 REQUIRED FOR SESSION
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;

    // 🔥 IMPORTANT FOR REACT + VITE PROXY
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

   // options.Cookie.SameSite = SameSiteMode.Strict;
    // options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

});

/* ======================================================
   DATABASE
====================================================== */
builder.Services.AddDbContext<ApplicationDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ERPDB"))
);

/* ======================================================
   CORS (DEV FRIENDLY – CHANGE IN PROD)
====================================================== */
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("http://localhost:5173", policy =>
//    {
//        policy
//            .AllowAnyOrigin()
//            .AllowAnyMethod()
//            .AllowAnyHeader();
//    });
//});
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactLocal", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});
/* ======================================================
   APPLICATION SERVICES (REPOSITORY, SERVICES, ETC)
====================================================== */
builder.Services.AddApplicationServices(builder.Configuration);

/* ======================================================
   JWT AUTHENTICATION
====================================================== */
builder.Services.AddJwtAuthentication(builder.Configuration);

/* ======================================================
   SWAGGER + JWT SUPPORT
====================================================== */
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ScanID ERP API",
        Version = "v1"
    });

    // 🔐 JWT in Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token like: Bearer {token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseStaticFiles();
/* ======================================================
   HTTP PIPELINE (ORDER IS VERY IMPORTANT)
===================                                          =================================== */
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

/* ======================================================
   CORS
====================================================== */
app.UseCors("ReactLocal");

/* ======================================================
   AUTHENTICATION & AUTHORIZATION
====================================================== */
app.UseAuthentication();   // 🔥 MUST COME FIRST
app.UseAuthorization();

/* ======================================================
   CUSTOM MIDDLEWARES
====================================================== */
app.UseApplicationMiddleware();

// 🔥 Session MUST be before controllers
app.UseSession();
/* ======================================================
   MAP CONTROLLERS
====================================================== */
app.MapControllers();

app.Run();
