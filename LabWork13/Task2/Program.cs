using Lab13.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>();

var key = new SymmetricSecurityKey(
    Encoding.ASCII.GetBytes(builder.Configuration["Jwt:Key"]!));

builder.Services.AddAuthorization();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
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
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseAuthentication();
app.UseAuthorization();


app.MapPost("/register", async (string username, string password, string role, AppDbContext db) =>
{
    if (await db.Users.AnyAsync(u => u.Username == username))
        return Results.BadRequest("уже существует");

    string salt = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
    string hash = CreateHash(salt, password);

    var user = new User
    {
        Username = username,
        Salt = salt,
        PasswordHash = hash,
        Role = role
    };
    db.Users.Add(user);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        user.Id,
        user.Username,
        user.Salt,
        user.PasswordHash,
        user.Role
    });
});

app.MapPost("/login", async (string username, string password, AppDbContext db, IConfiguration config) =>
{
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username);
    if (user == null || user.PasswordHash != CreateHash(user.Salt, password))
        return Results.Unauthorized();

    var token = CreateToken(config, user.Username, user.Role);
    return Results.Ok(new
    {
        token
    });
});

static string CreateHash(string salt, string password)
{
    byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + password));
    return Convert.ToHexString(bytes).ToLowerInvariant();
}


app.MapGet("/users", async (AppDbContext db) =>
    await db.Users.ToListAsync());

app.MapGet("/profile", [Authorize] (HttpContext context) =>
    Results.Ok(new
    {
        Username = context.User.Identity?.Name,
        Role = context.User.FindFirst(ClaimTypes.Role)?.Value
    }));

app.Run();

static string CreateToken(IConfiguration configuration, string username, string role)
{
    var claims = new[]
    {
        new Claim(ClaimTypes.Name, username),
        new Claim(ClaimTypes.Role, role)
    };
    var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(configuration["Jwt:Key"]!));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
        issuer: configuration["Jwt:Issuer"],
        audience: configuration["Jwt:Audience"],
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(30),
        signingCredentials: credentials);
    return new JwtSecurityTokenHandler().WriteToken(token);
}
