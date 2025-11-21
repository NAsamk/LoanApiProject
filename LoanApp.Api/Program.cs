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
using System.Text.Json.Serialization; // აუცილებელია IgnoreCycles-ისთვის
using FluentValidation;
using FluentValidation.AspNetCore;
using LoanApp.Application.Validators;

namespace LoanApp.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // 1. Serilog-ის ინიციალიზაცია
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json")
                    .Build())
                .CreateLogger();

            try
            {
                Log.Information("აპლიკაცია ირთვება...");

                var builder = WebApplication.CreateBuilder(args);

                // 2. Serilog-ის ჩართვა ჰოსტში
                builder.Host.UseSerilog();

                // --- Database Connection ---
                builder.Services.AddDbContext<LoanDbContext>(options =>
                {
                    options.UseSqlServer(builder.Configuration.GetConnectionString("defaultConnection"));
                });

                // --- Services Registration (DI) ---
                builder.Services.AddScoped<ILoanService, LoanService>();
                builder.Services.AddScoped<IAuthService, AuthService>();

                // --- Repositories Registration (DI) ---
                builder.Services.AddScoped<IUserRepository, UserRepository>();
                builder.Services.AddScoped<ILoanRepository, LoanRepository>();

                // --- JWT Authentication Setup ---
                // უსაფრთხოებისთვის ეს გასაღები უნდა იყოს იგივე, რაც AuthService-ში
                // გასაღები უნდა იყოს მინიმუმ 64 სიმბოლო!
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
                // ეს ნაწილი (IgnoreCycles) აუცილებელია, რომ Swagger არ გაჭედოს
                builder.Services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                    });

                // --- Fluent Validation Setup ---
                builder.Services.AddFluentValidationAutoValidation()
                                .AddFluentValidationClientsideAdapters();
                // ეძებს და არეგისტრირებს ყველა ვალიდატორს
                builder.Services.AddValidatorsFromAssemblyContaining<UserRegisterValidator>();

                builder.Services.AddEndpointsApiExplorer();

                // --- Swagger Configuration with JWT Support ---
                builder.Services.AddSwaggerGen(c =>
                {
                    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Loan API", Version = "v1" });

                    // "Authorize" ღილაკის დამატება Swagger-ში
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

                var app = builder.Build();

                // --- Auto Migration (ბაზის შექმნა ყოველ გაშვებაზე) ---
                using (var scope = app.Services.CreateScope())
                {
                    var services = scope.ServiceProvider;
                    try
                    {
                        var context = services.GetRequiredService<LoanDbContext>();

                        // 1. თუ ბაზა არსებობს, წავშალოთ (რომ ძველი პრობლემები მოშორდეს)
                        // ყურადღება: ეს წაშლის მონაცემებს ყოველ გაშვებაზე (დეველოპმენტისთვის OK არის)
                        context.Database.EnsureDeleted();

                        // 2. შევქმნათ ბაზა და ცხრილები სუფთა ფურცლიდან
                        context.Database.EnsureCreated();

                        Log.Information("ბაზა წარმატებით შეიქმნა!");
                    }
                    catch (Exception ex)
                    {
                        // აქ throw-ს ვწერთ, რომ თუ ერორია, პროგრამა გაჩერდეს და დავინახოთ!
                        Log.Error(ex, "ბაზის შექმნის დროს მოხდა კრიტიკული შეცდომა");
                        throw;
                    }
                }

                // --- HTTP Request Pipeline ---
                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI();
                }

                app.UseSerilogRequestLogging(); // ლოგირება

                app.UseAuthentication(); // 1. ვინ ხარ?
                app.UseAuthorization();  // 2. რა უფლება გაქვს?
                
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