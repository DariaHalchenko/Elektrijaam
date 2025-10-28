using Elektrijaam.Data;
using Elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AsukohtController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AsukohtController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Asukoht>> GetAsukohad()
        {
            return _context.Asukohad.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Asukoht> GetAsukoht(int id)
        {
            var asukoht = _context.Asukohad.Find(id);
            if (asukoht == null)
                return NotFound($"Asukoht ID={id} ei leitud.");
            return asukoht;
        }

        [HttpPost]
        public ActionResult<Asukoht> PostAsukoht([FromBody] Asukoht asukoht)
        {
            _context.Asukohad.Add(asukoht);
            _context.SaveChanges();

            var result = _context.Asukohad.FirstOrDefault(a => a.Id == asukoht.Id);
            return CreatedAtAction(nameof(GetAsukoht), new { id = asukoht.Id }, result);
        }

        [HttpPost("/save-many-asukohad")]
        public ActionResult<List<Asukoht>> SaveManyAsukohad([FromBody] List<Asukoht> asukohad)
        {
            _context.Asukohad.AddRange(asukohad);
            _context.SaveChanges();

            var result = _context.Asukohad
                .Where(a => asukohad.Select(x => x.Id).Contains(a.Id))
                .ToList();

            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<List<Asukoht>> PutAsukoht(int id, [FromBody] Asukoht updatedAsukoht)
        {
            var asukoht = _context.Asukohad.Find(id);
            if (asukoht == null)
                return NotFound($"Asukoht ID={id} ei leitud.");

            asukoht.Tanav = updatedAsukoht.Tanav;
            asukoht.Maja = updatedAsukoht.Maja;
            asukoht.Linn = updatedAsukoht.Linn;
            asukoht.Postiindeks = updatedAsukoht.Postiindeks;

            _context.Asukohad.Update(asukoht);
            _context.SaveChanges();

            return Ok(_context.Asukohad.ToList());
        }

        [HttpDelete("{id}")]
        public ActionResult<List<Asukoht>> DeleteAsukoht(int id)
        {
            var asukoht = _context.Asukohad.Find(id);
            if (asukoht != null)
            {
                _context.Asukohad.Remove(asukoht);
                _context.SaveChanges();
            }

            return _context.Asukohad.ToList();
        }
    }
}
