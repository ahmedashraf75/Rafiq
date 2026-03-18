namespace Rafiq.Application.Common.Authorization
{
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string MotherProfile = "MotherProfile";
        public const string FatherProfile = "FatherProfile";

        public static readonly string[] All =
        {
            Admin,
            MotherProfile,
            FatherProfile
        };
    }
}
