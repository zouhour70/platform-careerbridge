namespace app.employeur.DTOs
{
    public class CandidatureDetailsDTO
    {
        public int OffreId { get; set; }
        public string SousCategoryNom { get; set; }
        public string Titre { get; set; } // Added: Offer title
        public string Description { get; set; } // Added: Offer description
        public string Address { get; set; } // Added: Offer address
        public int CandidatId { get; set; }
        public CandidatDTO Candidat { get; set; }
        public string Statut { get; set; }
        public int RecruteurId { get; set; }
        // Added: Recruteur details
        public RecruteurLiteDTO Recruteur { get; set; }
    }

    // Add RecruteurLiteDTO to match the frontend requirements
    public class RecruteurLiteDTO
    {
        public string Nom { get; set; }
        public string Email { get; set; }
        public string NumTel { get; set; }
        public string Adresse { get; set; }
        public string Photo { get; set; }
    }
}