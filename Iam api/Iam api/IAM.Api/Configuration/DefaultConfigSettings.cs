using System.Diagnostics.CodeAnalysis;

namespace IAM.Api.Configuration
{
    /// <summary>
    /// Default configuration settings.
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class DefaultConfigSettings
    {
        /// <summary>
        /// Gets or sets the default currency.
        /// </summary>
        /// <value>The default currency.</value>
        /// <example>GBP.</example>
        public string? DefaultCurrency { get; set; }

        public string? DefaultDateFormat { get; set; }
    }
}