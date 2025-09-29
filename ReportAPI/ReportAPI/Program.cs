using ReportAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using ReportAPI.Helpers;
using ReportAPI.Interfaces;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = true,
            ValidateLifetime = true,

            ValidAudience = builder.Configuration["Jwt:Audience"]!,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
        
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = AuthHelper.OnTokenValidated,
            OnChallenge = AuthHelper.OnChallenge,
            OnAuthenticationFailed = AuthHelper.OnAuthenticationFailed
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<ReportRepository>(
    _ => new ReportRepository(builder.Configuration["ClickHouse:ConnectionString"]!));

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

var reportApi = app.MapGroup("/reports").RequireAuthorization();

reportApi.MapGet("/", async (HttpContext http, IReportService reportService) =>
{
    AuthHelper.GetClaims(http, out var sub, out var subType);

    if (string.IsNullOrEmpty(sub) || string.IsNullOrEmpty(subType))
        return Results.Unauthorized();

    var data = await reportService.GetReportDataAsync(int.Parse(sub), int.Parse(subType));
    return Results.Ok(data);
});

await app.RunAsync();
