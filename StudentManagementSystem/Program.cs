using StudentManagementSystem.Data; // ✅ Updated namespace
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// 🔐 Load JWT settings from appsettings.json
var jwtSettings = builder.Configuration.GetSection("JwtSettings");

// 🌐 Add MVC, Session, EF Core, and Authentication
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

// 🔌 Configure EF Core with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔐 Authentication Setup
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],        // e.g., "UserService"
        ValidAudience = jwtSettings["Audience"],    // e.g., "StudentMS"
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]))
    };
});

// 📡 Named HttpClient for Microservices
builder.Services.AddHttpClient("UserServices", client =>
{
    client.BaseAddress = new Uri("http://localhost:5212"); // ✅ Your UserService API
});

builder.Services.AddHttpClient("StudentService1", client =>
{
    client.BaseAddress = new Uri("http://localhost:5061"); // ✅ Your StudentService1 API
});

// 🔨 Build App
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// 🔧 Routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
