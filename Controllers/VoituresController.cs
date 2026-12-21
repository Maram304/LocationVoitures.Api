using LocationVoitures.Api.Models;
using LocationVoitures.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoituresController : ControllerBase
    {
        private readonly IVoitureRepository _repo;

        public VoituresController(IVoitureRepository repo)
        {
            _repo = repo;
        }

        // GET: api/voitures
        [HttpGet]
        public IActionResult GetAll()
        {
            var voitures = _repo.GetAll();
            return Ok(voitures);
        }

        // GET: api/voitures/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var voiture = _repo.GetById(id);
            if (voiture == null)
                return NotFound();

            return Ok(voiture);
        }

        // GET: api/voitures/category/2
        [HttpGet("category/{categoryId}")]
        public IActionResult GetByCategory(int categoryId)
        {
            var voitures = _repo.GetByCategoryId(categoryId);
            return Ok(voitures);
        }

        // POST: api/voitures
        [HttpPost]
        public IActionResult Create(Voiture voiture)
        {
            _repo.Add(voiture);
            return CreatedAtAction(nameof(GetById), new { id = voiture.Id }, voiture);
        }

        // PUT: api/voitures/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, Voiture voiture)
        {
            if (id != voiture.Id)
                return BadRequest();

            if (!_repo.Exists(id))
                return NotFound();

            _repo.Update(voiture);
            return NoContent();
        }

        // DELETE: api/voitures/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_repo.Exists(id))
                return NotFound();

            _repo.Delete(id);
            return NoContent();
        }
    }
}
