using System.ComponentModel.DataAnnotations;

namespace app.employeur.DTOs
{
    public class CandidatureDTO
    {
        public int OffreId { get; set; }

        public int CandidatId { get; set; }
        public int RecruteurId { get; set; } // Ajout pour inclure RecruteurId via l'Offre

        [Required]
        public string Statut { get; set; }
    }
}