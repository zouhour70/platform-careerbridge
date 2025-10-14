using System;

namespace app.DTOs
{
    public class RegisterCandidatStep1DTO
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Ville { get; set; }
        public DateTime DateNaissance { get; set; }
    }
}
