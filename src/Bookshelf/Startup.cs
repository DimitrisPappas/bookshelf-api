using System.Text;
using System.Threading.RateLimiting;
using Bookshelf.HttpClients;
using Bookshelf.Middlewares;
using Bookshelf.Repository;
using Bookshelf.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace Bookshelf;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        DotNetEnv.Env.TraversePath().Load();
        Configuration = configuration;
    }
    
    public IConfiguration Configuration { get; }
    
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();

        services.AddSingleton<DatabaseConnector>();
        services.AddSingleton<IBulkRepository, BulkRepository>();
        services.AddSingleton<IQueueBulkService, QueueBulkService>();
        services.AddSingleton<IProcessBulkService, ProcessBulkService>();
        services.AddSingleton<IBulkStatusService, BulkStatusService>();
        services.AddSingleton<ICacheService, CacheService>();
        services.AddSingleton<IIpService, IpService>();
        
        services.AddScoped<IAuthorRepository, AuthorRepository>();
        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IBookValidationService, BookValidationService>();
        services.AddScoped<IIpapiHttpClient, IpapiHttpClient>();

        services.AddMemoryCache();

        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING")
                ??  throw new NullReferenceException("Connection string 'redis' not found.");
        });

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                var key = Environment.GetEnvironmentVariable("JWT_SECRET_KEY");
                var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
                var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");
                var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key!));
                
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = issuer,

                    ValidateAudience = true,
                    ValidAudience = audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey,

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });
        
        services.AddAuthorization(options =>
        {
            options.AddPolicy("Admin", policy =>
                policy.RequireClaim("admin", "true", "True", "1"));
        });

        services.AddRateLimiter(options =>
        {
            options.AddPolicy("Limiter", httpContext =>
            {
                var endpoint = httpContext.Request.Path.Value;
                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: endpoint,
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 20,
                        Window = TimeSpan.FromSeconds(2),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    });
            });

            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.HttpContext.Response.ContentType = "application/json";
                var response = new
                {
                    message = "Too many requests. Try again in a few seconds."
                };
                await context.HttpContext.Response.WriteAsJsonAsync(response, ct);
            };
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseHttpsRedirection();

        app.UseRouting();
        
        app.UseRateLimiter();

        app.UseAuthentication();
        
        app.UseAuthorization();
        
        app.UseMiddleware<CountryValidationMiddleware>();
        
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers()
                .RequireRateLimiting("Limiter");
        });
    }
}