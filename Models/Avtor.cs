using System.ComponentModel.DataAnnotations;


namespace Knjiznica_MAUI.Models
{
    public class Avtor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ime je obvezno")]
        [StringLength(50, ErrorMessage = "Ime ne sme biti daljše od 50 znakov")]
        public string Ime { get; set; } = string.Empty;

        [Required(ErrorMessage = "Priimek je obvezen")]
        [StringLength(50, ErrorMessage = "Priimek ne sme biti daljši od 50 znakov")]
        public string Priimek { get; set; } = string.Empty;

        [Required(ErrorMessage = "Datum rojstva je obvezen")]
        public DateTime DatumRojstva { get; set; } = DateTime.Now.AddYears(-30);

        [Required(ErrorMessage = "Email je obvezen")]
        [EmailAddress(ErrorMessage = "Napačen format email naslova")]
        [StringLength(100, ErrorMessage = "Email ne sme biti daljši od 100 znakov")]
        public string Email { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Biografija ne sme biti daljša od 1000 znakov")]
        public string? Biografija { get; set; }

        // Navigation property
        public virtual ICollection<Knjiga> Knjige { get; set; } = new List<Knjiga>();

        // Computed properties
        public string PolnoIme => $"{Ime} {Priimek}";
        public int Starost => DateTime.Now.Year - DatumRojstva.Year;
        public string FormatiranDatumRojstva => DatumRojstva.ToString("dd.MM.yyyy");

        // Za sortiranje in iskanje
        public string SearchText => $"{Ime} {Priimek} {Email} {Biografija}".ToLowerInvariant();
    }
}