using System.ComponentModel.DataAnnotations;

namespace app.employeur.DTOs
{
    public class CategoryDTO
    {
        public int Id { get; set; }

        [Required]
        public string Nom { get; set; }
    }
}