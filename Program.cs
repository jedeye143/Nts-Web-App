using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["JWT:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JWT:SigningKey"]!)
            )
        };
    });

// Mobile development remove when production
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5108); // HTTP
    options.ListenAnyIP(7193, listenOptions => listenOptions.UseHttps()); // HTTPS
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Enable static file serving (wwwroot folder)
app.UseStaticFiles(); // for deeplink

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Custom middleware to handle JWT from query string or cookies - MUST run before authentication
app.Use(async (context, next) =>
{
    // Check if Authorization header is missing
    if (string.IsNullOrEmpty(context.Request.Headers.Authorization))
    {
        var token = context.Request.Query["token"].FirstOrDefault() ?? 
                   context.Request.Cookies["jwt_token"];
        
        if (!string.IsNullOrEmpty(token))
        {
            context.Request.Headers.Authorization = $"Bearer {token}";
            Console.WriteLine($"[DEBUG] JWT Token found and set in Authorization header");
        }
        else
        {
            Console.WriteLine($"[DEBUG] No JWT token found in query or cookies");
        }
    }
    else
    {
        Console.WriteLine($"[DEBUG] Authorization header already present");
    }
    
    await next();
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
