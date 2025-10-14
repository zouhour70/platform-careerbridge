using System.ComponentModel.DataAnnotations;

namespace app.employeur.DTOs
{
    public class OffreDTO
    {
        public int IdOffre { get; set; }

        [Required(ErrorMessage = "Le titre est requis.")]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est requise.")]
        public string Description { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? Contact { get; set; }

        public int? PostesVacants { get; set; }

        public string? CompetenceRequise { get; set; } // CHANGÉ : int? → string

        public string? LanguesRequirees { get; set; }

        public string? NiveauEtude { get; set; }

        public int? IdSCat { get; set; }

        [Required]
        public int RecruteurId { get; set; }
    }
}