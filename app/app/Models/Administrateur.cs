using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace app.Models
{
    public partial class Administrateur
    {
        [Key]
        public Guid? Id { get; set; }
        public string? Nom { get; set; }

        public string? Prenom { get; set; }

        public string? Email { get; set; }
        public string? Password { get; set; }

        public bool S_AUTHENTIFIER(string email, string password)
        {
            return Email == email && Password == password;
        }
    }
}