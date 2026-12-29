using DAL.EF;

namespace BLL
{
    public static class AppLanguages
    {
        public const string English = LanguageCodes.English;
        public const string Bangla = LanguageCodes.Bangla;

        public static readonly string[] All = { English, Bangla };

        public static string Normalize(string? code) => string.Equals(code?.Trim(), Bangla, StringComparison.OrdinalIgnoreCase) ? Bangla : English;

        public static string NativeName(string code) => code == Bangla ? "বাংলা" : "English";
    }
}
