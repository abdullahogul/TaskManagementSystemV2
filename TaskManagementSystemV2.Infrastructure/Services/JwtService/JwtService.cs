namespace TaskManagementSystemV2.Infrastructure.Services.JwtService;

public class JwtService(IConfiguration configuration) : IJwtService
{
    private readonly IConfiguration _configuration = configuration;

    public string GenerateToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var jwtKey = jwtSettings["Key"];
        if (string.IsNullOrEmpty(jwtKey))
        {
            throw new InvalidOperationException("JWT Key is missing in configuration.");
        }
        var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("userId", user.Id.ToString()),
                new Claim("departmentId", user.DepartmentId.ToString()),
                new Claim(ClaimTypes.Email, user.Email != null ? user.Email.ToString() : string.Empty),
            }),

            Expires = DateTime.UtcNow.AddMinutes(
                double.TryParse(jwtSettings["DurationInMinutes"], out var duration) ? duration : 60
            ),
            Issuer = jwtSettings["Issuer"],
            Audience = jwtSettings["Audience"],
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }
}