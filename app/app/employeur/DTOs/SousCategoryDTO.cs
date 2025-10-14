using System.ComponentModel.DataAnnotations;

namespace app.employeur.DTOs
{
    public class SousCategoryDTO
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }

        public int IdCat { get; set; }
    }
}