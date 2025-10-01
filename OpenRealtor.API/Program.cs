using AspNetCoreRateLimit;
using FirebaseAdmin;
using FluentValidation.AspNetCore;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OpenRealtor.API.Helpers.ActionFilter;
using OpenRealtor.Application;
using Shared.Dto;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
IConfiguration configuration = new ConfigurationBuilder()
                            // .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", true, true)
                            .AddJsonFile($"appsettings.dev.json", false, true)
                            .AddJsonFile($"appsettings.json", false, true)
                            .Build();

Console.WriteLine($"ASPNETCORE_ENVIRONMENT:${Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}");

builder.Configuration.AddConfiguration(configuration);
builder.WebHost.ConfigureKestrel(serverOptions => { serverOptions.Limits.MaxRequestBodySize = 50 * 1024 * 1024; });

builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = 50 * 1024 * 1024;  // form-data için
});

//FirebaseApp.Create(new AppOptions()
//{
//    Credential = GoogleCredential.FromFile("../common/App_Data/firebase-adminsdk.json"),
//});

services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

services.AddOpenRealtorApplication(builder.Configuration);
services.AddFluentValidationAutoValidation();
services.AddHttpContextAccessor();


services.Configure<CustomTokenOption>(configuration.GetSection("TokenOption"));
var tokenOptions = configuration.GetSection("TokenOption").Get<CustomTokenOption>();

services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = false,
        ValidateIssuerSigningKey = false,
        SignatureValidator = delegate (string token, TokenValidationParameters parameters)
        {
            var jwt = new JsonWebToken(token);
            if (parameters.ValidateIssuer && parameters.ValidIssuer != jwt.Issuer)
                return null;
            return jwt;
        },
        ValidIssuer = tokenOptions.Issuer,
        ValidAudience = tokenOptions.Audience[0],
        RequireSignedTokens = false,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.Issuer)),
        ClockSkew = TimeSpan.Zero
    };
#if DEBUG
    options.IncludeErrorDetails = true;
#endif
});

builder.Services.Configure<RequestLocalizationOptions>(
    options =>
    {
        options.DefaultRequestCulture = new RequestCulture(culture: "en");
        options.AddInitialRequestCultureProvider(new CustomRequestCultureProvider(async context =>
        {
            var cookieValueFromContext = context.Request.Cookies["langCp"];
            if (string.IsNullOrEmpty(cookieValueFromContext))
            {
                return new ProviderCultureResult("en");
            }
            return await Task.FromResult(new ProviderCultureResult(cookieValueFromContext));
        }));
    });


if ((bool)builder.Configuration.GetSection("Swagger").GetValue(typeof(bool), "UseSwagger"))
{
    services.AddSwaggerGen(c =>
    {
        c.CustomSchemaIds(type => type.FullName);
        c.SwaggerDoc("general", new OpenApiInfo { Title = "General API", Version = "module 1" });

        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "Jwt auth header",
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
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header
                        },
                        new List<string>()
                    }
                });

        var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        var commentsFileName = Assembly.GetExecutingAssembly().GetName().Name + ".xml";
        var commentsFile = Path.Combine(baseDirectory, commentsFileName);
        c.IncludeXmlComments(commentsFile);
    });
}

services.Configure<ApiBehaviorOptions>(apiBehavourOptions => apiBehavourOptions.InvalidModelStateResponseFactory = actionContext =>
{
    return new BadRequestObjectResult(new DefaultResponse
    {
        Success = false,
        Result = 0,
        ResultText = string.Join(",", actionContext.ModelState.Values.SelectMany(a => a.Errors).Select(x => x.ErrorMessage).ToList())
    });
});

services.AddMvc().AddMvcOptions(options =>
{
    options.Filters.Add<RequestFilterAttribute>();
});

services.AddMemoryCache();

services.Configure<IpRateLimitOptions>(builder.Configuration.GetSection("IpRateLimiting"));
services.AddInMemoryRateLimiting();
services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();

var app = builder.Build();

#if DEBUG
app.UseDeveloperExceptionPage();
#endif
if ((bool)builder.Configuration.GetSection("Swagger").GetValue(typeof(bool), "UseSwagger"))
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/general/swagger.json", "General API");
    });
}

app.UseCors(x => x
   .AllowAnyOrigin()
   .AllowAnyMethod()
   .AllowAnyHeader());

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseIpRateLimiting();
app.MapControllers();
app.MapFallbackToFile("/index.html");
app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    context.Response.Headers.Append("Strict-Transport-Security", "max-age=63072000; includeSubDomains; preload");
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("Cache-Control", "no-store");
    context.Response.Headers.Append("Pragma", "no-cache");
    context.Response.Headers.Append("X-Frame-Options", "SAMEORIGIN");
    context.Response.Headers.Append("Content-Security-Policy", "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline';");
    context.Response.Headers.Append("Permissions-Policy", "geolocation=(), microphone=(), camera=()");
    await next();
});

app.Run();