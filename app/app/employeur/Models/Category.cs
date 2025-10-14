namespace app.employeur.Models
{
    public class Category
    {
        public int Id { get; set; }

        public string? Nom { get; set; }

        public virtual ICollection<SousCategory> SousCategories { get; } = new List<SousCategory>();
    }
}