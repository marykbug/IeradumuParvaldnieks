using IeradumuParvaldnieksInfrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace IeradumuParvaldnieksAPI.Services
{
    public class LietotajuService
    {
        private readonly IeradumuDbContext dbContext;
        private readonly IPasswordHasher<LietotajsEntity> passwordHasher;

        public LietotajuService(
            IeradumuDbContext dbContext,
            IPasswordHasher<LietotajsEntity> passwordHasher)
        {
            this.dbContext = dbContext;
            this.passwordHasher = passwordHasher;
        }

        public async Task<LietotajsEntity> RegistretAsync(
            string lietotajvards,
            string parole)
        {
            lietotajvards = lietotajvards.Trim();

            if (string.IsNullOrWhiteSpace(lietotajvards))
            {
                throw new InvalidOperationException(
                    "Lietotājvārds nedrīkst būt tukšs."
                );
            }

            if (string.IsNullOrWhiteSpace(parole))
            {
                throw new InvalidOperationException(
                    "Parole nedrīkst būt tukša."
                );
            }

            if (parole.Length < 6)
            {
                throw new InvalidOperationException(
                    "Parolei jābūt vismaz 6 rakstzīmes garai."
                );
            }

            bool eksiste =
                await dbContext.Lietotaji.AnyAsync(
                    l => l.Lietotajvards == lietotajvards
                );

            if (eksiste)
            {
                throw new InvalidOperationException(
                    "Lietotājs ar šādu lietotājvārdu jau eksistē."
                );
            }

            LietotajsEntity lietotajs =
                new LietotajsEntity
                {
                    Id = Guid.NewGuid(),
                    Lietotajvards = lietotajvards,
                    Izveidots = DateTimeOffset.UtcNow
                };

            lietotajs.ParolesHash =
                passwordHasher.HashPassword(
                    lietotajs,
                    parole
                );

            dbContext.Lietotaji.Add(lietotajs);

            await dbContext.SaveChangesAsync();

            return lietotajs;
        }

        public async Task<LietotajsEntity?> ParbauditIelogosanosAsync(
            string lietotajvards,
            string parole)
        {
            lietotajvards = lietotajvards.Trim();

            LietotajsEntity? lietotajs =
                await dbContext.Lietotaji.FirstOrDefaultAsync(
                    l => l.Lietotajvards == lietotajvards
                );

            if (lietotajs == null)
            {
                return null;
            }

            PasswordVerificationResult rezultats =
                passwordHasher.VerifyHashedPassword(
                    lietotajs,
                    lietotajs.ParolesHash,
                    parole
                );

            if (rezultats == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return lietotajs;
        }
    }
}