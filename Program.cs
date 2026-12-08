using CarSales.Database;
using CarSales.Models.Identity;
using CarSales.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;

namespace CarSales
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Logging.AddSimpleConsole(options =>
            {
                options.SingleLine = true;
                options.TimestampFormat = "yyyy-MM-dd HH:mm:ss ";
                options.UseUtcTimestamp = true;
            });

            string connectionString = builder.Configuration.GetValue<string>("ConnectionString") ?? throw new Exception("No Connection String provided.");

            builder.Services.AddTransient<IEmailSender<IdentityUserModel>, EmailService>();
            builder.Services.AddScoped<CarService>();

            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
            });
            builder.Services.AddAntiforgery(options =>
            {
                options.SuppressXFrameOptionsHeader = true;
            });
            builder.Services.AddDbContext<DatabaseContext>(options =>
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
            
            builder.Services.AddAuthentication();
            builder.Services.AddAuthorization();

            builder.Services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                options.AddPolicy("fixed", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 30,
                        Window = TimeSpan.FromSeconds(10)
                    }));

                options.AddPolicy("login", context => RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(1)
                    }));
            });

            builder.Services.AddIdentity<IdentityUserModel, IdentityRoleModel>(
                options =>
            {
                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 8;

                // User settings
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+%";
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedAccount = false;
                options.SignIn.RequireConfirmedPhoneNumber = false;
            })
            .AddEntityFrameworkStores<DatabaseContext>()
            .AddDefaultTokenProviders();


            builder.Services.ConfigureApplicationCookie(options =>
            {
                // Cookie settings
                options.Cookie.HttpOnly = true;
                options.LoginPath = "/login";
                options.AccessDeniedPath = "/accessdenied";
                options.SlidingExpiration = true;
                options.ExpireTimeSpan = TimeSpan.FromDays(3);
                options.Cookie.Name = "Authentication";
                options.ReturnUrlParameter = string.Empty;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Strict;
            });

            WebApplication app = builder.Build();

            app.UseHsts();
            app.UseHttpsRedirection();

            app.Use(async (context, next) =>
            {
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["X-Frame-Options"] = "DENY";
                context.Response.Headers["Referrer-Policy"] = "no-referrer";
                context.Response.Headers["Content-Security-Policy"] =
                    "default-src 'self'; " +
                    "script-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; " +
                    "style-src 'self' 'unsafe-inline' https://cdn.jsdelivr.net; " +
                    "font-src 'self' https://cdn.jsdelivr.net; " +
                    "img-src 'self' data:; " +
                    "object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";
                await next();
            });

            app.UseStaticFiles();

            app.UseRouting();
            app.UseRateLimiter();

            app.UseAuthentication();
            app.UseAuthorization();

            using (var scope = app.Services.CreateScope())
            {
                UserManager<IdentityUserModel> userManager =
                    scope.ServiceProvider.GetRequiredService<UserManager<IdentityUserModel>>();

                RoleManager<IdentityRoleModel> roleManager =
                    scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRoleModel>>();

                string role = "Admin";
                if (!(await roleManager.RoleExistsAsync(role)))
                {
                    await roleManager.CreateAsync(new IdentityRoleModel { 
                        Name = role,
                        Description = "Gives access to the admin page."
                    });
                }

                string? adminEmail = app.Configuration["Admin:Email"];
                string? adminPassword = app.Configuration["Admin:Password"];

                if (!string.IsNullOrWhiteSpace(adminEmail) &&
                    !string.IsNullOrWhiteSpace(adminPassword) &&
                    await userManager.FindByEmailAsync(adminEmail) is null)
                {
                    IdentityUserModel admin = new IdentityUserModel
                    {
                        UserName = "Admin",
                        Email = adminEmail,
                        PhoneNumber = "08123141254"
                    };

                    IdentityResult res = await userManager.CreateAsync(admin, adminPassword);
                    if (!res.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Admin account could not be created: " +
                            string.Join("; ", res.Errors.Select(e => e.Description)));
                    }

                    await userManager.AddToRoleAsync(admin, role);
                }
            }
            app.MapControllers();
            app.Run();
        }
    }
}
