namespace app.employeur.DTOs
{
    public class UpdateCandidatureStatusDTO
    {
        public int OffreId { get; set; }
        public int CandidatId { get; set; }
        public string Statut { get; set; }
    }
}