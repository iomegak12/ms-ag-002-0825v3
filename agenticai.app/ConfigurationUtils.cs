using Microsoft.Extensions.Configuration;

namespace agenticai.app
{
    public static class ConfigurationUtils
    {
        private static IConfigurationRoot? _configuration;

        public static IConfigurationRoot Configuration
        {
            get
            {
                if (_configuration == null)
                {
                    var builder = new ConfigurationBuilder()
                        .SetBasePath(Directory.GetCurrentDirectory())
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                        .AddEnvironmentVariables();

                    _configuration = builder.Build();
                }

                return _configuration;
            }
        }

        public static string GetConfigurationValue(string key)
        {
            if (Configuration == null)
            {
                throw new InvalidOperationException("Configuration is not initialized.");
            }

            var value = Configuration[key];

            if (string.IsNullOrEmpty(value))
            {
                throw new InvalidOperationException($"Configuration value for '{key}' is not set.");
            }

            return value;
        }
    }
}