using System.ComponentModel.DataAnnotations;

namespace app.DTOs
{
    public class RegisterCandidatStep2DTO
    {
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
    }
}