using LoanApp.Application.Interfaces.Repositories;
using LoanApp.Application.Interfaces.Services;
using LoanApp.Application.Services;
using LoanApp.Infrastructure.Data;
using LoanApp.Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Text;
using System.Text.Json.Serialization;
using FluentValidation;
using FluentValidation.AspNetCore;
using LoanApp.Application.Validators;
using System.IdentityModel.Tokens.Jwt;

namespace LoanApp.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. Claim-ების ავტომატური გადაკეთების გათიშვა (მნიშვნელოვანია!)
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

            // 2. Serilog-ის ინიციალიზაცია
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json")
                    .Build())
                .CreateLogger();

            try
            {
                Log.Information("აპლიკაცია ირთვება...");

                var builder = WebApplication.CreateBuilder(args);

                // 3. Serilog-ის ჩართვა ჰოსტში
                builder.Host.UseSerilog();

                // --- Database Connection ---
                builder.Services.AddDbContext<LoanDbContext>(options =>
                {
                    options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"));
                });

                // --- Services Registration (DI) ---
                builder.Services.AddScoped<ILoanService, LoanService>();
                builder.Services.AddScoped<IAuthService, AuthService>();
                builder.Services.AddScoped<IAccountantService, AccountantService>();

                // --- Repositories Registration (DI) ---
                builder.Services.AddScoped<IUserRepository, UserRepository>();
                builder.Services.AddScoped<ILoanRepository, LoanRepository>();

                // --- JWT Authentication Setup ---
                // ეს გასაღები ზუსტად იგივე უნდა იყოს, რაც AuthService-ში!
                var jwtKey = builder.Configuration["JwtSettings:Key"] ?? "SuperSecretKeyForLoanAppThatIsLongEnoughForSHA512_AtLeast64CharactersLong_2024!";

                builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

                // --- Controllers & Circular Reference Fix ---
                builder.Services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    });

                // --- Fluent Validation Setup ---
                builder.Services.AddFluentValidationAutoValidation()
                                .AddFluentValidationClientsideAdapters();
                builder.Services.AddValidatorsFromAssemblyContaining<UserRegisterValidator>();

                builder.Services.AddEndpointsApiExplorer();

                // --- Swagger Configuration ---
                builder.Services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Loan API", Version = "v1" });

                    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                    {
                        Description = "შეიყვანეთ ტოკენი ამ ფორმატში: Bearer {თქვენი_ტოკენი}",
                        Name = "Authorization",
                        In = ParameterLocation.Header,
                        Type = SecuritySchemeType.ApiKey,
                        Scheme = "Bearer"
                    });

                    c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                            },
                            new string[] {}
                        }
                    });
                });

                // --- CORS Setup ---
                builder.Services.AddCors(options =>
                {
                    options.AddPolicy("AllowAll", builder =>
                    {
                        builder.AllowAnyOrigin()
                               .AllowAnyMethod()
                               .AllowAnyHeader();
                    });
                });

                var app = builder.Build();

                app.UseCors("AllowAll");

                // --- Auto Migration & Seeding ---
                using (var scope = app.Services.CreateScope())
                {
                    var services = scope.ServiceProvider;
                    try
                    {
                        var context = services.GetRequiredService<LoanDbContext>();

                        // 1. ვშლით ძველ მონაცემებს (თუ გინდა სუფთა ფურცლიდან დაწყება)
                        // თუ გინდა მონაცემები შეინახო, დააკომენტარე ეს ხაზი:
                        context.Database.EnsureDeleted();

                        // 2. ვქმნით ახალ ბაზას (თუ არ არსებობს)
                        context.Database.EnsureCreated();

                        // 3. ვქმნით ადმინს (ავტომატურად)
                        DbSeeder.Seed(context);

                        Log.Information("ბაზა შეიქმნა და ადმინი დაემატა!");
                    }
                    catch (Exception ex)
                    {
                        Log.Error(ex, "ბაზის შექმნის დროს მოხდა შეცდომა");
                    }
                }

                // --- HTTP Request Pipeline ---
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseSerilogRequestLogging();
                app.UseAuthentication();
                app.UseAuthorization();
                app.MapControllers();

                app.Run();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "აპლიკაცია მოულოდნელად გაჩერდა (Crashed)");
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}