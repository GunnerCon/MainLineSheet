using System;
using System.Text;
using System.Text.Json.Serialization;
using DotNetEnv;
using MainLineSheet.Data;
using MainLineSheet.Hubs;
using MainLineSheet.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

Env.Load();

// Thêm CORS vào service
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins("http://localhost:5173",
                           "http://172.16.162.124:3000"
                           )
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
        //    .SetIsOriginAllowed(_ => true);
    });
});

builder.Configuration.AddEnvironmentVariables(); // Thêm hỗ trợ biến môi trường

var jwtKey = Environment.GetEnvironmentVariable("JWT__KEY");
Console.WriteLine($"🔐 JWT__KEY in use: {jwtKey}");

if (string.IsNullOrEmpty(jwtKey))
    Console.WriteLine("⚠️ JWT__KEY is not set. Using default key.");
else if (jwtKey.Length < 32)
    Console.WriteLine("⚠️ JWT__KEY is too short. Must be at least 32 characters.");

var keyBytes = Encoding.UTF8.GetBytes(jwtKey ?? "fallback-key-with-32-characters!!");

// Cấu hình DbContext với SQL Server
builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<MySqlDbContext>(options => 
    options.UseMySql(builder.Configuration.GetConnectionString("MySqlConnection"),
    new MySqlServerVersion(new Version(8, 0, 36))));

builder.Services.AddDbContext<MySqlDbContext2>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("MySqlConnection2"),
    new MySqlServerVersion(new Version(8, 0, 36))));

// Cấu hình xác thực JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "MainLineSheet",
            ValidAudience = "MainLineSheetClient",
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) &&
                  (path.StartsWithSegments("/notificationHub")))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddControllers();

builder.Services.AddControllers().AddJsonOptions(options => {
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

//Dang ký dịch vụ tùy chỉnh
builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<MonitorLineService>();
builder.Services.AddScoped<KaraMonitorLineService>();
builder.Services.AddScoped<APTService>();
builder.Services.AddScoped<HistoryStatusService>();
builder.Services.AddScoped<InspectionOrderInfoService>();
builder.Services.AddScoped<InspectionTeresaService>();
builder.Services.AddScoped<InspectionService>();



builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true; // Debug mode
    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
});

// builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();


builder.Services.AddEndpointsApiExplorer(); // cho swagger
// tich hop swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Nhập token dạng: Bearer {token}"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

app.UseCors("AllowAll");


// cau hinh middleware
app.MapHub<NotificationHub>("/notificationHub");
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseMiddleware<MainLineSheet.Middleware.TokenValidationMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();
