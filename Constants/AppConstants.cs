namespace Knjiznica_MAUI.Constants
{
    public static class AppConstants
    {
        // API Configuration
        public const string API_VERSION = "v1";
        public const int DEFAULT_TIMEOUT_SECONDS = 30;
        public const int MAX_RETRY_ATTEMPTS = 3;
        public const int RETRY_DELAY_MS = 1000;

        // Endpoints
        public static class Endpoints
        {
            public const string AVTORJI = "avtorji";
            public const string KATEGORIJE = "kategorije";
            public const string KNJIGE = "knjige";
            public const string SEARCH = "search";
            public const string STATISTICS = "statistics";
        }

        // Platform URLs
        public static class ApiUrls
        {
            public const string ANDROID_BASE_URL = "http://10.0.2.2:5000/api/";
            public const string IOS_BASE_URL = "https://localhost:7253/api/";
            public const string WINDOWS_BASE_URL = "https://localhost:7253/api/";
            public const string MACOS_BASE_URL = "https://localhost:7253/api/";
        }

        // UI Constants
        public static class UI
        {
            public const int SEARCH_DEBOUNCE_DELAY = 500;
            public const int ANIMATION_DURATION = 300;
            public const int REFRESH_THRESHOLD = 5000;
            public const int MAX_ITEMS_PER_PAGE = 50;
            public const double CARD_CORNER_RADIUS = 8.0;
            public const double BUTTON_CORNER_RADIUS = 5.0;
        }

        // Validation Constants
        public static class Validation
        {
            public const int MIN_NAME_LENGTH = 2;
            public const int MAX_NAME_LENGTH = 50;
            public const int MAX_EMAIL_LENGTH = 100;
            public const int MAX_DESCRIPTION_LENGTH = 1000;
            public const int MAX_TITLE_LENGTH = 200;
            public const int ISBN_LENGTH = 13;
            public const int MIN_YEAR = 1900;
        }

        // Cache Constants
        public static class Cache
        {
            public const int DEFAULT_CACHE_DURATION_MINUTES = 15;
            public const int MAX_CACHE_SIZE = 100;
            public const string AVTORJI_CACHE_KEY = "cache_avtorji";
            public const string KATEGORIJE_CACHE_KEY = "cache_kategorije";
            public const string KNJIGE_CACHE_KEY = "cache_knjige";
        }

        // Error Messages
        public static class ErrorMessages
        {
            public const string NETWORK_ERROR = "Napaka pri povezavi z internetom. Preverite internetno povezavo.";
            public const string SERVER_ERROR = "Napaka na strežniku. Poskusite znova pozneje.";
            public const string TIMEOUT_ERROR = "Zahteva se je časovno iztekel. Poskusite znova.";
            public const string VALIDATION_ERROR = "Napaka pri validaciji podatkov.";
            public const string NOT_FOUND_ERROR = "Zahtevani podatek ni bil najden.";
            public const string UNAUTHORIZED_ERROR = "Nimate dovoljenja za to dejanje.";
            public const string GENERIC_ERROR = "Prišlo je do nepričakovane napake.";
        }

        // Success Messages
        public static class SuccessMessages
        {
            public const string AVTOR_ADDED = "Avtor je bil uspešno dodan.";
            public const string AVTOR_UPDATED = "Avtor je bil uspešno posodobljen.";
            public const string AVTOR_DELETED = "Avtor je bil uspešno izbrisan.";

            public const string KATEGORIJA_ADDED = "Kategorija je bila uspešno dodana.";
            public const string KATEGORIJA_UPDATED = "Kategorija je bila uspešno posodobljena.";
            public const string KATEGORIJA_DELETED = "Kategorija je bila uspešno izbrisana.";

            public const string KNJIGA_ADDED = "Knjiga je bila uspešno dodana.";
            public const string KNJIGA_UPDATED = "Knjiga je bila uspešno posodobljena.";
            public const string KNJIGA_DELETED = "Knjiga je bila uspešno izbrisana.";

            public const string DATA_REFRESHED = "Podatki so bili uspešno osveženi.";
        }

        // Confirmation Messages
        public static class ConfirmationMessages
        {
            public const string DELETE_AVTOR = "Ali res želite izbrisati tega avtorja?";
            public const string DELETE_KATEGORIJA = "Ali res želite izbrisati to kategorijo?";
            public const string DELETE_KNJIGA = "Ali res želite izbrisati to knjigo?";
            public const string EXIT_APP = "Ali res želite zapreti aplikacijo?";
            public const string DISCARD_CHANGES = "Ali želite zavreči neshranjene spremembe?";
        }

        // Route Names
        public static class Routes
        {
            public const string MAIN_PAGE = "//MainPage";
            public const string AVTORJI_PAGE = "//AvtorjiPage";
            public const string KATEGORIJE_PAGE = "//KategorijePage";
            public const string KNJIGE_PAGE = "//KnjigePage";
            public const string SEARCH_PAGE = "//SearchPage";
        }

        // Preferences Keys
        public static class PreferencesKeys
        {
            public const string FIRST_LAUNCH = "first_launch";
            public const string LAST_SYNC_TIME = "last_sync_time";
            public const string THEME_PREFERENCE = "theme_preference";
            public const string LANGUAGE_PREFERENCE = "language_preference";
            public const string NOTIFICATIONS_ENABLED = "notifications_enabled";
            public const string ANALYTICS_ENABLED = "analytics_enabled";
        }

        // Theme Constants
        public static class Themes
        {
            public const string LIGHT = "Light";
            public const string DARK = "Dark";
            public const string SYSTEM = "System";
        }

        // Sort Options
        public static class SortOptions
        {
            public static class Avtor
            {
                public const string IME = "Ime";
                public const string PRIIMEK = "Priimek";
                public const string EMAIL = "Email";
                public const string DATUM_ROJSTVA = "DatumRojstva";
            }

            public static class Kategorija
            {
                public const string IME = "Ime";
                public const string STEVILO_KNJIG = "SteviloKnjig";
            }

            public static class Knjiga
            {
                public const string NASLOV = "Naslov";
                public const string AVTOR = "Avtor";
                public const string KATEGORIJA = "Kategorija";
                public const string DATUM_IZDAJE = "DatumIzdaje";
                public const string ISBN = "ISBN";
            }
        }

        // Search Types
        public static class SearchTypes
        {
            public const string ALL = "Vse";
            public const string AVTORJI = "Avtorji";
            public const string KATEGORIJE = "Kategorije";
            public const string KNJIGE = "Knjige";
        }

        // HTTP Status Codes
        public static class HttpStatusCodes
        {
            public const int OK = 200;
            public const int CREATED = 201;
            public const int NO_CONTENT = 204;
            public const int BAD_REQUEST = 400;
            public const int UNAUTHORIZED = 401;
            public const int FORBIDDEN = 403;
            public const int NOT_FOUND = 404;
            public const int INTERNAL_SERVER_ERROR = 500;
            public const int SERVICE_UNAVAILABLE = 503;
        }

        // Date Formats
        public static class DateFormats
        {
            public const string DISPLAY_DATE = "dd.MM.yyyy";
            public const string DISPLAY_DATETIME = "dd.MM.yyyy HH:mm";
            public const string API_DATE = "yyyy-MM-dd";
            public const string API_DATETIME = "yyyy-MM-ddTHH:mm:ss";
        }

        // Regular Expressions
        public static class RegexPatterns
        {
            public const string EMAIL = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            public const string ISBN = @"^978-\d{3}-\d{2}-\d{4}$";
            public const string PHONE_NUMBER = @"^(\+386|0)[1-9]\d{7,8}$";
            public const string ONLY_LETTERS = @"^[a-zA-ZčćžšđČĆŽŠĐ\s]+$";
            public const string ALPHANUMERIC = @"^[a-zA-Z0-9čćžšđČĆŽŠĐ\s]+$";
        }

        // File Extensions
        public static class FileExtensions
        {
            public const string JSON = ".json";
            public const string CSV = ".csv";
            public const string EXCEL = ".xlsx";
            public const string PDF = ".pdf";
            public const string IMAGE_JPG = ".jpg";
            public const string IMAGE_PNG = ".png";
        }

        // Permissions
        public static class Permissions
        {
            public const string INTERNET = "android.permission.INTERNET";
            public const string CAMERA = "android.permission.CAMERA";
            public const string STORAGE = "android.permission.WRITE_EXTERNAL_STORAGE";
            public const string NOTIFICATIONS = "android.permission.POST_NOTIFICATIONS";
        }

        // Analytics Events
        public static class AnalyticsEvents
        {
            public const string APP_LAUNCHED = "app_launched";
            public const string PAGE_VIEWED = "page_viewed";
            public const string SEARCH_PERFORMED = "search_performed";
            public const string ITEM_CREATED = "item_created";
            public const string ITEM_UPDATED = "item_updated";
            public const string ITEM_DELETED = "item_deleted";
            public const string ERROR_OCCURRED = "error_occurred";
        }

        // Feature Flags
        public static class FeatureFlags
        {
            public const string OFFLINE_MODE = "offline_mode";
            public const string PUSH_NOTIFICATIONS = "push_notifications";
            public const string ANALYTICS = "analytics";
            public const string CRASH_REPORTING = "crash_reporting";
            public const string BIOMETRIC_AUTH = "biometric_auth";
            public const string DARK_MODE = "dark_mode";
            public const string EXPORT_DATA = "export_data";
            public const string ADVANCED_SEARCH = "advanced_search";
        }

        // Application Information
        public static class AppInfo
        {
            public const string NAME = "Knjižnica MAUI";
            public const string VERSION = "1.0.0";
            public const string BUILD_NUMBER = "1";
            public const string PACKAGE_NAME = "com.knjiznica.maui";
            public const string DEVELOPER = "Knjižnica Team";
            public const string COPYRIGHT = "© 2024 Knjižnica MAUI. Vse pravice pridržane.";
            public const string SUPPORT_EMAIL = "support@knjiznica.app";
            public const string WEBSITE = "https://knjiznica.app";
        }
    }
}