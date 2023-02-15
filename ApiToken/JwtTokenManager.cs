using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiToken
{
    public class JwtTokenManager : IJwtTokenManager
    {
        private IConfiguration configuration;
        public JwtTokenManager(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        public string Authenticate(string userName, string password)
        {
            //if (!Data.Users.Any(e => e.Key.Equals(userName) && e.Value.Equals(password)))
            //{
            //    return null;
            //}
            var key = configuration.GetValue<string>("JwtConfig:key");
            var keyBytes = Encoding.ASCII.GetBytes(key);

            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor()
            {
                Subject = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier,userName),
            }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes),SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);

        }
    }
}
