using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using app.Data;
using app.demandeur.Models;
using app.demandeur.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace app.demandeur.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidatsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CandidatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Candidats
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CandidatDTO>>> GetCandidats()
        {
            try
            {
                var candidats = await _context.Candidats
                    .OrderByDescending(c => c.DateInscription)
                    .Select(c => new CandidatDTO
                    {
                        Id = c.Id,
                        Nom = c.Nom,
                        Prenom = c.Prenom,
                        Email = c.Email,
                        Ville = c.Ville,
                        DateNaissance = c.DateNaissance,
                        Etablissement = c.Etablissement,
                        Filiere = c.Filiere,
                        NiveauEducation = c.NiveauEducation,
                        AnneeEtude = c.AnneeEtude,
                        DiplomePrepare = c.DiplomePrepare,
                        Competences = c.Competences, // STRING DIRECT
                        ProjetsAcademiques = c.ProjetsAcademiques, // STRING DIRECT
                        Langues = c.Langues, // STRING DIRECT
                        NoteMoyenne = c.NoteMoyenne,
                        TypeStage = c.TypeStage,
                        DomaineStage = c.DomaineStage,
                        LieuStage = c.LieuStage,
                        DureeStage = c.DureeStage,
                        DateDebutSouhaite = c.DateDebutSouhaite,
                        ObjectifsStage = c.ObjectifsStage,
                        Role = c.Role,
                        Statut = c.Statut,
                        DateInscription = c.DateInscription
                    })
                    .ToListAsync();

                return Ok(new
                {
                    count = candidats.Count,
                    candidats = candidats
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Erreur lors de la récupération des candidats",
                    error = ex.Message
                });
            }
        }

        // GET: api/Candidats/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CandidatDetailDTO>> GetCandidat(int id)
        {
            try
            {
                var candidatData = await _context.Candidats
                    .Include(c => c.Candidatures)
                    .Where(c => c.Id == id)
                    .FirstOrDefaultAsync();

                if (candidatData == null)
                {
                    return NotFound(new { message = "Candidat non trouvé." });
                }

                // CORRECTION : PLUS DE DÉSÉRIALISATION JSON - STRING DIRECT
                var candidatDetail = new CandidatDetailDTO
                {
                    Id = candidatData.Id,
                    Nom = candidatData.Nom,
                    Prenom = candidatData.Prenom,
                    Email = candidatData.Email,
                    Ville = candidatData.Ville ?? string.Empty,
                    DateNaissance = candidatData.DateNaissance,
                    Etablissement = candidatData.Etablissement ?? string.Empty,
                    Filiere = candidatData.Filiere ?? string.Empty,
                    NiveauEducation = candidatData.NiveauEducation ?? string.Empty,
                    AnneeEtude = candidatData.AnneeEtude,
                    DiplomePrepare = candidatData.DiplomePrepare ?? string.Empty,
                    // CORRECTION : STRING DIRECT - PLUS DE LISTES
                    Competences = candidatData.Competences ?? string.Empty,
                    ProjetsAcademiques = candidatData.ProjetsAcademiques ?? string.Empty,
                    Langues = candidatData.Langues ?? string.Empty,
                    NoteMoyenne = candidatData.NoteMoyenne,
                    TypeStage = candidatData.TypeStage ?? string.Empty,
                    DomaineStage = candidatData.DomaineStage ?? string.Empty,
                    LieuStage = candidatData.LieuStage ?? string.Empty,
                    DureeStage = candidatData.DureeStage ?? string.Empty,
                    DateDebutSouhaite = candidatData.DateDebutSouhaite,
                    ObjectifsStage = candidatData.ObjectifsStage ?? string.Empty,
                    Role = candidatData.Role ?? string.Empty,
                    Statut = candidatData.Statut ?? string.Empty,
                    DateInscription = candidatData.DateInscription,
                    CandidaturesCount = candidatData.Candidatures?.Count ?? 0
                };

                return Ok(candidatDetail);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Erreur lors de la récupération du candidat",
                    error = ex.Message
                });
            }
        }

        // POST: api/Candidats
        [HttpPost]
        public async Task<ActionResult<CandidatDTO>> CreateCandidat([FromBody] CandidatDTO candidatDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (await _context.Candidats.AnyAsync(c => c.Email == candidatDTO.Email))
                {
                    return BadRequest(new { message = "Cet email est déjà utilisé." });
                }

                var candidat = new Candidat
                {
                    Nom = candidatDTO.Nom,
                    Prenom = candidatDTO.Prenom,
                    Email = candidatDTO.Email,
                    Password = candidatDTO.Password,
                    Ville = candidatDTO.Ville,
                    DateNaissance = candidatDTO.DateNaissance,
                    Etablissement = candidatDTO.Etablissement,
                    Filiere = candidatDTO.Filiere,
                    NiveauEducation = candidatDTO.NiveauEducation,
                    AnneeEtude = candidatDTO.AnneeEtude,
                    DiplomePrepare = candidatDTO.DiplomePrepare,
                    Competences = candidatDTO.Competences, // STRING DIRECT
                    ProjetsAcademiques = candidatDTO.ProjetsAcademiques, // STRING DIRECT
                    Langues = candidatDTO.Langues, // STRING DIRECT
                    NoteMoyenne = candidatDTO.NoteMoyenne,
                    TypeStage = candidatDTO.TypeStage,
                    DomaineStage = candidatDTO.DomaineStage,
                    LieuStage = candidatDTO.LieuStage,
                    DureeStage = candidatDTO.DureeStage,
                    DateDebutSouhaite = candidatDTO.DateDebutSouhaite,
                    ObjectifsStage = candidatDTO.ObjectifsStage,
                    Role = candidatDTO.Role ?? "Candidat",
                    Statut = candidatDTO.Statut ?? "Actif",
                    DateInscription = candidatDTO.DateInscription
                };

                _context.Candidats.Add(candidat);
                await _context.SaveChangesAsync();

                candidatDTO.Id = candidat.Id;
                return CreatedAtAction(nameof(GetCandidat), new { id = candidat.Id }, candidatDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Erreur lors de la création du candidat",
                    error = ex.Message
                });
            }
        }

        // PUT: api/Candidats/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCandidat(int id, [FromBody] CandidatDTO candidatDTO)
        {
            try
            {
                if (id != candidatDTO.Id)
                {
                    return BadRequest(new { message = "L'ID du candidat ne correspond pas." });
                }

                var candidat = await _context.Candidats.FindAsync(id);
                if (candidat == null)
                {
                    return NotFound(new { message = "Candidat non trouvé." });
                }

                // Vérifier si l'email est utilisé par un autre candidat
                if (await _context.Candidats.AnyAsync(c => c.Email == candidatDTO.Email && c.Id != id))
                {
                    return BadRequest(new { message = "Cet email est déjà utilisé par un autre candidat." });
                }

                // Mise à jour des propriétés
                candidat.Nom = candidatDTO.Nom;
                candidat.Prenom = candidatDTO.Prenom;
                candidat.Email = candidatDTO.Email;
                candidat.Password = candidatDTO.Password;
                candidat.Ville = candidatDTO.Ville;
                candidat.DateNaissance = candidatDTO.DateNaissance;
                candidat.Etablissement = candidatDTO.Etablissement;
                candidat.Filiere = candidatDTO.Filiere;
                candidat.NiveauEducation = candidatDTO.NiveauEducation;
                candidat.AnneeEtude = candidatDTO.AnneeEtude;
                candidat.DiplomePrepare = candidatDTO.DiplomePrepare;
                candidat.Competences = candidatDTO.Competences; // STRING DIRECT
                candidat.ProjetsAcademiques = candidatDTO.ProjetsAcademiques; // STRING DIRECT
                candidat.Langues = candidatDTO.Langues; // STRING DIRECT
                candidat.NoteMoyenne = candidatDTO.NoteMoyenne;
                candidat.TypeStage = candidatDTO.TypeStage;
                candidat.DomaineStage = candidatDTO.DomaineStage;
                candidat.LieuStage = candidatDTO.LieuStage;
                candidat.DureeStage = candidatDTO.DureeStage;
                candidat.DateDebutSouhaite = candidatDTO.DateDebutSouhaite;
                candidat.ObjectifsStage = candidatDTO.ObjectifsStage;
                candidat.Statut = candidatDTO.Statut ?? candidat.Statut;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CandidatExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Erreur lors de la mise à jour du candidat",
                    error = ex.Message
                });
            }
        }

        // DELETE: api/Candidats/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCandidat(int id)
        {
            try
            {
                var candidat = await _context.Candidats.FindAsync(id);
                if (candidat == null)
                {
                    return NotFound(new { message = "Candidat non trouvé." });
                }

                _context.Candidats.Remove(candidat);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Candidat supprimé avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Erreur lors de la suppression du candidat",
                    error = ex.Message
                });
            }
        }

        // PUT: api/Candidats/Block/5
        [HttpPut("Block/{id}")]
        public async Task<IActionResult> BlockCandidat(int id)
        {
            try
            {
                var candidat = await _context.Candidats.FindAsync(id);
                if (candidat == null)
                {
                    return NotFound(new { message = "Candidat non trouvé." });
                }

                candidat.Statut = "Bloqué";
                candidat.Blocked = true;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Candidat bloqué avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Erreur lors du blocage du candidat",
                    error = ex.Message
                });
            }
        }

        // PUT: api/Candidats/Unblock/5
        [HttpPut("Unblock/{id}")]
        public async Task<IActionResult> UnblockCandidat(int id)
        {
            try
            {
                var candidat = await _context.Candidats.FindAsync(id);
                if (candidat == null)
                {
                    return NotFound(new { message = "Candidat non trouvé." });
                }

                candidat.Statut = "Actif";
                candidat.Blocked = false;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Candidat débloqué avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Erreur lors du déblocage du candidat",
                    error = ex.Message
                });
            }
        }

        // GET: api/Candidats/Stats
        [HttpGet("Stats")]
        public async Task<ActionResult<object>> GetStats()
        {
            try
            {
                var totalCandidats = await _context.Candidats.CountAsync();
                var candidatsActifs = await _context.Candidats.CountAsync(c => c.Statut == "Actif");
                var candidatsBloques = await _context.Candidats.CountAsync(c => c.Statut == "Bloqué");
                var inscriptionsMois = await _context.Candidats
                    .Where(c => c.DateInscription >= DateTime.UtcNow.AddMonths(-1))
                    .CountAsync();

                return Ok(new
                {
                    totalCandidats,
                    candidatsActifs,
                    candidatsBloques,
                    inscriptionsMois
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Erreur lors de la récupération des statistiques",
                    error = ex.Message
                });
            }
        }

        private bool CandidatExists(int id)
        {
            return _context.Candidats.Any(e => e.Id == id);
        }
    }

    // DTO pour les détails du candidat - CORRIGÉ EN STRING
    public class CandidatDetailDTO
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Ville { get; set; } = string.Empty;
        public DateTime DateNaissance { get; set; }
        public string Etablissement { get; set; } = string.Empty;
        public string Filiere { get; set; } = string.Empty;
        public string NiveauEducation { get; set; } = string.Empty;
        public int AnneeEtude { get; set; }
        public string DiplomePrepare { get; set; } = string.Empty;

        // CORRECTION : TOUT EN STRING
        public string Competences { get; set; } = string.Empty;
        public string ProjetsAcademiques { get; set; } = string.Empty;
        public string Langues { get; set; } = string.Empty;

        public double? NoteMoyenne { get; set; }
        public string TypeStage { get; set; } = string.Empty;
        public string DomaineStage { get; set; } = string.Empty;
        public string LieuStage { get; set; } = string.Empty;
        public string DureeStage { get; set; } = string.Empty;
        public DateTime? DateDebutSouhaite { get; set; }
        public string ObjectifsStage { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Statut { get; set; } = string.Empty;
        public DateTime DateInscription { get; set; }
        public int CandidaturesCount { get; set; }
    }
}