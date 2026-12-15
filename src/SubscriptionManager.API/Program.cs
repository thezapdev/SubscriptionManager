using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SubscriptionManager.API.Extensions;
using SubscriptionManager.API.Middleware;
using SubscriptionManager.Application.Authentication.DTOs;
using SubscriptionManager.Application.Interfaces;
using SubscriptionManager.Application.Subscriptions.Services;
using SubscriptionManager.Application.Subscriptions.Validators;
using SubscriptionManager.Infrastructure;
using SubscriptionManager.Infrastructure.BackgroundJobs;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Subscription Manager API",
        Version = "v1",
        Description = "API for authentication and managing user-owned subscriptions."
    });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter a valid access token. The 'Bearer ' prefix is added automatically."
    });
    options.OperationFilter<SubscriptionManager.API.Swagger.AuthorizeOperationFilter>();

    var xmlFiles = new[]
    {
        $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml",
        $"{typeof(AuthResponse).Assembly.GetName().Name}.xml"
    };
    foreach (var xmlFile in xmlFiles)
    {
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath);
        }
    }
});
builder.Services.AddValidatorsFromAssemblyContaining<CreateSubscriptionDtoValidator>();
builder.Services.AddOptions<JwtOptions>().BindConfiguration(JwtOptions.SectionName).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOptions>>((bearer, jwtAccessor) =>
    {
        var jwt = jwtAccessor.Value;

        bearer.MapInboundClaims = false; // zostaw "sub" jako "sub"
        bearer.RequireHttpsMetadata = !builder.Environment.IsDevelopment();

        bearer.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,

            ValidateAudience = true,
            ValidAudience = jwt.Audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey)),
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },

            RequireSignedTokens = true,
            RequireExpirationTime = true,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30), // domyślnie 5 min, co wydłuża życie tokena

            NameClaimType = "sub",
        };

        bearer.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/problem+json";

                var problem = new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Unauthorized",
                    Detail = "A valid bearer access token is required."
                };
                problem.Extensions["code"] = "UNAUTHORIZED";

                await JsonSerializer.SerializeAsync(
                    context.Response.Body,
                    problem,
                    cancellationToken: context.HttpContext.RequestAborted);
            }
        };
    });
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddSingleton<ISqlConnectionFactory>(_ => new SqlConnectionFactory(connectionString));
builder.Services.AddAuthorization();


var app = builder.Build();
app.UseGlobalExceptionHandling();

// Test Dependency Injection
using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider
        .GetRequiredService<ISubscriptionService>();

    Console.WriteLine(
        $"SubscriptionService DI: {service.GetType().Name}");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
