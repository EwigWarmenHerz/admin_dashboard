using System.Text;
using admin_dashboard_dotnet_backend.Domain.Services;
using admin_dashboard_dotnet_backend.infrastructure.adapter.AuditLogs;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.config;
using admin_dashboard_dotnet_backend.infrastructure.adapter.pg.users;
using admin_dashboard_dotnet_backend.infrastructure.adapter.RabbitMQ;
using admin_dashboard_dotnet_backend.infrastructure.adapter.RabbitMQ.Configuration;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Filters;
using admin_dashboard_dotnet_backend.infrastructure.entry_point.Middleware;
using admin_dashboard_dotnet_backend.Utilities.Mappers;
using admin_dashboard_dotnet_backend.Utilities.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Trace;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;
builder.Logging.ClearProviders();      
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();
builder.Services.AddDbContext<StoreContext>(options => 
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddTransient<IPasswordUtilities, PasswordUtilities>();
builder.Services.AddTransient<IJwtUtilities,JwtUtilities>();
builder.Services.AddAutoMapper(typeof(UserMappers));
builder.Services.AddScoped<ValidateNotNull>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = config["Jwt:Issuer"],
            ValidAudience = config["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!)
            )
        };
    });
builder.Services.AddOpenTelemetry()
    .WithTracing(tracerProviderBuilder => tracerProviderBuilder
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation(options => {
                options.SetDbStatementForText = true;
            })
            .AddSource("AdminDashboard")
            .AddConsoleExporter()
    );

var mqConnection = await RabbitMqConnection.CreateAsync(
    builder.Configuration
    
);
builder.Services.AddSingleton(mqConnection);
builder.Services.AddScoped<Producer>();
builder.Services.AddHostedService<Consumer>();
var app = builder.Build();
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<StoreContext>();
    db.Database.Migrate();
}
app.MapPost("/publish", async (Producer producer, HttpContext ctx) => {
    using var reader = new StreamReader(ctx.Request.Body);
    var message = await reader.ReadToEndAsync();
    await producer.PublishUserEventAsync(message);
    return Results.Ok($"Sent async message: {message}");
});

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseMiddleware<ErrorHandling>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseHttpsRedirection();
app.Run();