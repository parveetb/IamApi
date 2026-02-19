namespace IAM.Api.Constants
{
    internal class Scopes
    {
        // User to server perms
        internal const string AppToWebCreate = "apptoweb.create";
        internal const string ConsentReadWrite = "consent.readwrite";

        // Server to server perms
        internal const string ConsentReadWriteAll = "consent.readwrite.all";
        internal const string UniqueIdRead = "uniqueid.read.all";
        internal const string UniqueIdWrite = "uniqueid.write.all";
        internal const string ApplicationManagement = "application.readwrite.all";
        internal const string MemberReadAll = "member.read.all";
        internal const string MemberReadWriteAll = "member.readwrite.all";
        internal const string ConsentReadAll = "consent.read.all";
        internal const string SeedingReadWriteAll = "seeding.readwrite.all";
    }
}
