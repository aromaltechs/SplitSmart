namespace SplitSmart.Api.Models
{
    public class Expense
    {
        public int Id { get; set; }

        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;

        public int PaidByUserId { get; set; }
        public User PaidByUser { get; set; } = null!;

        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }  //decimal for money
        public DateTime Date { get; set; } = DateTime.UtcNow;

        public List<ExpenseSplit> Splits { get; set; } = new();
    }
}