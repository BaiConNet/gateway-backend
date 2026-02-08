using System.IdentityModel.Tokens.Jwt;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using baicon_jwt.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

[assembly: InternalsVisibleTo("baicon-dependencyInjection")]
namespace baicon_jwt
{

    internal sealed class JwtTokenHandler : IJwtTokenHandler
    {
        readonly IConfiguration _configuration;

        private readonly string SecretKey;

        public JwtTokenHandler(IConfiguration configuration)
        {
            _configuration = configuration;

            SecretKey = _configuration["JwtKey"];
        }

        public string CreateToken()
        {
            var key = Encoding.ASCII.GetBytes(SecretKey);
            var keyDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new (ClaimTypes.Name, "mobile-baicon-user"),
                    new (ClaimTypes.Role, "mobile-user"),
                    new (ClaimsIdentity.DefaultNameClaimType, "")
                }),

                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(keyDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }
}
