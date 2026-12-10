using System.Configuration;
using System.Globalization;

namespace SalesManager.Util
{
    public class ConfigurationUtil
    {
        public const string CONNECTION_STRING_ENVIRONMENT_VARIABLE = "SALESMANAGER_CONNECTION_STRING";
        public const string PROFILE_ENVIRONMENT_VARIABLE = "SALESMANAGER_DB_PROFILE";

        private const string PROFILE_SETTING_NAME = "DatabaseProfile";
        private const string TAX_RATE_SETTING_NAME = "TaxRate";
        private const decimal DEFAULT_TAX_RATE = 0.12m;

        // Picks the connection string in this order, so a deployment or a developer can point at
        // their own database without editing files:
        //   1. SALESMANAGER_CONNECTION_STRING: a full connection string.
        //   2. SALESMANAGER_DB_PROFILE: the name of a connection string in App.config.
        //   3. The DatabaseProfile setting in App.config.
        public static string GetConnectionString()
        {
            string? fromEnvironment = Environment.GetEnvironmentVariable(CONNECTION_STRING_ENVIRONMENT_VARIABLE);
            if (!string.IsNullOrWhiteSpace(fromEnvironment))
            {
                return fromEnvironment;
            }

            string? profile = Environment.GetEnvironmentVariable(PROFILE_ENVIRONMENT_VARIABLE);
            if (string.IsNullOrWhiteSpace(profile))
            {
                profile = ConfigurationManager.AppSettings[PROFILE_SETTING_NAME];
            }
            if (string.IsNullOrWhiteSpace(profile))
            {
                throw new ConfigurationErrorsException(
                    $"No database profile selected. Set '{PROFILE_SETTING_NAME}' in App.config " +
                    $"or set the {PROFILE_ENVIRONMENT_VARIABLE} environment variable.");
            }

            profile = profile.Trim();
            ConnectionStringSettings? fromConfig = ConfigurationManager.ConnectionStrings[profile];
            if (fromConfig == null)
            {
                string available = string.Join(", ", ConfigurationManager.ConnectionStrings
                    .Cast<ConnectionStringSettings>()
                    .Select(settings => settings.Name)
                    .Where(name => name != "LocalSqlServer"));
                throw new ConfigurationErrorsException(
                    $"Unknown database profile '{profile}'. Available profiles: {available}.");
            }

            return fromConfig.ConnectionString;
        }

        // The tax rate is a decimal fraction: 0.12 means 12%. A missing setting keeps the
        // Philippine VAT default, so an older App.config still runs.
        public static decimal GetTaxRate()
        {
            string? configuredValue = ConfigurationManager.AppSettings[TAX_RATE_SETTING_NAME];
            if (string.IsNullOrWhiteSpace(configuredValue))
            {
                return DEFAULT_TAX_RATE;
            }

            if (!decimal.TryParse(configuredValue, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal taxRate)
                || taxRate < 0m
                || taxRate > 1m)
            {
                throw new ConfigurationErrorsException(
                    $"Invalid {TAX_RATE_SETTING_NAME} value '{configuredValue}' in App.config. " +
                    "Use a decimal between 0 and 1 (for example 0.12 for 12%).");
            }

            return taxRate;
        }
    }
}
