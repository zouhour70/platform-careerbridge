using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using app.Data;
using app.employeur.Models;
using app.employeur.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace app.employeur.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidaturesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CandidaturesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Candidatures
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CandidatureDTO>>> GetCandidatures()
        {
            var candidatures = await _context.Candidatures
                .Include(c => c.Offre)
                .Select(c => new CandidatureDTO
                {
                    OffreId = c.OffreId,
                    CandidatId = c.CandidatId,
                    Statut = c.Statut,
                    RecruteurId = c.Offre.RecruteurId
                })
                .ToListAsync();

            return Ok(candidatures);
        }

        // GET: api/Candidatures/5/candidatId
        [HttpGet("{offreId}/{candidatId}")]
        public async Task<ActionResult<CandidatureDTO>> GetCandidature(int offreId, int candidatId)
        {
            var candidature = await _context.Candidatures
                .Include(c => c.Offre)
                .Select(c => new CandidatureDTO
                {
                    OffreId = c.OffreId,
                    CandidatId = c.CandidatId,
                    Statut = c.Statut,
                    RecruteurId = c.Offre.RecruteurId
                })
                .FirstOrDefaultAsync(c => c.OffreId == offreId && c.CandidatId == candidatId);

            if (candidature == null)
            {
                return NotFound();
            }

            return Ok(candidature);
        }

        // GET: api/Candidatures/recruteur/{recruteurId}
        [HttpGet("recruteur/{recruteurId}")]
        public async Task<ActionResult<IEnumerable<CandidatureDetailsDTO>>> GetCandidaturesForRecruteur(int recruteurId)
        {
            var candidatures = await _context.Candidatures
                .Include(c => c.Offre)
                    .ThenInclude(o => o.SousCategory)
                .Include(c => c.Offre.Recruteur)
                .Include(c => c.Candidat)
                .Where(c => c.Offre.RecruteurId == recruteurId)
                .Select(c => new CandidatureDetailsDTO
                {
                    OffreId = c.OffreId,
                    SousCategoryNom = c.Offre.SousCategory != null ? c.Offre.SousCategory.Nom : "Non spécifiée",
                    Titre = c.Offre.Titre ?? "Non spécifié",
                    Description = c.Offre.Description ?? "Non spécifiée",
                    Address = c.Offre.Address ?? "Non spécifiée",
                    CandidatId = c.CandidatId,
                    Candidat = new CandidatDTO
                    {
                        Id = c.Candidat.Id,
                        Nom = c.Candidat.Nom,
                        Prenom = c.Candidat.Prenom,
                        Email = c.Candidat.Email,
                        Ville = c.Candidat.Ville,
                        DateNaissance = c.Candidat.DateNaissance,

                        // Nouvelles propriétés académiques
                        Etablissement = c.Candidat.Etablissement,
                        Filiere = c.Candidat.Filiere,
                        NiveauEducation = c.Candidat.NiveauEducation,
                        AnneeEtude = c.Candidat.AnneeEtude,
                        DiplomePrepare = c.Candidat.DiplomePrepare,
                        Competences = c.Candidat.Competences,
                        ProjetsAcademiques = c.Candidat.ProjetsAcademiques,
                        Langues = c.Candidat.Langues,
                        NoteMoyenne = c.Candidat.NoteMoyenne,

                        // Nouvelles propriétés stage
                        TypeStage = c.Candidat.TypeStage,
                        DomaineStage = c.Candidat.DomaineStage,
                        LieuStage = c.Candidat.LieuStage,
                        DureeStage = c.Candidat.DureeStage,
                        DateDebutSouhaite = c.Candidat.DateDebutSouhaite,
                        ObjectifsStage = c.Candidat.ObjectifsStage
                    },
                    Statut = c.Statut,
                    RecruteurId = c.Offre.RecruteurId,
                    Recruteur = c.Offre.Recruteur != null ? new RecruteurLiteDTO
                    {
                        Nom = c.Offre.Recruteur.Nom ?? "Non spécifié",
                        Email = c.Offre.Recruteur.Email ?? "Non spécifié",
                        NumTel = c.Offre.Recruteur.NumTel ?? "Non spécifié",
                        Adresse = c.Offre.Recruteur.Address ?? "Non spécifiée"
                    } : new RecruteurLiteDTO
                    {
                        Nom = "Non spécifié",
                        Email = "Non spécifié",
                        NumTel = "Non spécifié",
                        Adresse = "Non spécifié"
                    }
                })
                .ToListAsync();

            return Ok(candidatures);
        }

        // GET: api/Candidatures/candidat/{candidatId}
        [HttpGet("candidat/{candidatId}")]
        public async Task<ActionResult<IEnumerable<CandidatureDetailsDTO>>> GetCandidaturesForCandidat(int candidatId)
        {
            var candidatures = await _context.Candidatures
                .Include(c => c.Offre)
                    .ThenInclude(o => o.SousCategory)
                .Include(c => c.Offre.Recruteur)
                .Include(c => c.Candidat)
                .Where(c => c.CandidatId == candidatId)
                .Select(c => new CandidatureDetailsDTO
                {
                    OffreId = c.OffreId,
                    SousCategoryNom = c.Offre.SousCategory != null ? c.Offre.SousCategory.Nom : "Non spécifiée",
                    Titre = c.Offre.Titre ?? "Non spécifié",
                    Description = c.Offre.Description ?? "Non spécifiée",
                    Address = c.Offre.Address ?? "Non spécifiée",
                    CandidatId = c.CandidatId,
                    Candidat = new CandidatDTO
                    {
                        Id = c.Candidat.Id,
                        Nom = c.Candidat.Nom,
                        Prenom = c.Candidat.Prenom,
                        Email = c.Candidat.Email,
                        Ville = c.Candidat.Ville,
                        DateNaissance = c.Candidat.DateNaissance,

                        // Nouvelles propriétés académiques
                        Etablissement = c.Candidat.Etablissement,
                        Filiere = c.Candidat.Filiere,
                        NiveauEducation = c.Candidat.NiveauEducation,
                        AnneeEtude = c.Candidat.AnneeEtude,
                        DiplomePrepare = c.Candidat.DiplomePrepare,
                        Competences = c.Candidat.Competences,
                        ProjetsAcademiques = c.Candidat.ProjetsAcademiques,
                        Langues = c.Candidat.Langues,
                        NoteMoyenne = c.Candidat.NoteMoyenne,

                        // Nouvelles propriétés stage
                        TypeStage = c.Candidat.TypeStage,
                        DomaineStage = c.Candidat.DomaineStage,
                        LieuStage = c.Candidat.LieuStage,
                        DureeStage = c.Candidat.DureeStage,
                        DateDebutSouhaite = c.Candidat.DateDebutSouhaite,
                        ObjectifsStage = c.Candidat.ObjectifsStage
                    },
                    Statut = c.Statut,
                    RecruteurId = c.Offre.RecruteurId,
                    Recruteur = c.Offre.Recruteur != null ? new RecruteurLiteDTO
                    {
                        Nom = c.Offre.Recruteur.Nom ?? "Non spécifié",
                        Email = c.Offre.Recruteur.Email ?? "Non spécifié",
                        NumTel = c.Offre.Recruteur.NumTel ?? "Non spécifié",
                        Adresse = c.Offre.Recruteur.Address ?? "Non spécifiée"
                    } : new RecruteurLiteDTO
                    {
                        Nom = "Non spécifié",
                        Email = "Non spécifié",
                        NumTel = "Non spécifié",
                        Adresse = "Non spécifié"
                    }
                })
                .ToListAsync();

            return Ok(candidatures);
        }

        // POST: api/Candidatures
        [HttpPost]
        public async Task<ActionResult<CandidatureDTO>> CreateCandidature(CandidatureDTO candidatureDTO)
        {
            var candidature = new Candidature
            {
                OffreId = candidatureDTO.OffreId,
                CandidatId = candidatureDTO.CandidatId,
                Statut = candidatureDTO.Statut
            };

            _context.Candidatures.Add(candidature);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCandidature), new { offreId = candidature.OffreId, candidatId = candidature.CandidatId }, candidatureDTO);
        }

        // PUT: api/Candidatures/5/candidatId
        [HttpPut("{offreId}/{candidatId}")]
        public async Task<IActionResult> UpdateCandidature(int offreId, int candidatId, [FromBody] UpdateCandidatureStatusDTO updateCandidatureStatusDTO)
        {
            if (offreId != updateCandidatureStatusDTO.OffreId || candidatId != updateCandidatureStatusDTO.CandidatId)
            {
                return BadRequest("Les identifiants fournis ne correspondent pas.");
            }

            var validStatuts = new List<string> { "En attente", "Accepté", "Refusé" };
            if (!validStatuts.Contains(updateCandidatureStatusDTO.Statut))
            {
                return BadRequest("Le statut doit être 'En attente', 'Accepté' ou 'Refusé'.");
            }

            var candidature = await _context.Candidatures
                .FirstOrDefaultAsync(c => c.OffreId == offreId && c.CandidatId == candidatId);

            if (candidature == null)
            {
                return NotFound("Candidature non trouvée.");
            }

            candidature.Statut = updateCandidatureStatusDTO.Statut;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Candidatures/5/candidatId
        [HttpDelete("{offreId}/{candidatId}")]
        public async Task<IActionResult> DeleteCandidature(int offreId, int candidatId)
        {
            var candidature = await _context.Candidatures
                .FirstOrDefaultAsync(c => c.OffreId == offreId && c.CandidatId == candidatId);
            if (candidature == null)
            {
                return NotFound();
            }

            _context.Candidatures.Remove(candidature);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // DTOs manquants à ajouter dans le même fichier
    public class CandidatureDTO
    {
        public int OffreId { get; set; }
        public int CandidatId { get; set; }
        public string Statut { get; set; } = "En attente";
        public int RecruteurId { get; set; }
    }

    public class CandidatureDetailsDTO
    {
        public int OffreId { get; set; }
        public string SousCategoryNom { get; set; }
        public string Titre { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public int CandidatId { get; set; }
        public CandidatDTO Candidat { get; set; }
        public string Statut { get; set; }
        public int RecruteurId { get; set; }
        public RecruteurLiteDTO Recruteur { get; set; }
    }

    public class UpdateCandidatureStatusDTO
    {
        public int OffreId { get; set; }
        public int CandidatId { get; set; }
        public string Statut { get; set; }
    }

   
}