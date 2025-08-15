using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Knjiznica_MAUI.Constants;
using Knjiznica_MAUI.Models;

namespace Knjiznica_MAUI.Helpers
{
    public static class ValidationHelper
    {
        /// <summary>
        /// Validira email naslov
        /// </summary>
        public static ValidationResult ValidateEmail(string email)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(email))
            {
                result.IsValid = false;
                result.Errors.Add("Email je obvezen");
                return result;
            }

            if (email.Length > AppConstants.Validation.MAX_EMAIL_LENGTH)
            {
                result.IsValid = false;
                result.Errors.Add($"Email ne sme biti daljši od {AppConstants.Validation.MAX_EMAIL_LENGTH} znakov");
            }

            if (!Regex.IsMatch(email, AppConstants.RegexPatterns.EMAIL))
            {
                result.IsValid = false;
                result.Errors.Add("Email naslov ni v veljavnem formatu");
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Validira ISBN kodo
        /// </summary>
        public static ValidationResult ValidateISBN(string isbn)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(isbn))
            {
                result.IsValid = false;
                result.Errors.Add("ISBN je obvezen");
                return result;
            }

            if (!Regex.IsMatch(isbn, AppConstants.RegexPatterns.ISBN))
            {
                result.IsValid = false;
                result.Errors.Add("ISBN mora biti v formatu: 978-XXX-XX-XXXX");
            }

            // Dodatna validacija ISBN checksuma (opcijsko)
            if (result.IsValid && !IsValidISBNChecksum(isbn))
            {
                result.IsValid = false;
                result.Errors.Add("ISBN checksum ni veljaven");
            }

            return result;
        }

        /// <summary>
        /// Validira ime ali priimek
        /// </summary>
        public static ValidationResult ValidateName(string name, string fieldName = "Ime")
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(name))
            {
                result.IsValid = false;
                result.Errors.Add($"{fieldName} je obvezno");
                return result;
            }

            if (name.Length < AppConstants.Validation.MIN_NAME_LENGTH)
            {
                result.IsValid = false;
                result.Errors.Add($"{fieldName} mora imeti vsaj {AppConstants.Validation.MIN_NAME_LENGTH} znaka");
            }

            if (name.Length > AppConstants.Validation.MAX_NAME_LENGTH)
            {
                result.IsValid = false;
                result.Errors.Add($"{fieldName} ne sme biti daljše od {AppConstants.Validation.MAX_NAME_LENGTH} znakov");
            }

            if (!Regex.IsMatch(name.Trim(), AppConstants.RegexPatterns.ONLY_LETTERS))
            {
                result.IsValid = false;
                result.Errors.Add($"{fieldName} sme vsebovati samo črke in presledke");
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Validira datum rojstva
        /// </summary>
        public static ValidationResult ValidateBirthDate(DateTime birthDate)
        {
            var result = new ValidationResult();

            if (birthDate.Year < AppConstants.Validation.MIN_YEAR)
            {
                result.IsValid = false;
                result.Errors.Add($"Leto rojstva ne sme biti manjše od {AppConstants.Validation.MIN_YEAR}");
            }

            if (birthDate > DateTime.Now)
            {
                result.IsValid = false;
                result.Errors.Add("Datum rojstva ne sme biti v prihodnosti");
            }

            if (birthDate > DateTime.Now.AddYears(-5))
            {
                result.IsValid = false;
                result.Errors.Add("Oseba mora biti stara vsaj 5 let");
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Validira datum izdaje knjige
        /// </summary>
        public static ValidationResult ValidatePublishDate(DateTime publishDate)
        {
            var result = new ValidationResult();

            if (publishDate.Year < AppConstants.Validation.MIN_YEAR)
            {
                result.IsValid = false;
                result.Errors.Add($"Leto izdaje ne sme biti manjše od {AppConstants.Validation.MIN_YEAR}");
            }

            if (publishDate > DateTime.Now.AddYears(1))
            {
                result.IsValid = false;
                result.Errors.Add("Datum izdaje ne sme biti več kot eno leto v prihodnosti");
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Validira naslov knjige
        /// </summary>
        public static ValidationResult ValidateTitle(string title)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(title))
            {
                result.IsValid = false;
                result.Errors.Add("Naslov je obvezen");
                return result;
            }

            if (title.Length < 3)
            {
                result.IsValid = false;
                result.Errors.Add("Naslov mora imeti vsaj 3 znake");
            }

            if (title.Length > AppConstants.Validation.MAX_TITLE_LENGTH)
            {
                result.IsValid = false;
                result.Errors.Add($"Naslov ne sme biti daljši od {AppConstants.Validation.MAX_TITLE_LENGTH} znakov");
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Validira opis ali biografijo
        /// </summary>
        public static ValidationResult ValidateDescription(string description, bool required = false)
        {
            var result = new ValidationResult();

            if (required && string.IsNullOrWhiteSpace(description))
            {
                result.IsValid = false;
                result.Errors.Add("Opis je obvezen");
                return result;
            }

            if (!string.IsNullOrEmpty(description) && description.Length > AppConstants.Validation.MAX_DESCRIPTION_LENGTH)
            {
                result.IsValid = false;
                result.Errors.Add($"Opis ne sme biti daljši od {AppConstants.Validation.MAX_DESCRIPTION_LENGTH} znakov");
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Celotna validacija avtorja
        /// </summary>
        public static ValidationResult ValidateAvtor(Avtor avtor)
        {
            var result = new ValidationResult();

            var imeValidation = ValidateName(avtor.Ime, "Ime");
            var priimekValidation = ValidateName(avtor.Priimek, "Priimek");
            var emailValidation = ValidateEmail(avtor.Email);
            var birthDateValidation = ValidateBirthDate(avtor.DatumRojstva);
            var biografijaValidation = ValidateDescription(avtor.Biografija, false);

            result.Errors.AddRange(imeValidation.Errors);
            result.Errors.AddRange(priimekValidation.Errors);
            result.Errors.AddRange(emailValidation.Errors);
            result.Errors.AddRange(birthDateValidation.Errors);
            result.Errors.AddRange(biografijaValidation.Errors);

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Celotna validacija kategorije
        /// </summary>
        public static ValidationResult ValidateKategorija(Kategorija kategorija)
        {
            var result = new ValidationResult();

            var imeValidation = ValidateName(kategorija.Ime, "Ime kategorije");
            var opisValidation = ValidateDescription(kategorija.Opis, false);

            result.Errors.AddRange(imeValidation.Errors);
            result.Errors.AddRange(opisValidation.Errors);

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Celotna validacija knjige
        /// </summary>
        public static ValidationResult ValidateKnjiga(Knjiga knjiga)
        {
            var result = new ValidationResult();

            var naslovValidation = ValidateTitle(knjiga.Naslov);
            var isbnValidation = ValidateISBN(knjiga.ISBN);
            var datumValidation = ValidatePublishDate(knjiga.DatumIzdaje);

            result.Errors.AddRange(naslovValidation.Errors);
            result.Errors.AddRange(isbnValidation.Errors);
            result.Errors.AddRange(datumValidation.Errors);

            if (knjiga.AvtorId <= 0)
            {
                result.Errors.Add("Izbrati morate veljavnega avtorja");
            }

            if (knjiga.KategorijaId <= 0)
            {
                result.Errors.Add("Izbrati morate veljavno kategorijo");
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Validira iskalni izraz
        /// </summary>
        public static ValidationResult ValidateSearchTerm(string searchTerm)
        {
            var result = new ValidationResult();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                result.IsValid = false;
                result.Errors.Add("Iskalni izraz ne sme biti prazen");
                return result;
            }

            if (searchTerm.Length < 2)
            {
                result.IsValid = false;
                result.Errors.Add("Iskalni izraz mora imeti vsaj 2 znaka");
            }

            if (searchTerm.Length > 100)
            {
                result.IsValid = false;
                result.Errors.Add("Iskalni izraz ne sme biti daljši od 100 znakov");
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Preprosta ISBN checksum validacija
        /// </summary>
        private static bool IsValidISBNChecksum(string isbn)
        {
            try
            {
                // Remove dashes and check if it's 13 digits
                var cleanIsbn = isbn.Replace("-", "");
                if (cleanIsbn.Length != 13 || !cleanIsbn.All(char.IsDigit))
                    return false;

                // Calculate checksum for ISBN-13
                int sum = 0;
                for (int i = 0; i < 12; i++)
                {
                    int digit = int.Parse(cleanIsbn[i].ToString());
                    sum += (i % 2 == 0) ? digit : digit * 3;
                }

                int checkDigit = (10 - (sum % 10)) % 10;
                return checkDigit == int.Parse(cleanIsbn[12].ToString());
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Sanitizira input string
        /// </summary>
        public static string SanitizeInput(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Remove dangerous characters
            var sanitized = input.Trim();
            sanitized = Regex.Replace(sanitized, @"[<>""']", "");
            sanitized = Regex.Replace(sanitized, @"\s+", " "); // Replace multiple spaces with single space

            return sanitized;
        }

        /// <summary>
        /// Preveri, ali je string primeren za URL
        /// </summary>
        public static bool IsValidUrlString(string input)
        {
            return !string.IsNullOrWhiteSpace(input) &&
                   Regex.IsMatch(input, @"^[a-zA-Z0-9\-_\.]+$");
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; } = true;
        public List<string> Errors { get; set; } = new();
        public string FirstError => Errors.FirstOrDefault() ?? string.Empty;
        public string AllErrors => string.Join("\n", Errors);
    }
}