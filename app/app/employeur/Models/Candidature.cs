using System.ComponentModel.DataAnnotations.Schema;
using app.Commun.Models;
using app.demandeur.Models;

namespace app.employeur.Models
{
    public class Candidature
    {
        // Foreign key vers Offre
        public int OffreId { get; set; }

        [ForeignKey("OffreId")]
        public Offre Offre { get; set; }

        // Foreign key vers Candidat
        public int CandidatId { get; set; }

        [ForeignKey("CandidatId")]
        public Candidat Candidat { get; set; }

        // Statut de la candidature (en attente, accepté, refusé, etc.)
        public string Statut { get; set; } = "En attente";
    }
}