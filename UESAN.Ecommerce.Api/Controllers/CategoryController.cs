using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UESAN.Ecommerce.CORE.Data;
using UESAN.Ecommerce.CORE.Infrastructure.Repositories;

namespace UESAN.Ecommerce.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryController(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        // GET: api/Category
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _categoryRepository.GetCategories();
            return Ok(categories);
        }

        // GET: api/Category/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _categoryRepository.GetCategoryById(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        // POST: api/Category
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] Category category)
        {
            if (category == null)
            {
                return BadRequest("La categoría no puede ser nula.");
            }

            var newCategoryId = await _categoryRepository.InsertCategory(category);
            return CreatedAtAction(nameof(GetCategoryById),
                new { id = newCategoryId }, category);
        }

        // PUT: api/Category/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] Category category)
        {
            if (id != category.Id)
            {
                return BadRequest("El ID no coincide.");
            }

            await _categoryRepository.UpdateCategory(category);
            return NoContent();
        }

        // DELETE: api/Category/5 (físico)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryRepository.GetCategoryById(id);
            if (category == null)
            {
                return NotFound();
            }

            await _categoryRepository.DeleteCategory(id);
            return NoContent();
        }

        // DELETE: api/Category/logic/5 (lógico)
        [HttpDelete("logic/{id}")]
        public async Task<IActionResult> DeleteCategoryLogic(int id)
        {
            var category = await _categoryRepository.GetCategoryById(id);
            if (category == null)
            {
                return NotFound();
            }

            await _categoryRepository.DeleteCategoryLogic(id);
            return NoContent();
        }
    }
}