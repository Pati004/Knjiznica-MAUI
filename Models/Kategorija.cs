using System.ComponentModel.DataAnnotations;

namespace Knjiznica_MAUI.Models
{
    public class Kategorija
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ime kategorije je obvezno")]
        [StringLength(100, ErrorMessage = "Ime kategorije ne sme biti daljše od 100 znakov")]
        public string Ime { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Opis ne sme biti daljši od 500 znakov")]
        public string? Opis { get; set; }

        // Navigation property
        public virtual ICollection<Knjiga> Knjige { get; set; } = new List<Knjiga>();

        // Computed properties
        public int SteviloKnjig => Knjige?.Count ?? 0;

        // Za sortiranje in iskanje
        public string SearchText => $"{Ime} {Opis}".ToLowerInvariant();

        // Za prikaz v UI
        public string PodrobnostiKategorije => $"{Ime} ({SteviloKnjig} knjig)";
    }
}