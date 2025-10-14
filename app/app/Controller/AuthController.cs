using app.Data;
using app.demandeur.Models;
using app.DTOs;
using app.employeur.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace app.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AuthController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            Console.WriteLine("AuthController initialisé");
        }

        // POST: api/Auth/register/candidat/step1
        [HttpPost("register/candidat/step1")]
        public async Task<IActionResult> RegisterCandidatStep1([FromBody] RegisterCandidatStep1DTO request)
        {
            try
            {
                Console.WriteLine("=== ÉTAPE 1 CANDIDAT ===");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    Console.WriteLine($"Erreurs validation: {string.Join(", ", errors)}");
                    return BadRequest(new { message = "Données invalides", errors });
                }

                // Validation des champs obligatoires
                if (string.IsNullOrEmpty(request.Nom) || string.IsNullOrEmpty(request.Prenom) ||
                    string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                {
                    return BadRequest(new { message = "Tous les champs obligatoires doivent être remplis" });
                }

                // Vérification email
                if (await _context.Candidats.AnyAsync(c => c.Email == request.Email))
                {
                    return BadRequest(new { message = "Cet email est déjà utilisé par un candidat." });
                }

                Console.WriteLine("✅ Étape 1 validée");
                return Ok(new
                {
                    message = "Étape 1 validée avec succès.",
                    email = request.Email
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur étape 1: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Erreur serveur lors de l'étape 1",
                    error = ex.Message
                });
            }
        }

        // POST: api/Auth/register/candidat/step2
        [HttpPost("register/candidat/step2")]
        public async Task<IActionResult> RegisterCandidatStep2([FromBody] RegisterCandidatStep2DTO request)
        {
            try
            {
                Console.WriteLine("=== ÉTAPE 2 CANDIDAT ===");

                if (request == null)
                {
                    return BadRequest(new { message = "Aucune donnée reçue" });
                }

                // Validation basique sans Required strict pour permettre les étapes partielles
                if (string.IsNullOrEmpty(request.Etablissement) || string.IsNullOrEmpty(request.Filiere) ||
                    string.IsNullOrEmpty(request.NiveauEducation) || request.AnneeEtude == 0)
                {
                    return BadRequest(new { message = "Les champs académiques obligatoires doivent être remplis" });
                }

                Console.WriteLine("✅ Étape 2 validée");
                return Ok(new
                {
                    message = "Étape 2 validée avec succès."
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur étape 2: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Erreur serveur lors de l'étape 2",
                    error = ex.Message
                });
            }
        }

        // POST: api/Auth/register/candidat/step3
        [HttpPost("register/candidat/step3")]
        public async Task<IActionResult> RegisterCandidatStep3([FromBody] RegisterCandidatStep3DTO request)
        {
            try
            {
                Console.WriteLine("=== ÉTAPE 3 CANDIDAT ===");

                if (request == null)
                {
                    return BadRequest(new { message = "Aucune donnée reçue" });
                }

                if (string.IsNullOrEmpty(request.TypeStage))
                {
                    return BadRequest(new { message = "Le type de stage est obligatoire" });
                }

                Console.WriteLine("✅ Étape 3 validée");
                return Ok(new
                {
                    message = "Étape 3 validée avec succès.",
                    typeStage = request.TypeStage
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur étape 3: {ex.Message}");
                return StatusCode(500, new
                {
                    message = "Erreur serveur lors de l'étape 3",
                    error = ex.Message
                });
            }
        }

        // POST: api/Auth/register/candidat/final
        [HttpPost("register/candidat/final")]
        public async Task<IActionResult> RegisterCandidatFinal([FromBody] RegisterCandidatDTO request)
        {
            try
            {
                Console.WriteLine("=== INSCRIPTION FINALE CANDIDAT ===");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    Console.WriteLine($"Erreurs validation: {string.Join(", ", errors)}");
                    return BadRequest(new { message = "Données invalides", errors });
                }

                // Validation des champs obligatoires
                var requiredFields = new[]
                {
                    new { Field = request.Nom, Name = "Nom" },
                    new { Field = request.Prenom, Name = "Prénom" },
                    new { Field = request.Email, Name = "Email" },
                    new { Field = request.Password, Name = "Mot de passe" },
                    new { Field = request.Etablissement, Name = "Établissement" },
                    new { Field = request.Filiere, Name = "Filière" },
                    new { Field = request.NiveauEducation, Name = "Niveau d'éducation" },
                    new { Field = request.TypeStage, Name = "Type de stage" }
                };

                var missingFields = requiredFields.Where(f => string.IsNullOrEmpty(f.Field)).Select(f => f.Name);
                if (missingFields.Any())
                {
                    return BadRequest(new
                    {
                        message = "Champs obligatoires manquants",
                        missingFields = missingFields.ToList()
                    });
                }

                if (request.AnneeEtude < 1 || request.AnneeEtude > 10)
                {
                    return BadRequest(new { message = "L'année d'étude doit être entre 1 et 10" });
                }

                // Vérification email
                if (await _context.Candidats.AnyAsync(c => c.Email == request.Email))
                {
                    return BadRequest(new { message = "Cet email est déjà utilisé par un candidat." });
                }

                // CORRECTION : PLUS DE JSON - TOUT EN STRING DIRECT
                var candidat = new Candidat
                {
                    // Étape 1 - Informations personnelles
                    Nom = request.Nom.Trim(),
                    Prenom = request.Prenom.Trim(),
                    Email = request.Email.Trim().ToLower(),
                    Password = request.Password,
                    Ville = string.IsNullOrEmpty(request.Ville) ? null : request.Ville.Trim(),
                    DateNaissance = request.DateNaissance,

                    // Étape 2 - Informations académiques
                    Etablissement = request.Etablissement.Trim(),
                    Filiere = request.Filiere.Trim(),
                    NiveauEducation = request.NiveauEducation.Trim(),
                    AnneeEtude = request.AnneeEtude,
                    DiplomePrepare = string.IsNullOrEmpty(request.DiplomePrepare) ? null : request.DiplomePrepare.Trim(),

                    // CORRECTION : STRING DIRECT - PLUS DE LISTES
                    Competences = string.IsNullOrEmpty(request.Competences) ? null : request.Competences.Trim(),
                    ProjetsAcademiques = string.IsNullOrEmpty(request.ProjetsAcademiques) ? null : request.ProjetsAcademiques.Trim(),
                    Langues = string.IsNullOrEmpty(request.Langues) ? null : request.Langues.Trim(),

                    NoteMoyenne = request.NoteMoyenne,

                    // Étape 3 - Stage souhaité
                    TypeStage = request.TypeStage.Trim(),
                    DomaineStage = string.IsNullOrEmpty(request.DomaineStage) ? null : request.DomaineStage.Trim(),
                    LieuStage = string.IsNullOrEmpty(request.LieuStage) ? null : request.LieuStage.Trim(),
                    DureeStage = string.IsNullOrEmpty(request.DureeStage) ? null : request.DureeStage.Trim(),
                    DateDebutSouhaite = request.DateDebutSouhaite,
                    ObjectifsStage = string.IsNullOrEmpty(request.ObjectifsStage) ? null : request.ObjectifsStage.Trim(),

                    // Propriétés de gestion
                    Role = "Candidat",
                    Statut = "Actif",
                    DateInscription = DateTime.UtcNow,
                    Blocked = false
                };

                Console.WriteLine("Création du candidat en base de données...");
                _context.Candidats.Add(candidat);
                await _context.SaveChangesAsync();

                Console.WriteLine($"✅ Candidat créé avec ID: {candidat.Id}");
                return Ok(new
                {
                    message = "Candidat inscrit avec succès",
                    candidatId = candidat.Id,
                    nomComplet = $"{candidat.Prenom} {candidat.Nom}",
                    email = candidat.Email,
                    dateInscription = candidat.DateInscription
                });
            }
            catch (DbUpdateException dbEx)
            {
                Console.WriteLine($"❌ Erreur base de données: {dbEx.Message}");
                Console.WriteLine($"Inner Exception: {dbEx.InnerException?.Message}");
                return StatusCode(500, new
                {
                    message = "Erreur lors de la sauvegarde en base de données",
                    error = dbEx.InnerException?.Message ?? dbEx.Message
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur inattendue: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return StatusCode(500, new
                {
                    message = "Une erreur est survenue lors de l'inscription",
                    error = ex.Message
                });
            }
        }

        // POST: api/Auth/register/recruteur
        [HttpPost("register/recruteur")]
        public async Task<IActionResult> RegisterRecruteur([FromForm] RegisterRecruteurDTO request)
        {
            try
            {
                Console.WriteLine("Méthode RegisterRecruteur exécutée - Version avec Request.Form.Files");
                Console.WriteLine($"Données reçues - Email: {request.Email}");
                Console.WriteLine($"Données reçues - Password: {request.Password}");

                var photo = Request.Form.Files["photo"];
                Console.WriteLine($"Fichier photo reçu: {(photo != null ? photo.FileName : "Aucun fichier")}");

                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    Console.WriteLine("Erreurs de validation: " + string.Join(", ", errors));
                    return BadRequest(new { message = "Données invalides", errors });
                }

                Console.WriteLine("Vérification de l'email...");
                if (await _context.Recruteurs.AnyAsync(r => r.Email == request.Email))
                {
                    Console.WriteLine("Email déjà utilisé");
                    return BadRequest(new { message = "Cet email est déjà utilisé par un recruteur." });
                }

                Console.WriteLine("Validation des champs obligatoires...");
                if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                {
                    Console.WriteLine("Email ou mot de passe manquant");
                    return BadRequest(new { message = "L'email et le mot de passe sont requis." });
                }

                Console.WriteLine("Gestion de l'upload de la photo...");
                string photoPath = "default.jpg";
                if (photo != null && photo.Length > 0)
                {
                    string basePath = string.IsNullOrEmpty(_environment.WebRootPath)
                        ? Path.Combine(Directory.GetCurrentDirectory(), "uploads")
                        : Path.Combine(_environment.WebRootPath, "uploads");
                    Console.WriteLine($"Chemin de base: {basePath}");

                    if (!Directory.Exists(basePath))
                    {
                        Console.WriteLine("Création du dossier uploads...");
                        Directory.CreateDirectory(basePath);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);
                    var filePath = Path.Combine(basePath, fileName);
                    Console.WriteLine($"Chemin du fichier: {filePath}");

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        Console.WriteLine("Enregistrement du fichier...");
                        await photo.CopyToAsync(stream);
                    }

                    photoPath = basePath.Contains("wwwroot")
                        ? $"/uploads/{fileName}"
                        : $"/{Path.Combine("uploads", fileName).Replace("\\", "/")}";
                    Console.WriteLine($"Chemin de la photo sauvegardée: {photoPath}");
                }

                Console.WriteLine("Création de l'objet Recruteur...");
                var recruteur = new Recruteur
                {
                    Email = request.Email,
                    Password = request.Password,
                    Role = "Recruteur",
                    Nom = request.Nom,
                    Matricule = int.TryParse(request.Matricule, out int matricule) ? matricule : (int?)null,
                    Address = request.Address,
                    Secteur = request.Secteur,
                    Taille = int.TryParse(request.Taille, out int taille) ? taille : (int?)null,
                    NumTel = request.NumTel,
                    Photo = photoPath
                };

                Console.WriteLine("Ajout du recruteur à la base de données...");
                _context.Recruteurs.Add(recruteur);
                Console.WriteLine("Sauvegarde des changements...");
                await _context.SaveChangesAsync();

                Console.WriteLine("Inscription réussie");
                return Ok(new { message = "Recruteur inscrit avec succès", recruteurId = recruteur.Id });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur dans RegisterRecruteur: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return StatusCode(500, new { message = "Une erreur est survenue lors de l'inscription.", error = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        // POST: api/Auth/login
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseDTO>> Login([FromBody] LoginDTO loginDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var recruteur = await _context.Recruteurs
                .FirstOrDefaultAsync(r => r.Email == loginDTO.Email);

            if (recruteur != null)
            {
                if (recruteur.Password == loginDTO.Password)
                {
                    return Ok(new LoginResponseDTO
                    {
                        Id = recruteur.Id,
                        Nom = recruteur.Nom ?? "Recruteur",
                        Role = recruteur.Role,
                        Email = recruteur.Email
                    });
                }
                else
                {
                    return Unauthorized(new { message = "Email ou mot de passe incorrect." });
                }
            }

            var candidat = await _context.Candidats
                .FirstOrDefaultAsync(c => c.Email == loginDTO.Email);

            if (candidat != null)
            {
                if (candidat.Password == loginDTO.Password)
                {
                    return Ok(new LoginResponseDTO
                    {
                        Id = candidat.Id,
                        Nom = $"{candidat.Prenom} {candidat.Nom}",
                        Role = candidat.Role,
                        Email = candidat.Email
                    });
                }
                else
                {
                    return Unauthorized(new { message = "Email ou mot de passe incorrect." });
                }
            }

            return NotFound(new { message = "Utilisateur non trouvé." });
        }
    }
    // DTO pour le recruteur
    public class RegisterRecruteurDTO
    {
        [Required(ErrorMessage = "L'email est requis")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis")]
        public string Password { get; set; } = string.Empty;

        public string? Nom { get; set; }
        public string? Matricule { get; set; }
        public string? Address { get; set; }
        public string? Secteur { get; set; }
        public string? Taille { get; set; }
        public string? NumTel { get; set; }
    }

    public class LoginDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseDTO
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}