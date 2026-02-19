namespace IAM.Api.Constants
{
    public static class ODataRoutes
    {
        // TODO : these can probably get deleted once we have our controllers working and in place
        public const string MemberIdentityUrl = "api/v{version:apiVersion}/member-identity/{customerNumber}";
        public const string TestUrl = "api/v{version:apiVersion}/test/{customerNumber}";

        public const string GetConsentUrl = "api/v{version:apiVersion}/consent/{applicationName}";
        public const string GetConsentServerAuthUrl = "api/v{version:apiVersion}/consent/{applicationName}/user/{customerNumber}";
        public const string SetConsentUrl = "api/v{version:apiVersion}/consent/{applicationName}";
        public const string AddConsentUrl = "api/v{version:apiVersion}/consent";
        public const string SetConsentVersionUrl = "api/v{version:apiVersion}/application/{applicationName}/consentversion";

        public const string GetApplicationUrl = "api/v{version:apiVersion}/application/{applicationName}";
        public const string ApplicationUrl = "api/v{version:apiVersion}/application";

        public const string GetUniqueIdentifierUrl = "api/v{version:apiVersion}/identity/{customerNumber}/UniqueIdentifier/{applicationExternalId}";
        public const string SetUniqueIdentifierUrl = "api/v{version:apiVersion}/identity/{customerNumber}/UniqueIdentifier";

        public const string AddAppToWebRequest = "api/v{version:apiVersion}/apptoweb";

        public const string GetMemberUrl = "api/v{version:apiVersion}/member/{customerNumber:int:min(1)}";
        public const string GetMemberByIdpId = "api/v{version:apiVersion}/member/by-idpid/{idpId:Guid}";
        public const string GetMemberByUniqueId = "api/v{version:apiVersion}/member/{uniqueId:Guid}/{appName}";

        public const string UpsertMemberUrl = "api/v{version:apiVersion}/member";

        public const string AddSeedDataUrl = "api/v{version:apiVersion}/seed-data";
        public const string BatchDeleteSeedDataUrl = "api/v{version:apiVersion}/seed-data/delete";
    }
}