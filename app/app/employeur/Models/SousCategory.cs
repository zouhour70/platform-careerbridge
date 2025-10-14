using app.Commun.Models;

namespace app.employeur.Models
{
    public class SousCategory
    {
        public int Id { get; set; }

        public string? Nom { get; set; }

        public int? IdCat { get; set; }

        public virtual Category? IdCatNavigation { get; set; }

        public virtual ICollection<Offre> Offres { get; } = new List<Offre>();
    }
}