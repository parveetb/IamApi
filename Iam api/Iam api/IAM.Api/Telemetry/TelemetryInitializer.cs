using System.Diagnostics.CodeAnalysis;
using Microsoft.ApplicationInsights.Channel;
using Microsoft.ApplicationInsights.Extensibility;

namespace IAM.Api.Telemetry
{
    [ExcludeFromCodeCoverage]
    public class TelemetryInitializer : ITelemetryInitializer
    {
        private readonly string _roleName;

        public TelemetryInitializer(string roleName)
        {
            _roleName = roleName;
        }

        public void Initialize(ITelemetry telemetry)
        {
            if (telemetry == null || telemetry.Context == null)
            {
                return;
            }

            telemetry.Context.Cloud.RoleName = _roleName;
        }
    }
}
