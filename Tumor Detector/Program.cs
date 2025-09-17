using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TumorDetector.Core.Entities;
using TumorDetector.infrastructure.Data;
using System.Text;
using Microsoft.AspNetCore.Identity.UI.Services;
using TumorDetector.Application.Services;
using TumorDetector.Application.Services.AccountServices;
using Stripe;
using TumorDetecto.Core.PaymentModels;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using TumorDetecto.Core.IRepositories;
using TumorDetector.Application.IServices;
using TumorDetector.Application.Services.PaymentServices;
using TumorDetector.Infrastructure.Repositories;
using Microsoft.OpenApi.Models;
// Add services to the container.

var builder = WebApplication.CreateBuilder(args);
//Ïí ÚÔÇä ÇáÛí Çá validator ÇáÇÝÊÑÇÖí æ ÇÚãáå ÇäÇ ÈäÝÓí
//builder.Services.AddControllers().ConfigureApiBehaviorOptions(o => o.SuppressModelStateInvalidFilter = true);

// admin user is Admin and his email is Admin@test.com and the password is Admin123@

builder.Services.Configure<StripeSettings>(builder.Configuration.GetSection("Stripe"));
StripeConfiguration.ApiKey = builder.Configuration["Stripe:SecretKey"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});


builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(
                  builder.Configuration.GetConnectionString("Remote")
                ));

builder.Services.AddLogging(cfg =>
{
    //auth
    cfg.AddDebug();
    cfg.AddConsole();
});


builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddDataProtection();
//----------------------------------------------------------------------------

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddTransient<IClinicService, ClinicService>();
builder.Services.AddScoped<IClinicRepository, ClinicRepository>();
builder.Services.AddScoped<IScheduleService, ScheduleService>();
builder.Services.AddScoped<IScheduleRepository, ScheduleRepository>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

//----------------------------------------------------------------------------
//åäÇ ÈäÓÌá Çá userManger
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o => o.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddTransient<IEmailSender, EmailSender>();

//هنا أنا أغير الإعدادات الافتراضية عشان تشتغل على token (JWT) بدل الـ cookie
builder.Services.AddAuthentication(o =>//verified key
{
    o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;//ÚÔÇä ÊÑÏ Úáíß È unauthorized ÈÏá note found
    o.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(o =>
{
    o.SaveToken = true;
    o.RequireHttpsMetadata = false;
    o.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidIssuer = "http://localhost:5286/",
        ValidateAudience = true,
        ValidAudience = "http://localhost:4200/",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("asdfASDF1230!!jfkadjkdlaj@#$!#$5"))   //åÏíáå Çá key ÈÇá byte 

    };
}


);


//----------------------------------------------------------------------------
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new OpenApiInfo()
    {
        Version = "v1",
        Title = "TumorDetector api",
        Description = "Graduation Project",
        Contact = new OpenApiContact()
        {
            Name = "Tumor Detector",
            Email = "mohammedrady12304@gmai.com",
            Url = new Uri("https://mydomain.com")
        }
    });

    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme. \r\n\r\n Enter 'Bearer' [space] and then your token in the text input below.\r\n\r\nExample: \"Bearer 12345abcdef\""
    });

    o.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                       new OpenApiSecurityScheme()
                       {
                          Reference = new OpenApiReference()
                          {
                             Type = ReferenceType.SecurityScheme,
                             Id = "Bearer"
                          },
                          Name = "Bearer",
                          In = ParameterLocation.Header
                       },
                       new List<string>()
                    }
                });
});



var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
