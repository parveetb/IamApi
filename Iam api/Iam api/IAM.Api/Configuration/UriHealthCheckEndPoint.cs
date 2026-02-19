using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace IAM.Api.Configuration
{
    /// <summary>
    /// Uri Health Check Endpoint. For use in configuration.
    /// </summary>
    [UsedImplicitly]
    [ExcludeFromCodeCoverage]
    public class UriHealthCheckEndPoint
    {
        /// <summary>
        /// Name of the Uri.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// The actual Uri.
        /// </summary>
        public Uri? Uri { get; set; }
    }
}
