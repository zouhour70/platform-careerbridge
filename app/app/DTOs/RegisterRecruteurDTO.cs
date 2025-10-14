using System.ComponentModel.DataAnnotations;

namespace app.DTOs
{
    public class RegisterRecruteurDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Nom { get; set; }

        public int? Matricule { get; set; }

        public string Address { get; set; }

        public string Secteur { get; set; }

        public int? Taille { get; set; }

        public string NumTel { get; set; }

        public string Photo { get; set; }
    }
}