using DotnetAWSCognitoAuth;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.AddAuthorization();

builder.Services.ConfigureOptions<JwtBearerOptionsConfiguration>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Write a simple get endpoint with authorization
app.MapGet("/secure-data", () => "This is secure data")
   .RequireAuthorization();

// Write an endpoint returns all the claims of the authenticated user
app.MapGet("/claims", (HttpContext httpContext) =>
{
    var claims = httpContext.User.Claims
        .Select(c => new { c.Type, c.Value })
        .ToList();
    return Results.Json(claims);
}).RequireAuthorization();

app.UseAuthentication();

app.UseAuthorization();

app.Run();
