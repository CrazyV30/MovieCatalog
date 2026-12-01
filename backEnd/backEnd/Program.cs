using Dll.Context;
using backEnd.Validators;
using Bll.Services;
using BLL.Services;
using Dll.Repository;
using Domain.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using DLL.Repository;
using BLL.MapperProfile;
using backEnd.MapperProfile;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace backEnd
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<AppDbContext>(op => op.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentityCore<User>(options =>
            {
                //Password settings
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                //User settings
                options.Lockout.AllowedForNewUsers = true;
                options.SignIn.RequireConfirmedEmail = false;
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.@";
            }).AddEntityFrameworkStores<AppDbContext>().AddSignInManager<SignInManager<User>>();


            builder.Services.AddTransient<IdentityAuthService>();
            builder.Services.AddTransient<JwtTokenService>();
            builder.Services.AddTransient<MovieService>();
            builder.Services.AddTransient<CommentService>();
            builder.Services.AddTransient<SessionService>();

            builder.Services.AddTransient<MovieRepository>();
            builder.Services.AddTransient<CommentRepository>();
            builder.Services.AddTransient<SessionRepository>();


            builder.Services.AddValidatorsFromAssemblyContaining<MovieRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<MovieUpdateRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<IdentityRegisterRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<IdentityLoginRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<CommentRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<SessionRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<FilterValidator>();

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "JwtBearer";
                options.DefaultChallengeScheme = "JwtBearer";
            }).AddJwtBearer("JwtBearer", options => { 
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),
                    ClockSkew = TimeSpan.FromMinutes(Convert.ToDouble(builder.Configuration["Jwt:expirationInMinutes"]))
                };
            });
            builder.Services.AddAuthorization();

            builder.Services.AddAutoMapper(opt => {
                opt.AddProfile<DtoProfile>();
                opt.AddProfile<ContractProfile>();
            });

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular", policy =>
                {
                    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod();                    
                });
            });
            var app = builder.Build();
            app.UseCors("AllowAngular");
            app.UseAuthentication();
            app.UseAuthorization();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "backEnd"));
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
