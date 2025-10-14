using System.ComponentModel.DataAnnotations;

namespace app.employeur.DTOs
{
    public class RecruteurDTO
    {
        public int Id { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public string? Password { get; set; }

        public string? Role { get; set; }

        public string? Nom { get; set; }

        public int? Matricule { get; set; }

        public string? Address { get; set; }

        public string? Secteur { get; set; }

        public int? Taille { get; set; }

        public string? NumTel { get; set; }
        public bool Blocked { get; set; }

        public string? Photo { get; set; }
    }
}