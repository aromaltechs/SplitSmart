namespace SplitSmart.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public List<GroupMember> GroupMemberships { get; set; } = new();  // Navigation property to the GroupMember entity or shortcut
    }
}