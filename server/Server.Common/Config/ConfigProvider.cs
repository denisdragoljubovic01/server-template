using Microsoft.Extensions.Configuration;

namespace Server.Common.Config
{
    public static class ConfigProvider
    {
        public static string ConnectionString { get; set; } = string.Empty;
        public static string AllowedSpecificOrigins { get; private set; } = string.Empty;
        public static string JwtKey { get; private set; } = string.Empty;
        public static int JWTExpirationHours { get; private set; }
        public static int ResetPasswordTokenExpirationMinutes { get; private set; }
        public static string ResetPasswordLink { get; private set; } = string.Empty;
        public static string MailHost { get; private set; } = string.Empty;
        public static int MailPort { get; private set; }
        public static string MailFrom { get; private set; } = string.Empty;
        public static string MailPassword { get; private set; } = string.Empty;
        public static string ResetPasswordEmailTemplate { get; private set; } = string.Empty;

        public static string AllowUrl { get; private set; } = string.Empty;
        public static string[] AllowUrls { get; private set; } = new string[1];
        private static bool _isConfigured = false;

        public static void ConfigurationSetup(this IConfiguration configuration)
        {
            if (_isConfigured)
            {
                return;
            }

            ConnectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
            AllowedSpecificOrigins = configuration["CORS:AllowedSpecificOrigins"] ?? string.Empty;
            JwtKey = configuration["JWT:Key"] ?? string.Empty;
            JWTExpirationHours = int.Parse(configuration["JWT:ExpirationHours"] ?? "24");
            ResetPasswordTokenExpirationMinutes = int.Parse(configuration["ResetPasswordTokenExpirationMinutes"] ?? "5");
            ResetPasswordLink = configuration["ResetPasswordLink"] ?? string.Empty;
            IConfigurationSection UrlSections = configuration.GetSection("CORS:Urls");
            IEnumerable<IConfigurationSection> urlsArray = UrlSections.GetChildren();
            AllowUrls = urlsArray.Select(url => url.Value ?? string.Empty).ToArray() ?? new string[1];
            MailHost = configuration["Smtp:Host"] ?? string.Empty;
            MailPort = int.Parse(configuration["Smtp:Port"] ?? "587");
            MailFrom = configuration["Smtp:Mail"] ?? string.Empty;
            MailPassword = configuration["Smtp:Password"] ?? string.Empty;
            ResetPasswordEmailTemplate = configuration["EmailTemplate:ResetPassword"] ?? string.Empty;

            _isConfigured = true;
        }
    }
}