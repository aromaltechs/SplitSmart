namespace SplitSmart.Api.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<GroupMember> Members { get; set; } = new(); // Navigation property to the GroupMember entity or shortcut
    }
}