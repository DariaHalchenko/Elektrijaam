using Elektrijaam.Data;
using Elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarbijaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TarbijaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Tarbija>> GetTarbijad()
        {
            return _context.Tarbijad
                .Include(t => t.Kontaktandmed)
                .Include(t => t.Asukoht)
                .ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Tarbija> GetTarbija(int id)
        {
            var tarbija = _context.Tarbijad
                .Include(t => t.Kontaktandmed)
                .Include(t => t.Asukoht)
                .FirstOrDefault(t => t.Id == id);

            if (tarbija == null)
                return NotFound($"Tarbija ID={id} ei leitud.");

            return tarbija;
        }

        [HttpPost]
        public ActionResult<Tarbija> PostTarbija([FromBody] Tarbija tarbija)
        {
            var kontakt = _context.Kontaktandmed.Find(tarbija.KontaktandmedId);
            var asukoht = _context.Asukohad.Find(tarbija.AsukohtId);

            if (kontakt == null || asukoht == null)
                return BadRequest("Kontaktandmed või Asukoht ei leitud.");

            tarbija.Kontaktandmed = kontakt;
            tarbija.Asukoht = asukoht;

            _context.Tarbijad.Add(tarbija);
            _context.SaveChanges();

            var result = _context.Tarbijad
                .Include(t => t.Kontaktandmed)
                .Include(t => t.Asukoht)
                .FirstOrDefault(t => t.Id == tarbija.Id);

            return CreatedAtAction(nameof(GetTarbija), new { id = tarbija.Id }, result);
        }

        [HttpPost("/save-many-tarbijad")]
        public ActionResult<List<Tarbija>> SaveManyTarbijad([FromBody] List<Tarbija> tarbijad)
        {
            foreach (var tarbija in tarbijad)
            {
                var kontakt = _context.Kontaktandmed.Find(tarbija.KontaktandmedId);
                var asukoht = _context.Asukohad.Find(tarbija.AsukohtId);

                if (kontakt == null)
                    return BadRequest($"Kontaktandmed ID={tarbija.KontaktandmedId} ei leitud tarbijal '{tarbija.Nimi}'.");
                if (asukoht == null)
                    return BadRequest($"Asukoht ID={tarbija.AsukohtId} ei leitud tarbijal '{tarbija.Nimi}'.");

                tarbija.Kontaktandmed = kontakt;
                tarbija.Asukoht = asukoht;
            }

            _context.Tarbijad.AddRange(tarbijad);
            _context.SaveChanges();

            var result = _context.Tarbijad
                .Include(t => t.Kontaktandmed)
                .Include(t => t.Asukoht)
                .Where(t => tarbijad.Select(x => x.Id).Contains(t.Id))
                .ToList();

            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<List<Tarbija>> PutTarbija(int id, [FromBody] Tarbija updated)
        {
            var tarbija = _context.Tarbijad.Find(id);
            if (tarbija == null)
                return NotFound($"Tarbija ID={id} ei leitud.");

            var kontakt = _context.Kontaktandmed.Find(updated.KontaktandmedId);
            var asukoht = _context.Asukohad.Find(updated.AsukohtId);

            if (kontakt == null || asukoht == null)
                return BadRequest("Kontaktandmed või Asukoht ei leitud.");

            tarbija.Nimi = updated.Nimi;
            tarbija.KontaktandmedId = updated.KontaktandmedId;
            tarbija.AsukohtId = updated.AsukohtId;
            tarbija.Kontaktandmed = kontakt;
            tarbija.Asukoht = asukoht;

            _context.Tarbijad.Update(tarbija);
            _context.SaveChanges();

            return Ok(_context.Tarbijad
                .Include(t => t.Kontaktandmed)
                .Include(t => t.Asukoht)
                .ToList());
        }

        [HttpDelete("{id}")]
        public ActionResult<List<Tarbija>> DeleteTarbija(int id)
        {
            var tarbija = _context.Tarbijad.Find(id);
            if (tarbija != null)
            {
                _context.Tarbijad.Remove(tarbija);
                _context.SaveChanges();
            }

            return _context.Tarbijad
                .Include(t => t.Kontaktandmed)
                .Include(t => t.Asukoht)
                .ToList();
        }
    }
}
