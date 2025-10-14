using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using app.demandeur.Models;
using app.employeur.Models;

namespace app.Commun.Models
{
    public class Offre
    {
        [Key]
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

        public string? Status { get; set; }

        // 🔗 Foreign Key vers SousCategory
        public int? IdSCat { get; set; }

        [ForeignKey("IdSCat")]
        public virtual SousCategory? SousCategory { get; set; }

        // 🔗 Foreign Key vers Recruteur
        [Required]
        public int RecruteurId { get; set; }

        [ForeignKey("RecruteurId")]
        public virtual Recruteur? Recruteur { get; set; }

        // 🔗 Relation Many-to-Many avec Candidature
        public virtual ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
    }
}