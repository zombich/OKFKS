using LabWork12.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

var key = new SymmetricSecurityKey(
    Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]!));

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        RequireExpirationTime = true,
        ValidateLifetime = true,
        RequireSignedTokens = true,
        ValidAlgorithms = [
                SecurityAlgorithms.HmacSha256
            ],
        ClockSkew = TimeSpan.FromSeconds(30)
    };
});

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

var users = new List<User>
{
    new User { Id = 1, Username = "admin", Password = "12345", Role = "Admin" },
    new User { Id = 2, Username = "ivan", Password = "12345", Role = "User" }
};

app.MapPost("/login", (string username, string password, IConfiguration config) =>
{
    var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);
    if (user == null)
        return Results.Unauthorized();


    var token = CreateToken(config, user);
    return Results.Ok(new
    {
        token
    });
});

app.MapGet("/admin", [Authorize(Roles = "Admin")] (HttpContext context) =>
{
    var name = context.User.Identity?.Name;
    var role = context.User.FindFirst(ClaimTypes.Role)?.Value;
    return Results.Ok(new
    {
        Username = name,
        Role = role
    });
});

app.MapGet("/user", [Authorize(Roles = "User")] (HttpContext context) =>
{
    var name = context.User.Identity?.Name;
    var role = context.User.FindFirst(ClaimTypes.Role)?.Value;
    return Results.Ok(new
    {
        Username = name,
        Role = role
    });
});

app.Run();

static string CreateToken(IConfiguration configuration, User user)
{
    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role)
    };

    var key = new SymmetricSecurityKey(
        Encoding.ASCII.GetBytes(configuration["Jwt:Key"]!));

    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: configuration["Jwt:Issuer"],
        audience: configuration["Jwt:Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(30),
        signingCredentials: credentials);

    return new JwtSecurityTokenHandler().WriteToken(token);
}
