using System.Security.Claims;
using IeradumuParvaldnieksApplication;
using IeradumuParvaldnieksDataModels;
using IeradumuParvaldnieksKlases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IeradumuParvaldnieksAPI.Controllers
{
    [ApiController]
    [Route("api/ieradumi")]
    [Authorize]
    public class IeradumiController : ControllerBase
    {
        private readonly IeradumuService service;

        public IeradumiController(IeradumuService service)
        {
            this.service = service;
        }

        // Iegūst autentificētā lietotāja ID no JWT.
        private string? IegutLietotajaId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        // Pārbauda, vai ieradums pieder autentificētajam lietotājam.
        private async Task<Ieradums?> IegutSavaIeradumaAsync(
            Guid id,
            string lietotajsId)
        {
            try
            {
                Ieradums ieradums =
                    await service.IegutPecIdAsync(id);

                if (ieradums.LietotajsID != lietotajsId)
                {
                    return null;
                }

                return ieradums;
            }
            catch (KeyNotFoundException)
            {
                return null;
            }
        }

        // GET api/ieradumi
        [HttpGet]
        public async Task<ActionResult<List<IeradumsDataModel>>> IegutVisus()
        {
            string? lietotajsId = IegutLietotajaId();

            if (lietotajsId == null)
                return Unauthorized();

            List<Ieradums> visiIeradumi =
                await service.IegutVisusAsync();

            List<IeradumsDataModel> rezultats =
                new List<IeradumsDataModel>();

            foreach (Ieradums ieradums in visiIeradumi)
            {
                if (ieradums.LietotajsID == lietotajsId)
                {
                    rezultats.Add(
                        ParveidotParDataModel(ieradums)
                    );
                }
            }
            return Ok(rezultats);
        }

        // GET api/ieradumi/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<IeradumsDataModel>> IegutPecId(
            Guid id)
        {
            string? lietotajsId = IegutLietotajaId();

            if (lietotajsId == null)
                return Unauthorized();

            Ieradums? ieradums =
                await IegutSavaIeradumaAsync(id, lietotajsId);

            if (ieradums == null)
                return NotFound("Ieradums nav atrasts.");

            return Ok(ParveidotParDataModel(ieradums));
        }

        // POST api/ieradumi
        [HttpPost]
        public async Task<ActionResult<IeradumsDataModel>> Izveidot(
            IzveidotIeradumsDataModel modelis)
        {
            string? lietotajsId = IegutLietotajaId();

            if (lietotajsId == null)
                return Unauthorized();

            try
            {
                IeradumuAtkartosana atkartosana =
                    ParveidotAtkartosanu(modelis.Atkartosana);

                List<NedelasDienas> dienas =
                    ParveidotNedelasDienas(modelis.NedelasDienas);

                Ieradums ieradums = await service.IzveidotAsync(
                    lietotajsId,
                    modelis.Nosaukums,
                    modelis.Apraksts,
                    atkartosana,
                    dienas,
                    modelis.SakumaDatums,
                    modelis.Id
                );

                IeradumsDataModel rezultats =
                    ParveidotParDataModel(ieradums);

                return CreatedAtAction(
                    nameof(IegutPecId),
                    new { id = ieradums.Id },
                    rezultats
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/ieradumi/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Labot(
            Guid id,
            LabotIeradumuDataModel modelis)
        {
            string? lietotajsId = IegutLietotajaId();

            if (lietotajsId == null)
                return Unauthorized();

            Ieradums? ieradums =
                await IegutSavaIeradumaAsync(id, lietotajsId);

            if (ieradums == null)
                return NotFound("Ieradums nav atrasts.");

            try
            {
                IeradumuAtkartosana atkartosana =
                    ParveidotAtkartosanu(modelis.Atkartosana);

                List<NedelasDienas> dienas =
                    ParveidotNedelasDienas(modelis.NedelasDienas);

                await service.LabotAsync(
                    id,
                    modelis.Nosaukums,
                    modelis.Apraksts,
                    atkartosana,
                    dienas,
                    modelis.SakumaDatums
                );
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/ieradumi/{id}/arhivet
        [HttpPut("{id}/arhivet")]
        public async Task<IActionResult> Arhivet(Guid id)
        {
            string? lietotajsId = IegutLietotajaId();

            if (lietotajsId == null)
                return Unauthorized();

            Ieradums? ieradums =
                await IegutSavaIeradumaAsync(id, lietotajsId);

            if (ieradums == null)
                return NotFound("Ieradums nav atrasts.");

            await service.ArhivetAsync(id);

            return NoContent();
        }

        // POST api/ieradumi/{id}/izpildes
        [HttpPost("{id}/izpildes")]
        public async Task<IActionResult> AtzimetKaIzpilditu(
            Guid id,
            AtzimetIzpildiDataModel modelis)
        {
            string? lietotajsId = IegutLietotajaId();

            if (lietotajsId == null)
                return Unauthorized();

            Ieradums? ieradums =
                await IegutSavaIeradumaAsync(id, lietotajsId);

            if (ieradums == null)
                return NotFound("Ieradums nav atrasts.");

            try
            {
                await service.AtzimetKaIzpildituAsync(
                    id,
                    modelis.Datums
                );
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET api/ieradumi/{id}/izpildes
        [HttpGet("{id}/izpildes")]
        public async Task<ActionResult<List<IeradumaIzpildeDataModel>>>
            IegutIzpildes(Guid id)
        {
            string? lietotajsId = IegutLietotajaId();

            if (lietotajsId == null)
                return Unauthorized();

            Ieradums? ieradums =
                await IegutSavaIeradumaAsync(id, lietotajsId);

            if (ieradums == null)
                return NotFound("Ieradums nav atrasts.");

            IReadOnlyList<IeradumaIzpilde> izpildes =
                await service.IegutIzpildesAsync(id);

            List<IeradumaIzpildeDataModel> rezultats = new();

            foreach (IeradumaIzpilde izpilde in izpildes)
            {
                rezultats.Add(
                    new IeradumaIzpildeDataModel
                    {
                        Id = izpilde.Id,
                        IeradumsID = id,
                        Datums = izpilde.Datums
                    }
                );
            }
            return Ok(rezultats);
        }

        // PUT api/ieradumi/{id}/atjaunot
        [HttpPut("{id}/atjaunot")]
        public async Task<IActionResult> AtjaunotNoArhiva(Guid id)
        {
            string? lietotajsId = IegutLietotajaId();

            if (lietotajsId == null)
                return Unauthorized();

            Ieradums? ieradums =
                await IegutSavaIeradumaAsync(id, lietotajsId);

            if (ieradums == null)
                return NotFound("Ieradums nav atrasts.");

            try
            {
                await service.AtjaunotNoArhivaAsync(id);

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private IeradumsDataModel ParveidotParDataModel(
            Ieradums ieradums)
        {
            IeradumsDataModel modelis =
                new IeradumsDataModel
                {
                    Id = ieradums.Id,
                    LietotajsID = ieradums.LietotajsID,
                    Nosaukums = ieradums.Nosaukums,
                    Apraksts = ieradums.Apraksts,
                    Status = ieradums.Status.ToString(),
                    Atkartosana = ieradums.Atkartosana.ToString(),
                    SakumaDatums = ieradums.SakumaDatums,
                    Izveidots = ieradums.Izveidots,
                    Labots = ieradums.Labots,
                    IrIzpilditsSodien =
                        ieradums.IrIzpilditsSodien(),
                    IrIzpildesDienaSodien =
                        ieradums.IrIzpildesDiena(
                            DateOnly.FromDateTime(DateTime.Today)
                        )
                };
            foreach (NedelasDienas diena in ieradums.NedelasDienas)
            {
                modelis.NedelasDienas.Add(diena.ToString());
            }
            return modelis;
        }

        private IeradumuAtkartosana ParveidotAtkartosanu(
            string atkartosana)
        {
            if (Enum.TryParse(
                atkartosana,
                true,
                out IeradumuAtkartosana rezultats))
            {
                return rezultats;
            }

            throw new ArgumentException(
                "Nederīgs atkārtošanās veids."
            );
        }

        private List<NedelasDienas> ParveidotNedelasDienas(
            IEnumerable<string> dienas)
        {
            List<NedelasDienas> rezultats = new();

            foreach (string diena in dienas)
            {
                if (!Enum.TryParse(
                    diena,
                    true,
                    out NedelasDienas nedelasDiena))
                {
                    throw new ArgumentException(
                        "Nederīga nedēļas diena."
                    );
                }

                rezultats.Add(nedelasDiena);
            }
            return rezultats;
        }
    }
}