using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using razorweb.models;
using Album.Mail;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Configuration;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

//Dang ky dich vu cua MyBlogContext
// builder.Services.AddDbContext<MyBlogContext>(options =>
// {
//     //Thiet lap chuoi ket noi thong qua file cau hinh
//     string connectString = builder.Configuration.GetConnectionString("MyBlogContext");
//     options.UseSqlServer(connectString);
// });


builder.Services.AddDbContext<MyBlogContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyBlogContext"));
});
// Truy cập IdentityOptions
builder.Services.Configure<IdentityOptions> (options =>
{
    // Thiết lập về Password
    options.Password.RequireDigit = false; // Không bắt phải có số
    options.Password.RequireLowercase = false; // Không bắt phải có chữ thường
    options.Password.RequireNonAlphanumeric = false; // Không bắt ký tự đặc biệt
    options.Password.RequireUppercase = false; // Không bắt buộc chữ in
    options.Password.RequiredLength = 3; // Số ký tự tối thiểu của password
    options.Password.RequiredUniqueChars = 1; // Số ký tự riêng biệt

    // Cấu hình Lockout - khóa user
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); // Khóa 5 phút
    options.Lockout.MaxFailedAccessAttempts = 3; // Thất bại 5 lầ thì khóa
    options.Lockout.AllowedForNewUsers = true;

    // Cấu hình về User.
    options.User.AllowedUserNameCharacters = // các ký tự đặt tên user
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;  // Email là duy nhất

    // Cấu hình đăng nhập.
    options.SignIn.RequireConfirmedEmail = true;            // Cấu hình xác thực địa chỉ email (email phải tồn tại)
    options.SignIn.RequireConfirmedPhoneNumber = false;     // Xác thực số điện thoại
    options.SignIn.RequireConfirmedAccount = true;

});
//Dang ky Identity
builder.Services.AddIdentity<AppUser, IdentityRole>()
.AddEntityFrameworkStores<MyBlogContext>()
.AddDefaultTokenProviders();

//Authority
builder.Services.ConfigureApplicationCookie((options) =>
{
    options.LoginPath = "/login";
    options.LogoutPath = "/logout";
    options.AccessDeniedPath = "/khongduoctruycap.html";
});

//Cau hinh google
builder.Services.AddAuthentication().AddCookie()
.AddGoogle(options =>
{
    var gconfig = builder.Configuration.GetSection("Authentication:Google");
    options.ClientId = gconfig["ClientId"];
    options.ClientSecret = gconfig["ClientSecret"];
    //https://localhost:5180/signin-google -> khong tuy  bien
    options.CallbackPath = "/dang-nhap-tu-google";
})
.AddFacebook(options =>
{
    var fconfig = builder.Configuration.GetSection("Authentication:Facebook");
    options.AppId = fconfig["AppId"];
    options.AppSecret = fconfig["AppSecret"];
    options.CallbackPath = "/dang-nhap-tu-facebook";
})
// .AddTwitter()
// .AddMicrosoftAccount();
;


//Co su dung them UI
// builder.Services.AddDefaultIdentity<AppUser>()
// .AddEntityFrameworkStores<MyBlogContext>();
//.AddDefaultTokenProviders();


//Email
builder.Services.AddOptions();
var mailSetting = builder.Configuration.GetSection("MailSettings");
builder.Services.Configure<MailSettings>(mailSetting);
builder.Services.AddSingleton<IEmailSender, SendMailService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.UseAuthorization();

app.MapRazorPages();

app.Run();


// IdentityUser user;

// IdentityDbContext context;

// SignInManager<AppUser> s;

// UserManager<AppUser> u;
/*
    CRUD
        CREATE, READ, UPDATE, DELETE (CRUD)
        dotnet add package Microsoft.EntityFrameworkCore.Tools
        dotnet aspnet-codegenerator razorpage -m razorweb.models.Article -dc razorweb.models.MyBlogContext -outDir Pages/Blog -udl --referenceScriptLibraries

        Identity:
            -`Authentication: Xac dinh danh tinh -> login, logout
            - Authorization: Xac thuc quyen truy cap 
            - Quan ly user: Sign Up, User, Role...
            - /Identity/Account/Login
            - /Identity/Account/Manage
            - 



        dotnet add package Microsoft.AspNetCore.Identity
        dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
        dotnet add package Microsoft.VisualStudio.Web.CodeGeneration.Design
        dotnet add package Microsoft.AspNetCore.Identity.UI
        dotnet add package Microsoft.AspNetCore.Authentication
        dotnet add package Microsoft.AspNetCore.Http.Abstractions
        dotnet add package Microsoft.AspNetCore.Authentication.Cookies
        dotnet add package Microsoft.AspNetCore.Authentication.Facebook
        dotnet add package Microsoft.AspNetCore.Authentication.Google
        dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
        dotnet add package Microsoft.AspNetCore.Authentication.MicrosoftAccount
        dotnet add package Microsoft.AspNetCore.Authentication.oAuth
        dotnet add package Microsoft.AspNetCore.Authentication.OpenIDConnect
        dotnet add package Microsoft.AspNetCore.Authentication.Twitter
        dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore --version 8.*
        dotnet remove package Microsoft.AspNetCore.Identity.UI
        dotnet add package Microsoft.AspNetCore.Identity.UI --version 8.0.8
        dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore --version 8.0.8


        dotnet add package MailKit
        dotnet add package MimeKit

        dotnet tool install -g dotnet-aspnet-codegenerator

        dotnet aspnet-codegenerator identity -dc razorweb.models.MyBlogContext


        --google facebook twitter
        dotnet add package Microsoft.AspNetCore.Authentication.Twitter --version 8.0.8
        dotnet add package Microsoft.AspNetCore.Authentication.Google --version 8.0.8
        dotnet add package Microsoft.AspNetCore.Authentication.Facebook --version 8.0.8
        dotnet add package Microsoft.AspNetCore.Authentication.MicrosoftAccount --version 8.0.8

        CallbackPath:
        http://localhost:5180/dang-nhap-tu-google

*/