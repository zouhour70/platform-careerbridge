using app.Data;
using app.employeur.DTOs;
using app.employeur.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace app.employeur.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SousCategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SousCategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/SousCategories?categoryId={id}
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SousCategoryDTO>>> GetSousCategories([FromQuery] int? categoryId)
        {
            var query = _context.SousCategories.AsQueryable();

            // Filtrer par categoryId si fourni
            if (categoryId.HasValue)
            {
                int catId = categoryId.Value; // Stocker la valeur dans une variable locale
                query = query.Where(sc => sc.IdCat == catId);
            }

            var sousCategories = await query
                .Select(sc => new SousCategoryDTO
                {
                    Id = sc.Id,
                    Nom = sc.Nom,
                    IdCat = sc.Id
                })
                .ToListAsync();

            return Ok(sousCategories);
        }

        // GET: api/SousCategories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SousCategoryDTO>> GetSousCategory(int id)
        {
            var sousCategory = await _context.SousCategories
                .Select(sc => new SousCategoryDTO
                {
                    Id = sc.Id,
                    Nom = sc.Nom,
                    IdCat = sc.Id
                })
                .FirstOrDefaultAsync(sc => sc.Id == id);

            if (sousCategory == null)
            {
                return NotFound();
            }

            return Ok(sousCategory);
        }

        // POST: api/SousCategories
        [HttpPost]
        public async Task<ActionResult<SousCategoryDTO>> CreateSousCategory(SousCategoryDTO sousCategoryDTO)
        {
            var sousCategory = new SousCategory
            {
                Nom = sousCategoryDTO.Nom,
                IdCat = sousCategoryDTO.IdCat
            };

            _context.SousCategories.Add(sousCategory);
            await _context.SaveChangesAsync();

            sousCategoryDTO.Id = sousCategory.Id;
            return CreatedAtAction(nameof(GetSousCategory), new { id = sousCategory.Id }, sousCategoryDTO);
        }

        // PUT: api/SousCategories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSousCategory(int id, SousCategoryDTO sousCategoryDTO)
        {
            if (id != sousCategoryDTO.Id)
            {
                return BadRequest();
            }

            var sousCategory = await _context.SousCategories.FindAsync(id);
            if (sousCategory == null)
            {
                return NotFound();
            }

            sousCategory.Nom = sousCategoryDTO.Nom;
            sousCategory.IdCat = sousCategoryDTO.IdCat;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/SousCategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSousCategory(int id)
        {
            try
            {
                var sousCategory = await _context.SousCategories.FindAsync(id);
                if (sousCategory == null)
                {
                    return NotFound(new { message = "Sous-catégorie non trouvée." });
                }

                // Check if there are any related records that would cause a constraint violation
                // For example, if job offers reference this sub-category:
                // var hasRelatedRecords = await _context.Offres.AnyAsync(o => o.IdSousCategorie == id);
                // if (hasRelatedRecords)
                // {
                //     return BadRequest(new { message = "Impossible de supprimer cette sous-catégorie car elle est référencée par des offres d'emploi." });
                // }

                _context.SousCategories.Remove(sousCategory);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                // Log the exception
                Console.WriteLine($"Error deleting sous-category: {ex.Message}");

                // Return a 500 with details
                return StatusCode(500, new { message = "Une erreur est survenue lors de la suppression de la sous-catégorie.", error = ex.Message });
            }
        }
    }
}