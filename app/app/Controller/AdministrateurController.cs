using app.Commun.Models;
using app.Data;
using app.DTOs;
using app.employeur.DTOs;
using app.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MonResto.API.Dto;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace app.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdministrateursController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdministrateursController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("Offres")]
        public async Task<ActionResult<IEnumerable<OffreDTO>>> GetAllOffres()
        {
            var offres = await _context.Offres.ToListAsync();
            var sousCategories = await _context.SousCategories.ToListAsync();

            // Create a lookup dictionary for quick access to subcategory names
            var sousCategoryNames = sousCategories.ToDictionary(sc => sc.Id, sc => sc.Nom);

            var offreDTOs = offres.Select(o => new OffreDTO
            {
                IdOffre = o.IdOffre,
                Address = o.Address,
                Contact = o.Contact,
                PostesVacants = o.PostesVacants,
                CompetenceRequise = o.CompetenceRequise,
                LanguesRequirees = o.LanguesRequirees,
                NiveauEtude = o.NiveauEtude,
                IdSCat = o.IdSCat,
                // Look up the subcategory name from the dictionary
                RecruteurId = o.RecruteurId
            }).ToList();

            return Ok(offreDTOs);
        }

        // PUT: api/Administrateurs/Offres/Accept/5
        [HttpPut("Offres/Accept/{id}")]
        public async Task<IActionResult> AcceptOffre(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null)
            {
                return NotFound();
            }

            offre.Status = "Accepted"; // Set the offer status to "Accepted"
            await _context.SaveChangesAsync();

            return Ok(offre); // Return the updated offer
        }

        // PUT: api/Administrateurs/Offres/Refuse/5
        [HttpPut("Offres/Refuse/{id}")]
        public async Task<IActionResult> RefuseOffre(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null)
            {
                return NotFound();
            }

            offre.Status = "Refused"; // Set the offer status to "Refused"
            await _context.SaveChangesAsync();

            return Ok(offre); // Return the updated offer
        }

        // GET: api/Administrateurs
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AdministrateurDto>>> GetAdministrateurs()
        {
            var admins = await _context.Administrateurs
                .Select(a => new AdministrateurDto
                {
                    Id = a.Id,
                    Nom = a.Nom,
                    Email = a.Email
                    // (omit password in the DTO!)
                })
                .ToListAsync();

            return Ok(admins);
        }

        // GET: api/Administrateurs/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AdministrateurDto>> GetAdministrateur(Guid? id)
        {
            var adminDto = await _context.Administrateurs
                .Where(a => a.Id == id)
                .Select(a => new AdministrateurDto
                {
                    Id = a.Id,
                    Nom = a.Nom,
                    Email = a.Email
                })
                .FirstOrDefaultAsync();

            if (adminDto == null)
                return NotFound();

            return Ok(adminDto);
        }

        // POST: api/Administrateurs
        [HttpPost]
        public async Task<ActionResult<AdministrateurDto>> CreateAdministrateur(AdministrateurDto dto)
        {
            // check duplicate by name
            if (await _context.Administrateurs.AnyAsync(a => a.Nom == dto.Nom))
                return Conflict("An administrateur with this name already exists.");

            // map basic fields
            var admin = new Administrateur
            {
                Nom = dto.Nom,
                Email = dto.Email,

                // **directly assign the password** (ensure your entity has this property)
                Password = dto.Password
                // or, if your property is called MotDePasse:
                // MotDePasse = dto.Password
            };

            _context.Administrateurs.Add(admin);
            await _context.SaveChangesAsync();

            // populate the DTO’s Id and clear password for the response
            dto.Id = admin.Id;
            dto.Password = null;

            return CreatedAtAction(
                nameof(GetAdministrateur),
                new { id = admin.Id },
                dto
            );
        }

        // PUT: api/Administrateurs/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAdministrateur(Guid? id, AdministrateurDto dto)
        {
            if (id != dto.Id)
                return BadRequest();

            var admin = await _context.Administrateurs.FindAsync(id);
            if (admin == null)
                return NotFound();

            admin.Nom = dto.Nom;
            admin.Email = dto.Email;
            // if you want to allow password changes:
            // if (!string.IsNullOrEmpty(dto.Password)) admin.SetPassword(dto.Password);

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Administrateurs/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdministrateur(int id)
        {
            var admin = await _context.Administrateurs.FindAsync(id);
            if (admin == null)
                return NotFound();

            _context.Administrateurs.Remove(admin);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // POST: api/Administrateurs/Login
        [HttpPost("Login")]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                return BadRequest("Email and password are required.");

            var admin = await _context.Administrateurs
                             .FirstOrDefaultAsync(a => a.Email == Email);
            if (admin == null || !admin.S_AUTHENTIFIER(Email, Password))
                return Unauthorized("Invalid email or password.");

            return Ok(new
            {
                message = "Connexion réussie",
                email = admin.Email
            });
        }
    }
}