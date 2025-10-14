using System;

namespace app.DTOs
{
    public class RegisterCandidatStep3DTO
    {
        public string TypeStage { get; set; } = string.Empty;
        public string DomaineStage { get; set; } = string.Empty;
        public string LieuStage { get; set; } = string.Empty;
        public string DureeStage { get; set; } = string.Empty;
        public DateTime? DateDebutSouhaite { get; set; }
        public string ObjectifsStage { get; set; } = string.Empty;
    }
}