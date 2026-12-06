using backEnd.MapperProfile;
using backEnd.Validators;
using Bll.Services;
using BLL.MapperProfile;
using BLL.Services;
using Dll.Context;
using Dll.Repository;
using DLL.Repository;
using Domain.Models;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace backEnd
{
    public class Program
    {
        public async static Task Main(string[] args)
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
            }).AddRoles<IdentityRole>().AddEntityFrameworkStores<AppDbContext>().AddSignInManager<SignInManager<User>>();

            builder.Services.AddScoped<IdentitySeeder>();

            builder.Services.AddTransient<IdentityAuthService>();
            builder.Services.AddTransient<JwtTokenService>();
            builder.Services.AddTransient<MovieService>();
            builder.Services.AddTransient<CommentService>();
            builder.Services.AddTransient<SessionService>();

            builder.Services.AddTransient<MovieRepository>();
            builder.Services.AddTransient<CommentRepository>();
            builder.Services.AddTransient<SessionRepository>();
            builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

            builder.Services.AddValidatorsFromAssemblyContaining<MovieRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<MovieUpdateRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<IdentityRegisterRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<IdentityLoginRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<CommentRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<SessionRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<FilterValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<UpdateUserRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<ChangePasswordRequestValidator>();
            builder.Services.AddValidatorsFromAssemblyContaining<RefreshTokenRequestValidator>();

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
                    ClockSkew = TimeSpan.FromMinutes(Convert.ToDouble(builder.Configuration["Jwt:expirationInMinutes"])),
                    RoleClaimType = ClaimTypes.Role,
                    NameClaimType = JwtRegisteredClaimNames.UniqueName
                };
            });
            builder.Services.AddAuthorization();

            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    Name = "Authorizaion",
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid token",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement()
                {
                    [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
                });
            });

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

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var seeder = services.GetRequiredService<IdentitySeeder>();
                await seeder.SeedRolesAsync();
            }

            app.Run();
        }
    }
}
