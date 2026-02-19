using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;

namespace IAM.Api.Configuration
{
    /// <summary>
    /// Uri Health Check Configuration.
    /// </summary>
    [UsedImplicitly]
    [ExcludeFromCodeCoverage]
    public class UriHealthCheckConfiguration
    {
        /// <summary>
        /// List of Health Check endpoints.
        /// </summary>
        public List<UriHealthCheckEndPoint>? UriEndPoints { get; set; }
    }
}
