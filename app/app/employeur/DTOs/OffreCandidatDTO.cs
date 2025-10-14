namespace app.employeur.DTOs
{
    public class OffreCandidatDTO
    {
        public int IdOffre { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; }
        public string Contact { get; set; }
        public int? PostesVacants { get; set; }
        public string CompetenceRequise { get; set; } // CHANGÉ : int? → string
        public string LanguesRequirees { get; set; }
        public string NiveauEtude { get; set; }
        public int? IdSCat { get; set; }
        public string SousCategoryName { get; set; }
        public int RecruteurId { get; set; }
        public RecruteurLiteDTO Recruteur { get; set; }
    }
}