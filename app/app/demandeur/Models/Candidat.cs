using app.employeur.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace app.demandeur.Models
{
    public class Candidat
    {
        [Key]
        public int Id { get; set; }

        // Informations personnelles
        [Required]
        public string Nom { get; set; } = string.Empty;

        [Required]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string? Ville { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateNaissance { get; set; }

        // Informations académiques
        public string? Etablissement { get; set; }
        public string? Filiere { get; set; }
        public string? NiveauEducation { get; set; }
        public int AnneeEtude { get; set; }
        public string? DiplomePrepare { get; set; }

        // TRANSFORMATION : Stocker en string simple au lieu de JSON
        public string? Competences { get; set; } // Ex: "Java, Angular, SQL"
        public string? ProjetsAcademiques { get; set; } // Ex: "Site e-commerce, App mobile"
        public string? Langues { get; set; } // Ex: "Français, Anglais, Arabe"

        public double? NoteMoyenne { get; set; }

        // Informations stage
        public string? TypeStage { get; set; }
        public string? DomaineStage { get; set; }
        public string? LieuStage { get; set; }
        public string? DureeStage { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateDebutSouhaite { get; set; }

        public string? ObjectifsStage { get; set; }

        // Propriétés de gestion
        public string Role { get; set; } = "Candidat";
        public string Statut { get; set; } = "Actif";
        public DateTime DateInscription { get; set; } = DateTime.UtcNow;
        public bool? Blocked { get; set; }

        public virtual ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
    }
}