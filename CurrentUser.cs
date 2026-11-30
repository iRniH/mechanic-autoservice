namespace SampleDatabaseWalkthrough
{
    public static class CurrentUser
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; }
        public static string RoleCode { get; set; } // admin, manager, mechanic
    }
}