using System.ComponentModel.DataAnnotations;

namespace Knjiznica_MAUI.Models
{
    public class Knjiga
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naslov je obvezen")]
        [StringLength(200, ErrorMessage = "Naslov ne sme biti daljši od 200 znakov")]
        public string Naslov { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN je obvezen")]
        [StringLength(13, ErrorMessage = "ISBN ne sme biti daljši od 13 znakov")]
        [RegularExpression(@"^978-\d{3}-\d{2}-\d{4}$", ErrorMessage = "ISBN mora biti v formatu: 978-XXX-XX-XXXX")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Datum izdaje je obvezen")]
        public DateTime DatumIzdaje { get; set; } = DateTime.Now;

        // Foreign Keys
        [Required(ErrorMessage = "Avtor je obvezen")]
        [Range(1, int.MaxValue, ErrorMessage = "Izbrati morate veljavnega avtorja")]
        public int AvtorId { get; set; }

        [Required(ErrorMessage = "Kategorija je obvezna")]
        [Range(1, int.MaxValue, ErrorMessage = "Izbrati morate veljavno kategorijo")]
        public int KategorijaId { get; set; }

        // Navigation properties
        public virtual Avtor? Avtor { get; set; }
        public virtual Kategorija? Kategorija { get; set; }

        // Computed properties
        public string FormatiranDatumIzdaje => DatumIzdaje.ToString("dd.MM.yyyy");
        public int StarostKnjige => DateTime.Now.Year - DatumIzdaje.Year;
        public string AvtorIme => Avtor?.PolnoIme ?? "Neznano";
        public string KategorijaIme => Kategorija?.Ime ?? "Neznano";

        // Za sortiranje in iskanje
        public string SearchText => $"{Naslov} {ISBN} {AvtorIme} {KategorijaIme}".ToLowerInvariant();

        // Za prikaz v UI
        public string PodrobnostiKnjige => $"{Naslov} - {AvtorIme} ({FormatiranDatumIzdaje})";
    }
}