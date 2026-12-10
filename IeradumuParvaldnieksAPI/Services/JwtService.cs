using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using IeradumuParvaldnieksDataModels;
using IeradumuParvaldnieksInfrastructure;
using Microsoft.IdentityModel.Tokens;
namespace IeradumuParvaldnieksAPI.Services
{
    public class JwtService
    {
        private readonly IConfiguration configuration;

        public JwtService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public AutentifikacijasAtbildeDataModel IzveidotToken(
            LietotajsEntity lietotajs)
        {
            string key =
                configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "JWT atslēga nav konfigurēta."
                );

            string issuer =
                configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException(
                    "JWT issuer nav konfigurēts."
                );

            string audience =
                configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException(
                    "JWT audience nav konfigurēts."
                );

            int expiresMinutes =
                int.Parse(
                    configuration["Jwt:ExpiresMinutes"]
                    ?? "10080"
                );

            DateTimeOffset derigsLidz =
                DateTimeOffset.UtcNow
                    .AddMinutes(expiresMinutes);

            List<Claim> claims = new()
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    lietotajs.Id.ToString()
                ),
                new Claim(
                    ClaimTypes.Name,
                    lietotajs.Lietotajvards
                )
            };

            SymmetricSecurityKey securityKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(key)
                );

            SigningCredentials credentials =
                new SigningCredentials(
                    securityKey,
                    SecurityAlgorithms.HmacSha256
                );

            JwtSecurityToken token =
                new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: derigsLidz.UtcDateTime,
                    signingCredentials: credentials
                );

            string tokenString =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);

            return new AutentifikacijasAtbildeDataModel
            {
                Token = tokenString,
                LietotajsId = lietotajs.Id,
                Lietotajvards =
                    lietotajs.Lietotajvards,
                DerigsLidz = derigsLidz
            };
        }
    }
}