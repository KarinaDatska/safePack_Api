using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using pakyvalniMaterialuApi.Data;
using pakyvalniMaterialuApi.Services;
using pakyvalniMaterialuApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 1. Реєстрація сервісів
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var allowedFrontendOrigins = new[]
{
    "http://localhost:5173",
    "http://127.0.0.1:5173",
    "http://localhost:5174",
    "http://127.0.0.1:5174",
    "http://localhost:3000",
    "http://127.0.0.1:3000"
};

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins(allowedFrontendOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.Configure<RouteOptions>(options => options.LowercaseUrls = true);

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>(); // Твій кошик
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var jwtSecret = builder.Configuration["Jwt:Secret"]
    ?? "dev-only-secret-for-safepack-local-auth-change-before-production";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "SafePack";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "SafePackShop";
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// 2. Будівництво додатку
var app = builder.Build();

// Глобальний перехоплювач помилок — завжди перший!
app.UseMiddleware<ExceptionMiddleware>();

// 3. Виклик Сидера
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.Migrate();
    DbSeeder.Seed(context);
}


// 4. Middleware конвеєра
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 1. Спочатку дозволяємо крос-доменні запити
app.UseCors("Frontend");

// 2. Додаємо цей рядок для роздачі картинок з папки wwwroot
app.UseStaticFiles();

// 3. Далі йде безпека та маршрутизація контролерів
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();