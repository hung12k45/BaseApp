using BaseApp.Data;
using BaseApp.Data.EF;
using BaseApp.Data.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace BaseApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Cau hinh session
            builder.Services.AddDistributedMemoryCache(); // cần cho session, tempdata
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); // Thời gian tồn tại của session
                options.Cookie.HttpOnly = true; // Chống truy cập phía client
                options.Cookie.IsEssential = true; // Luôn tạo cookie dù người dùng chưa đồng ý
                options.Cookie.Name = "BaseApp"; // Đặt tên cookie session
            });

            //End cấu hình session

            //Email
            //builder.Services.AddOptions();
            //var mailsettings = builder.Configuration.GetSection("MailSettings");
            //builder.Services.Configure<MailSettings>(mailsettings);
            //builder.Services.AddTransient<IEmailSender, SendMailService>();

            builder.Services.AddControllersWithViews();

            //Database
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));

            //
            // Identity: ĐĂNG KÝ 1 LẦN DUY NHẤT
            builder.Services
                .AddIdentity<AppUser, IdentityRole>(options =>
                {
                    // Password
                    options.Password.RequireDigit = false;
                    options.Password.RequireLowercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequiredLength = 3;
                    options.Password.RequiredUniqueChars = 1;

                    // Lockout
                    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                    options.Lockout.MaxFailedAccessAttempts = 3;
                    options.Lockout.AllowedForNewUsers = true;

                    // User
                    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                    options.User.RequireUniqueEmail = true;

                    // SignIn
                    options.SignIn.RequireConfirmedEmail = true;   // Vì sao: ép xác thực email nếu bạn dựa vào EmailSender
                    options.SignIn.RequireConfirmedPhoneNumber = false;
                    options.SignIn.RequireConfirmedAccount = true;
                })
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();

            // Cookie application
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Events = new CookieAuthenticationEvents
                {
                    OnRedirectToAccessDenied = context =>
                    {
                        context.Response.Redirect("/khongduoctruycap.html");
                        return Task.CompletedTask;
                    },
                    OnRedirectToLogin = context =>
                    {
                        context.Response.Redirect("/login/");
                        return Task.CompletedTask;
                    },
                    OnRedirectToLogout = context =>
                    {
                        context.Response.Redirect("/logout/");
                        return Task.CompletedTask;
                    }
                };
            });
            //End        




            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            // Kích hoạt session
            app.UseSession();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();

            app.Run();
        }
    }
}
