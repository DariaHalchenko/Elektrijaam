using Elektrijaam.Data;
using Elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Elektrijaam.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaksestaatusController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MaksestaatusController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<Maksestaatus>> GetMaksestaatused()
        {
            return _context.Maksestaatused.ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Maksestaatus> GetMaksestaatus(int id)
        {
            var ms = _context.Maksestaatused.Find(id);
            if (ms == null)
                return NotFound($"Maksestaatus ID={id} ei leitud.");
            return ms;
        }

        [HttpPost]
        public ActionResult<Maksestaatus> PostMaksestaatus([FromBody] Maksestaatus ms)
        {
            _context.Maksestaatused.Add(ms);
            _context.SaveChanges();

            var result = _context.Maksestaatused.FirstOrDefault(x => x.Id == ms.Id);
            return CreatedAtAction(nameof(GetMaksestaatus), new { id = ms.Id }, result);
        }

        [HttpPost("/save-many-maksestaatused")]
        public ActionResult<List<Maksestaatus>> SaveManyMaksestaatused([FromBody] List<Maksestaatus> msList)
        {
            _context.Maksestaatused.AddRange(msList);
            _context.SaveChanges();

            var result = _context.Maksestaatused
                .Where(x => msList.Select(m => m.Id).Contains(x.Id))
                .ToList();

            return Ok(result);
        }

        [HttpPut("{id}")]
        public ActionResult<List<Maksestaatus>> PutMaksestaatus(int id, [FromBody] Maksestaatus updated)
        {
            var ms = _context.Maksestaatused.Find(id);
            if (ms == null)
                return NotFound($"Maksestaatus ID={id} ei leitud.");

            ms.Makseseisund = updated.Makseseisund;
            ms.MaksmiseTahtaeg = updated.MaksmiseTahtaeg;
            ms.MakstudSumma = updated.MakstudSumma;
            ms.MaksmiseKuupaev = updated.MaksmiseKuupaev;

            _context.Maksestaatused.Update(ms);
            _context.SaveChanges();

            return Ok(_context.Maksestaatused.ToList());
        }

        [HttpDelete("{id}")]
        public ActionResult<List<Maksestaatus>> DeleteMaksestaatus(int id)
        {
            var ms = _context.Maksestaatused.Find(id);
            if (ms != null)
            {
                _context.Maksestaatused.Remove(ms);
                _context.SaveChanges();
            }

            return _context.Maksestaatused.ToList();
        }
    }
}
