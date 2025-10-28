using Elektrijaam.Data;
using Elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeadmeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SeadmeController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Seade>> GetSeadmed()
        {
            return _context.Seadmed.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Seade> GetSeade(int id)
        {
            var seade = _context.Seadmed.Find(id);
            if (seade == null)
                return NotFound($"Seade ID={id} ei leitud.");
            return seade;
        }

        [HttpPost]
        public ActionResult<Seade> PostSeade([FromBody] Seade seade)
        {
            if (seade.Jaakmaksumus > seade.Soetusmaksumus)
                return BadRequest("Jääkmaksumus ei saa olla suurem kui soetusmaksumus.");

            _context.Seadmed.Add(seade);
            _context.SaveChanges();

            var result = _context.Seadmed.FirstOrDefault(s => s.Id == seade.Id);
            return CreatedAtAction(nameof(GetSeade), new { id = seade.Id }, result);
        }

        [HttpPost("/save-many-seadmed")]
        public ActionResult<List<Seade>> SaveManySeadmed([FromBody] List<Seade> seadmed)
        {
            foreach (var seade in seadmed)
            {
                if (seade.Jaakmaksumus > seade.Soetusmaksumus)
                    return BadRequest($"Seade '{seade.Nimetus}': jääkmaksumus ei saa olla suurem kui soetusmaksumus.");
            }

            _context.Seadmed.AddRange(seadmed);
            _context.SaveChanges();

            var result = _context.Seadmed
                .Where(s => seadmed.Select(x => x.Id).Contains(s.Id))
                .ToList();

            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<List<Seade>> PutSeade(int id, [FromBody] Seade updatedSeade)
        {
            var seade = _context.Seadmed.Find(id);
            if (seade == null)
                return NotFound($"Seade ID={id} ei leitud.");
            if (updatedSeade.Jaakmaksumus > updatedSeade.Soetusmaksumus)
                return BadRequest("Jääkmaksumus ei saa olla suurem kui soetusmaksumus.");

            seade.Nimetus = updatedSeade.Nimetus;
            seade.Tootja = updatedSeade.Tootja;
            seade.JargmineHooldusaeg = updatedSeade.JargmineHooldusaeg;
            seade.Jaakmaksumus = updatedSeade.Jaakmaksumus;
            seade.Soetusmaksumus = updatedSeade.Soetusmaksumus;
            seade.Aktiivne = updatedSeade.Aktiivne;

            _context.Seadmed.Update(seade);
            _context.SaveChanges();

            return Ok(_context.Seadmed.ToList());
        }

        [HttpDelete("{id}")]
        public ActionResult<List<Seade>> DeleteSeade(int id)
        {
            var seade = _context.Seadmed.Find(id);
            if (seade != null)
            {
                _context.Seadmed.Remove(seade);
                _context.SaveChanges();
            }

            return _context.Seadmed.ToList();
        }

        // Näita kõiki seadmeid, mida on vaja hooldada (hoolduskuupäev minevikus)
        [HttpGet("hooldusvajadus")]
        public ActionResult<List<Seade>> GetHooldusVajadus()
        {
            var now = DateTime.Now;
            return _context.Seadmed.Where(s => s.JargmineHooldusaeg < now).ToList();
        }

        // Näita kõikide seadmete soetusmaksumust kokku
        [HttpGet("soetusmaksumus/summa")]
        public ActionResult<decimal> GetSoetusmaksumusSumma()
        {
            return _context.Seadmed.Sum(s => s.Soetusmaksumus);
        }

        // Näita kõikide seadmete jääkmaksumust kokku
        [HttpGet("jaakmaksumus/summa")]
        public ActionResult<decimal> GetJaakmaksumusSumma()
        {
            return _context.Seadmed.Sum(s => s.Jaakmaksumus);
        }

        // Näita kõiki mitteaktiivseid seadmeid
        [HttpGet("mitteaktiivsed")]
        public ActionResult<List<Seade>> GetMitteaktiivsed()
        {
            return _context.Seadmed.Where(s => !s.Aktiivne).ToList();
        }

        // Näita kõiki aktiivseid seadmeid
        [HttpGet("aktiivsed")]
        public ActionResult<List<Seade>> GetAktiivsed()
        {
            return _context.Seadmed.Where(s => s.Aktiivne).ToList();
        }
    }
}
