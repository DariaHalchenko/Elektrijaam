using Elektrijaam.Data;
using Elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArveController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ArveController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Arve>> GetArved()
        {
            return _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Arve> GetArve(int id)
        {
            var arve = _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .FirstOrDefault(a => a.Id == id);

            if (arve == null)
                return NotFound($"Arve ID={id} ei leitud.");

            return arve;
        }

        [HttpPost]
        public ActionResult<Arve> PostArve([FromBody] Arve arve)
        {
            var maksestaatus = _context.Maksestaatused.Find(arve.MaksestaatusId);
            var tarbija = _context.Tarbijad.Find(arve.TarbijaId);

            if (maksestaatus == null)
                return BadRequest($"Maksestaatus ID={arve.MaksestaatusId} ei leitud.");
            if (tarbija == null)
                return BadRequest($"Tarbija ID={arve.TarbijaId} ei leitud.");

            arve.Maksestaatus = maksestaatus;
            arve.Tarbija = tarbija;

            _context.Arved.Add(arve);
            _context.SaveChanges();

            var result = _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .FirstOrDefault(a => a.Id == arve.Id);

            return CreatedAtAction(nameof(GetArve), new { id = arve.Id }, result);
        }

        [HttpPost("/save-many-arved")]
        public ActionResult<List<Arve>> SaveManyArved([FromBody] List<Arve> arved)
        {
            foreach (var arve in arved)
            {
                var maksestaatus = _context.Maksestaatused.Find(arve.MaksestaatusId);
                var tarbija = _context.Tarbijad.Find(arve.TarbijaId);

                if (maksestaatus == null)
                    return BadRequest($"Maksestaatus ID={arve.MaksestaatusId} ei leitud arvel (summa {arve.Summa}).");
                if (tarbija == null)
                    return BadRequest($"Tarbija ID={arve.TarbijaId} ei leitud arvel (summa {arve.Summa}).");

                arve.Maksestaatus = maksestaatus;
                arve.Tarbija = tarbija;
            }

            _context.Arved.AddRange(arved);
            _context.SaveChanges();

            var result = _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .Where(a => arved.Select(x => x.Id).Contains(a.Id))
                .ToList();

            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<List<Arve>> PutArve(int id, [FromBody] Arve updatedArve)
        {
            var arve = _context.Arved.Find(id);
            if (arve == null)
                return NotFound($"Arve ID={id} ei leitud.");

            var maksestaatus = _context.Maksestaatused.Find(updatedArve.MaksestaatusId);
            var tarbija = _context.Tarbijad.Find(updatedArve.TarbijaId);

            if (maksestaatus == null || tarbija == null)
                return BadRequest("Maksestaatus või Tarbija ei leitud.");

            arve.Kuupaev = updatedArve.Kuupaev;
            arve.Summa = updatedArve.Summa;
            arve.TarbimiseKogus = updatedArve.TarbimiseKogus;
            arve.MaksestaatusId = updatedArve.MaksestaatusId;
            arve.TarbijaId = updatedArve.TarbijaId;
            arve.Maksestaatus = maksestaatus;
            arve.Tarbija = tarbija;

            _context.Arved.Update(arve);
            _context.SaveChanges();

            return Ok(_context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .ToList());
        }

        [HttpDelete("{id}")]
        public ActionResult<List<Arve>> DeleteArve(int id)
        {
            var arve = _context.Arved.Find(id);
            if (arve != null)
            {
                _context.Arved.Remove(arve);
                _context.SaveChanges();
            }

            return _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .ToList();
        }

        // Kõik maksmata arved kõikide tarbijate osas
        [HttpGet("maksmata")]
        public ActionResult<List<Arve>> GetMaksmataArved()
        {
            return _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .Where(a => !a.Maksestaatus.Makseseisund)
                .ToList();
        }

        // Kõik maksmata arved kõikide tarbijate osas, millel on maksetähtaeg ületatud
        [HttpGet("maksmata/uletatud")]
        public ActionResult<List<Arve>> GetMaksmataUletatudArved()
        {
            var now = DateTime.Now;
            return _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .Where(a => !a.Maksestaatus.Makseseisund && a.Maksestaatus.MaksmiseTahtaeg < now)
                .ToList();
        }

        // Kõik ühe tarbija maksmata arved
        [HttpGet("tarbija/{tarbijaId}/maksmata")]
        public ActionResult<List<Arve>> GetTarbijaMaksmataArved(int tarbijaId)
        {
            return _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .Where(a => a.TarbijaId == tarbijaId && !a.Maksestaatus.Makseseisund)
                .ToList();
        }

        // Kõik ühe tarbija maksmata arved, millel maksetähtaeg ületatud
        [HttpGet("tarbija/{tarbijaId}/maksmata/uletatud")]
        public ActionResult<List<Arve>> GetTarbijaMaksmataUletatudArved(int tarbijaId)
        {
            var now = DateTime.Now;
            return _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .Where(a => a.TarbijaId == tarbijaId && !a.Maksestaatus.Makseseisund && a.Maksestaatus.MaksmiseTahtaeg < now)
                .ToList();
        }

        // Kõik ühe tarbija arved
        [HttpGet("tarbija/{tarbijaId}")]
        public ActionResult<List<Arve>> GetTarbijaArved(int tarbijaId)
        {
            return _context.Arved
                .Include(a => a.Maksestaatus)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Kontaktandmed)
                .Include(a => a.Tarbija)
                    .ThenInclude(t => t.Asukoht)
                .Where(a => a.TarbijaId == tarbijaId)
                .ToList();
        }

        // Ühe tarbija kõikide arvete summa kokku
        [HttpGet("tarbija/{tarbijaId}/summa")]
        public ActionResult<decimal> GetTarbijaArveteSumma(int tarbijaId)
        {
            return _context.Arved
                .Where(a => a.TarbijaId == tarbijaId)
                .Sum(a => a.Summa);
        }
    }
}
