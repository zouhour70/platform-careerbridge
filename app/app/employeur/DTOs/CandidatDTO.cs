namespace app.employeur.DTOs
{
    public class CandidatDTO
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Email { get; set; }
        public string Ville { get; set; }
        public DateTime DateNaissance { get; set; }

        // Nouvelles propriétés académiques
        public string Etablissement { get; set; }
        public string Filiere { get; set; }
        public string NiveauEducation { get; set; }
        public int AnneeEtude { get; set; }
        public string DiplomePrepare { get; set; }
        public string Competences { get; set; }
        public string ProjetsAcademiques { get; set; }
        public string Langues { get; set; }
        public double? NoteMoyenne { get; set; }

        // Nouvelles propriétés de stage
        public string TypeStage { get; set; }
        public string DomaineStage { get; set; }
        public string LieuStage { get; set; }
        public string DureeStage { get; set; }
        public DateTime? DateDebutSouhaite { get; set; }
        public string ObjectifsStage { get; set; }
    }
}