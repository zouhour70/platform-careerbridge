using app.Commun.Models;
using app.Data;
using app.employeur.DTOs;
using app.employeur.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace app.employeur.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OffresController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public OffresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Offres?recruteurId={id}
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OffreDTO>>> GetOffres([FromQuery] int? recruteurId)
        {
            var query = _context.Offres.AsQueryable();

            if (recruteurId.HasValue)
            {
                query = query.Where(o => o.RecruteurId == recruteurId.Value);
            }

            var offres = await query
                .Select(o => new OffreDTO
                {
                    IdOffre = o.IdOffre,
                    Titre = o.Titre,
                    Description = o.Description,
                    Address = o.Address,
                    Contact = o.Contact,
                    PostesVacants = o.PostesVacants,
                    CompetenceRequise = o.CompetenceRequise, // CHANGÉ
                    LanguesRequirees = o.LanguesRequirees,
                    NiveauEtude = o.NiveauEtude,
                    IdSCat = o.IdSCat,
                    RecruteurId = o.RecruteurId
                })
                .ToListAsync();

            return Ok(offres);
        }

        // GET: api/Offres/candidat (pour les candidats)
        [HttpGet("candidat")]
        public async Task<ActionResult<IEnumerable<OffreCandidatDTO>>> GetOffresForCandidat()
        {
            var offres = await _context.Offres
                .Include(o => o.SousCategory)
                .Include(o => o.Recruteur)
                .Select(o => new OffreCandidatDTO
                {
                    IdOffre = o.IdOffre,
                    Titre = o.Titre,
                    Description = o.Description,
                    Address = o.Address,
                    Contact = o.Contact,
                    PostesVacants = o.PostesVacants,
                    CompetenceRequise = o.CompetenceRequise, // CHANGÉ
                    LanguesRequirees = o.LanguesRequirees,
                    NiveauEtude = o.NiveauEtude,
                    IdSCat = o.IdSCat,
                    SousCategoryName = o.SousCategory != null ? o.SousCategory.Nom : null,
                    RecruteurId = o.RecruteurId,
                    Recruteur = new RecruteurLiteDTO
                    {
                        Nom = o.Recruteur.Nom,
                        Email = o.Recruteur.Email,
                        NumTel = o.Recruteur.NumTel,
                        Adresse = o.Recruteur.Address,
                        Photo = o.Recruteur.Photo
                    }
                })
                .ToListAsync();

            return Ok(offres);
        }

        // GET: api/Offres/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OffreDTO>> GetOffre(int id)
        {
            var offre = await _context.Offres
                .Select(o => new OffreDTO
                {
                    IdOffre = o.IdOffre,
                    Titre = o.Titre,
                    Description = o.Description,
                    Address = o.Address,
                    Contact = o.Contact,
                    PostesVacants = o.PostesVacants,
                    CompetenceRequise = o.CompetenceRequise, // CHANGÉ
                    LanguesRequirees = o.LanguesRequirees,
                    NiveauEtude = o.NiveauEtude,
                    IdSCat = o.IdSCat,
                    RecruteurId = o.RecruteurId
                })
                .FirstOrDefaultAsync(o => o.IdOffre == id);

            if (offre == null)
            {
                return NotFound();
            }

            return Ok(offre);
        }

        // POST: api/Offres
        [HttpPost]
        public async Task<ActionResult<OffreDTO>> CreateOffre(OffreDTO offreDTO)
        {
            try
            {
                if (offreDTO == null)
                {
                    return BadRequest("Les données de l'offre sont manquantes.");
                }
                if (string.IsNullOrWhiteSpace(offreDTO.Titre))
                {
                    return BadRequest("Le titre de l'offre est requis.");
                }

                if (string.IsNullOrWhiteSpace(offreDTO.Description))
                {
                    return BadRequest("La description de l'offre est requise.");
                }

                if (offreDTO.RecruteurId <= 0)
                {
                    return BadRequest("Le champ RecruteurId est requis et doit être valide.");
                }

                if (offreDTO.IdSCat.HasValue && !await _context.SousCategories.AnyAsync(sc => sc.Id == offreDTO.IdSCat.Value))
                {
                    return BadRequest("La sous-catégorie spécifiée n'existe pas.");
                }

                if (!await _context.Recruteurs.AnyAsync(r => r.Id == offreDTO.RecruteurId))
                {
                    return BadRequest("Le recruteur spécifié n'existe pas.");
                }

                var offre = new Offre
                {
                    Titre = offreDTO.Titre,
                    Description = offreDTO.Description,
                    Address = offreDTO.Address,
                    Contact = offreDTO.Contact,
                    PostesVacants = offreDTO.PostesVacants,
                    CompetenceRequise = offreDTO.CompetenceRequise, // CHANGÉ
                    LanguesRequirees = offreDTO.LanguesRequirees,
                    NiveauEtude = offreDTO.NiveauEtude,
                    IdSCat = offreDTO.IdSCat,
                    RecruteurId = offreDTO.RecruteurId
                };

                _context.Offres.Add(offre);
                await _context.SaveChangesAsync();

                offreDTO.IdOffre = offre.IdOffre;
                return CreatedAtAction(nameof(GetOffre), new { id = offre.IdOffre }, offreDTO);
            }
            catch (DbUpdateException ex)
            {
                return BadRequest($"Erreur lors de l'enregistrement dans la base de données : {ex.InnerException?.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erreur serveur : {ex.Message}");
            }
        }

        // PUT: api/Offres/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOffre(int id, OffreDTO offreDTO)
        {
            if (id != offreDTO.IdOffre)
            {
                return BadRequest();
            }

            var offre = await _context.Offres.FindAsync(id);
            if (offre == null)
            {
                return NotFound();
            }

            offre.Titre = offreDTO.Titre;
            offre.Description = offreDTO.Description;
            offre.Address = offreDTO.Address;
            offre.Contact = offreDTO.Contact;
            offre.PostesVacants = offreDTO.PostesVacants;
            offre.CompetenceRequise = offreDTO.CompetenceRequise; // CHANGÉ
            offre.LanguesRequirees = offreDTO.LanguesRequirees;
            offre.NiveauEtude = offreDTO.NiveauEtude;
            offre.IdSCat = offreDTO.IdSCat;
            offre.RecruteurId = offreDTO.RecruteurId;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Offres/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOffre(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null)
            {
                return NotFound();
            }

            _context.Offres.Remove(offre);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // DTO manquant à ajouter dans le même fichier
    public class OffreCandidatDTO
    {
        public int IdOffre { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; }
        public string Contact { get; set; }
        public int? PostesVacants { get; set; }
        public string CompetenceRequise { get; set; } // CHANGÉ
        public string LanguesRequirees { get; set; }
        public string NiveauEtude { get; set; }
        public int? IdSCat { get; set; }
        public string SousCategoryName { get; set; }
        public int RecruteurId { get; set; }
        public RecruteurLiteDTO Recruteur { get; set; }
    }

    // Ajouter RecruteurLiteDTO avec la propriété Photo
    public class RecruteurLiteDTO
    {
        public string Nom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string NumTel { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
    }
}