using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Microsoft.Extensions.Options;

// Wrap main logic in a method for better migration support
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        ConfigureServices(builder);

        var app = builder.Build();

        // Migrate database on startup
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILogger<Program>>();

            try
            {
                var context = services.GetRequiredService<NZWalksDbContext>();

                // Thêm log chi tiết
                logger.LogInformation("Starting database migration...");
                logger.LogInformation("Connection String: {ConnectionString}",
                    builder.Configuration.GetConnectionString("NZWalks"));

                // Tăng thời gian chờ kết nối
                var retryCount = 5;
                while (retryCount > 0)
                {
                    try
                    {
                        // Kiểm tra kết nối
                        context.Database.OpenConnection();
                        logger.LogInformation("Database connection successful!");

                        // Thực hiện migration
                        context.Database.Migrate();
                        break;
                    }
                    catch (Exception connectionEx)
                    {
                        retryCount--;
                        logger.LogWarning(connectionEx,
                            "Database connection attempt failed. Retries left: {RetryCount}",
                            retryCount);

                        // Chờ trước khi thử lại
                        System.Threading.Thread.Sleep(10000);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log toàn bộ chi tiết lỗi
                logger.LogError(ex, "Fatal error during database migration");
                throw;
            }
        }

        ConfigureApplication(app);

        app.Run();
    }

    private static void ConfigureServices(WebApplicationBuilder builder)
    {
        // Add services to the container.
        builder.Services.AddControllers();

        // Swagger configuration
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options =>
        {
            var securityScheme = new OpenApiSecurityScheme
            {
                Name = "JWT Authentication",
                Description = "Enter a valid JWT bearer token",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference
                {
                    Id = JwtBearerDefaults.AuthenticationScheme,
                    Type = ReferenceType.SecurityScheme
                }
            };
            options.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {securityScheme, new string[] {} }
            });
        });

        // FluentValidation
        builder.Services.AddFluentValidation(options =>
            options.RegisterValidatorsFromAssemblyContaining<Program>());

        // Database Context
        builder.Services.AddDbContext<NZWalksDbContext>(options =>
        {
            // Dynamically choose connection string based on environment
            var connectionString = builder.Configuration.GetConnectionString("NZWalks");
            options.UseSqlServer(connectionString, sqlOptions =>
            {
                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(5),
                    errorNumbersToAdd: null);
            });

        });

        // add Redis
        builder.Services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = builder.Configuration.GetConnectionString("Redis");
            options.InstanceName = "Walk_";
        });

        // Repositories and Services
        builder.Services.AddScoped<IRegionRepository, RegionRepository>();
        builder.Services.AddScoped<IWalkRepository, WalkRepository>();
        builder.Services.AddScoped<IWalkDifficultyRepository, WalkDifficultyRepository>();
        builder.Services.AddScoped<ITokenHandler, NZWalks.API.Repositories.TokenHandler>();
        builder.Services.AddScoped<IUserRepository, UserRepository>();
        builder.Services.AddScoped<IPatientRepository, PatientRepository>();
        builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
        builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();

        // AutoMapper
        builder.Services.AddAutoMapper(typeof(Program).Assembly);

        // JWT Authentication
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["Jwt:Issuer"],
                ValidAudience = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
            });
        

    }

    private static void ConfigureApplication(WebApplication app)
    {
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        app.UseCors(builder => builder.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200"));
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
    }
}