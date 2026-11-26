namespace SplitSmart.Api.Models
{
    public class GroupMember
    {
        public int Id { get; set; }

        public int GroupId { get; set; }  // Foreign key to the Group entity
        public Group Group { get; set; } = null!;  // Navigation property to the Group entity

        public int UserId { get; set; }
        public User User { get; set; } = null!;  // Navigation property to the User entity
    }
}