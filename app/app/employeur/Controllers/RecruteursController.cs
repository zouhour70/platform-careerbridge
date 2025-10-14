using app.Data;
using app.employeur.DTOs;
using app.employeur.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace app_recrut.employeur.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecruteursController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RecruteursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Recruteurs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecruteurDTO>>> GetRecruteurs()
        {
            var recruteurs = await _context.Recruteurs
                .Select(r => new RecruteurDTO
                {
                    Id = r.Id,
                    Email = r.Email,
                    Password = r.Password,
                    Role = r.Role,
                    Nom = r.Nom,
                    Matricule = r.Matricule,
                    Address = r.Address,
                    Secteur = r.Secteur,
                    Taille = r.Taille,
                    NumTel = r.NumTel,
                    Photo = r.Photo
                })
                .ToListAsync();

            return Ok(recruteurs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RecruteurDTO>> GetRecruteur(int id)
        {
            try
            {
                var recruteur = await _context.Recruteurs
                    .Select(r => new RecruteurDTO
                    {
                        Id = r.Id,
                        Email = r.Email,
                        Password = r.Password,
                        Role = r.Role,
                        Nom = r.Nom,
                        Matricule = r.Matricule,
                        Address = r.Address,
                        Secteur = r.Secteur,
                        Taille = r.Taille,
                        NumTel = r.NumTel,
                        Photo = r.Photo
                    })
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (recruteur == null)
                {
                    return NotFound(new { message = "Recruteur non trouvé." });
                }

                return Ok(recruteur);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Une erreur est survenue lors de la récupération du recruteur.", error = ex.Message });
            }
        }
        // POST: api/Recruteurs
        [HttpPost]
        public async Task<ActionResult<RecruteurDTO>> CreateRecruteur(RecruteurDTO recruteurDTO)
        {
            var recruteur = new Recruteur
            {
                Email = recruteurDTO.Email,
                Password = recruteurDTO.Password,
                // Ne pas assigner Role ici, laisser la valeur par défaut du modèle s'appliquer
                Nom = recruteurDTO.Nom,
                Matricule = recruteurDTO.Matricule,
                Address = recruteurDTO.Address,
                Secteur = recruteurDTO.Secteur,
                Taille = recruteurDTO.Taille,
                NumTel = recruteurDTO.NumTel,
                Photo = recruteurDTO.Photo
            };

            // Si une valeur pour Role est fournie, l'assigner après la création de l'objet
            if (recruteurDTO.Role != null)
            {
                recruteur.Role = recruteurDTO.Role;
            }

            _context.Recruteurs.Add(recruteur);
            await _context.SaveChangesAsync();

            recruteurDTO.Id = recruteur.Id;
            return CreatedAtAction(nameof(GetRecruteur), new { id = recruteur.Id }, recruteurDTO);
        }

        // PUT: api/Recruteurs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRecruteur(int id, RecruteurDTO recruteurDTO)
        {
            if (id != recruteurDTO.Id)
            {
                return BadRequest();
            }

            var recruteur = await _context.Recruteurs.FindAsync(id);
            if (recruteur == null)
            {
                return NotFound();
            }

            recruteur.Email = recruteurDTO.Email;
            recruteur.Password = recruteurDTO.Password;
            recruteur.Role = recruteurDTO.Role ?? "Recruteur"; // Garder la valeur par défaut si null
            recruteur.Nom = recruteurDTO.Nom;
            recruteur.Matricule = recruteurDTO.Matricule;
            recruteur.Address = recruteurDTO.Address;
            recruteur.Secteur = recruteurDTO.Secteur;
            recruteur.Taille = recruteurDTO.Taille;
            recruteur.NumTel = recruteurDTO.NumTel;
            recruteur.Photo = recruteurDTO.Photo;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Recruteurs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecruteur(int id)
        {
            var recruteur = await _context.Recruteurs.FindAsync(id);
            if (recruteur == null)
            {
                return NotFound();
            }

            _context.Recruteurs.Remove(recruteur);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PUT: api/Recruteurs/Block/5
        [HttpPut("Block/{id}")]
        public async Task<IActionResult> BlockRecruteur(int id)
        {
            var recruteur = await _context.Recruteurs.FindAsync(id);
            if (recruteur == null)
            {
                return NotFound(new { message = "Recruteur non trouvé." });
            }

            recruteur.Blocked = true; // You'll need to add this property to your Recruteur model
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PUT: api/Recruteurs/Unblock/5
        [HttpPut("Unblock/{id}")]
        public async Task<IActionResult> UnblockRecruteur(int id)
        {
            var recruteur = await _context.Recruteurs.FindAsync(id);
            if (recruteur == null)
            {
                return NotFound(new { message = "Recruteur non trouvé." });
            }

            recruteur.Blocked = false; // You'll need to add this property to your Recruteur model
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

}
