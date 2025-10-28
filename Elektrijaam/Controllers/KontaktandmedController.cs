using Elektrijaam.Data;
using Elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KontaktandmedController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public KontaktandmedController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Kontaktandmed>> GetKontaktandmed()
        {
            return _context.Kontaktandmed.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Kontaktandmed> GetKontakt(int id)
        {
            var kontakt = _context.Kontaktandmed.Find(id);
            if (kontakt == null)
                return NotFound($"Kontaktandmed ID={id} ei leitud.");
            return kontakt;
        }

        [HttpPost]
        public ActionResult<Kontaktandmed> PostKontakt([FromBody] Kontaktandmed kontakt)
        {
            _context.Kontaktandmed.Add(kontakt);
            _context.SaveChanges();

            var result = _context.Kontaktandmed.FirstOrDefault(k => k.Id == kontakt.Id);
            return CreatedAtAction(nameof(GetKontakt), new { id = kontakt.Id }, result);
        }

        [HttpPost("/save-many-kontaktandmed")]
        public ActionResult<List<Kontaktandmed>> SaveManyKontaktandmed([FromBody] List<Kontaktandmed> kontaktid)
        {
            _context.Kontaktandmed.AddRange(kontaktid);
            _context.SaveChanges();

            var result = _context.Kontaktandmed
                .Where(k => kontaktid.Select(x => x.Id).Contains(k.Id))
                .ToList();

            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<List<Kontaktandmed>> PutKontakt(int id, [FromBody] Kontaktandmed updated)
        {
            var kontakt = _context.Kontaktandmed.Find(id);
            if (kontakt == null)
                return NotFound($"Kontaktandmed ID={id} ei leitud.");

            kontakt.Telefoninumber = updated.Telefoninumber;
            kontakt.Email = updated.Email;

            _context.Kontaktandmed.Update(kontakt);
            _context.SaveChanges();

            return Ok(_context.Kontaktandmed.ToList());
        }

        [HttpDelete("{id}")]
        public ActionResult<List<Kontaktandmed>> DeleteKontakt(int id)
        {
            var kontakt = _context.Kontaktandmed.Find(id);
            if (kontakt != null)
            {
                _context.Kontaktandmed.Remove(kontakt);
                _context.SaveChanges();
            }

            return _context.Kontaktandmed.ToList();
        }
    }
}
