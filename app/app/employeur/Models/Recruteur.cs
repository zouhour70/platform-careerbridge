using app.Commun.Models;
using app.employeur.Models;
using System.ComponentModel.DataAnnotations;

namespace app.employeur.Models
{
    public class Recruteur
    {
        [Key]
        public int Id { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Password { get; set; }

        public string? Role { get; set; } = "Recruteur";

        public string? Nom { get; set; }

        public int? Matricule { get; set; }

        public string? Address { get; set; }

        public string? Secteur { get; set; }

        public int? Taille { get; set; }

        public string? NumTel { get; set; }
        public string Photo { get; set; }
        public bool? Blocked { get; set; }
        public virtual ICollection<Offre> Offres { get; set; } = new List<Offre>();
        public virtual ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
    }
}