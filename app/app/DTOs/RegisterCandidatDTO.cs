using System;
using System.ComponentModel.DataAnnotations;

namespace app.DTOs
{
    public class RegisterCandidatDTO
    {
        // Étape 1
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

        [DataType(DataType.Date)]
        public DateTime DateNaissance { get; set; }

        // Étape 2
        [Required]
        public string Etablissement { get; set; } = string.Empty;

        [Required]
        public string Filiere { get; set; } = string.Empty;

        [Required]
        public string NiveauEducation { get; set; } = string.Empty;

        [Required]
        [Range(1, 10)]
        public int AnneeEtude { get; set; }

        public string DiplomePrepare { get; set; } = string.Empty;

        // CORRECTION : TOUT EN STRING
        public string Competences { get; set; } = string.Empty;
        public string ProjetsAcademiques { get; set; } = string.Empty;
        public string Langues { get; set; } = string.Empty;

        public double? NoteMoyenne { get; set; }

        // Étape 3
        [Required]
        public string TypeStage { get; set; } = string.Empty;

        public string DomaineStage { get; set; } = string.Empty;
        public string LieuStage { get; set; } = string.Empty;
        public string DureeStage { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? DateDebutSouhaite { get; set; }

        public string ObjectifsStage { get; set; } = string.Empty;
    }
}