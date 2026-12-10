using IeradumuParvaldnieksAPI.Services;
using IeradumuParvaldnieksDataModels;
using Microsoft.AspNetCore.Mvc;

namespace IeradumuParvaldnieksAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly LietotajuService lietotajuService;
        private readonly JwtService jwtService;

        public AuthController(
            LietotajuService lietotajuService,
            JwtService jwtService)
        {
            this.lietotajuService = lietotajuService;
            this.jwtService = jwtService;
        }

        // POST api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Registret(
            RegistracijaDataModel modelis)
        {
            try
            {
                var lietotajs =
                    await lietotajuService.RegistretAsync(
                        modelis.Lietotajvards,
                        modelis.Parole
                    );

                return Ok(new
                {
                    Zinjojums = "Lietotājs veiksmīgi reģistrēts.",
                    LietotajsId = lietotajs.Id,
                    Lietotajvards = lietotajs.Lietotajvards
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    Kluda = ex.Message
                });
            }
        }

        // POST api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AutentifikacijasAtbildeDataModel>>
            Ielogoties(IelogosanaDataModel modelis)
        {
            var lietotajs =
                await lietotajuService.ParbauditIelogosanosAsync(
                    modelis.Lietotajvards,
                    modelis.Parole
                );

            if (lietotajs == null)
            {
                return Unauthorized(new
                {
                    Kluda = "Nepareizs lietotājvārds vai parole."
                });
            }

            AutentifikacijasAtbildeDataModel atbilde =
                jwtService.IzveidotToken(lietotajs);

            return Ok(atbilde);
        }
    }
}
