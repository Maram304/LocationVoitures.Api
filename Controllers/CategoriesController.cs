using LocationVoitures.Api.Models;
using LocationVoitures.Api.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LocationVoitures.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryVoitureRepository _repo;

        public CategoriesController(ICategoryVoitureRepository repo)
        {
            _repo = repo;
        }

        // GET: api/categories
        [HttpGet]
        public IActionResult GetAll()
        {
            var categories = _repo.GetAll();
            return Ok(categories);
        }

        // GET: api/categories/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _repo.GetById(id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }

        // POST: api/categories
        [HttpPost]
        public IActionResult Create(CategoryVoiture category)
        {
            _repo.Add(category);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        // PUT: api/categories/5
        [HttpPut("{id}")]
        public IActionResult Update(int id, CategoryVoiture category)
        {
            if (id != category.Id)
                return BadRequest();

            if (!_repo.Exists(id))
                return NotFound();

            _repo.Update(category);
            return NoContent();
        }

        // DELETE: api/categories/5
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
