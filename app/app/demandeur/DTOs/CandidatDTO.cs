using System;
using System.ComponentModel.DataAnnotations;

namespace app.demandeur.DTOs
{
    public class CandidatDTO
    {
        public int Id { get; set; }

        // Étape 1 - Informations personnelles
        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string Ville { get; set; } = string.Empty;

        public DateTime DateNaissance { get; set; }

        // Étape 2 - Informations académiques
        [Required]
        public string Etablissement { get; set; } = string.Empty;

        [Required]
        public string Filiere { get; set; } = string.Empty;

        [Required]
        public string NiveauEducation { get; set; } = string.Empty;

        [Required]
        public int AnneeEtude { get; set; }

        public string DiplomePrepare { get; set; } = string.Empty;

        // CORRECTION : TOUT EN STRING
        public string Competences { get; set; } = string.Empty;
        public string ProjetsAcademiques { get; set; } = string.Empty;
        public string Langues { get; set; } = string.Empty;

        public double? NoteMoyenne { get; set; }

        // Étape 3 - Stage souhaité
        [Required]
        public string TypeStage { get; set; } = string.Empty;

        public string DomaineStage { get; set; } = string.Empty;
        public string LieuStage { get; set; } = string.Empty;
        public string DureeStage { get; set; } = string.Empty;

        public DateTime? DateDebutSouhaite { get; set; }

        public string ObjectifsStage { get; set; } = string.Empty;

        // Propriétés de gestion
        public string Role { get; set; } = "Candidat";
        public string Statut { get; set; } = "Actif";
        public DateTime DateInscription { get; set; } = DateTime.UtcNow;
    }
}