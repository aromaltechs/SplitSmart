using Microsoft.EntityFrameworkCore;
using SplitSmart.Api.Models;

namespace SplitSmart.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Group> Groups => Set<Group>();
        public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
        public DbSet<Expense> Expenses => Set<Expense>();
        public DbSet<ExpenseSplit> ExpenseSplits => Set<ExpenseSplit>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Rule 1: no two users can share an email
            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(256);  // Set a maximum length for the email property
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Rule 2: money has exactly 2 decimal places
            modelBuilder.Entity<Expense>()
                .Property(e => e.Amount)
                .HasPrecision(18, 2);  // Set precision for the amount property
            modelBuilder.Entity<ExpenseSplit>()
                .Property(s => s.ShareAmount)
                .HasPrecision(18, 2);  // Set precision for the share amount property

            // Rule 3: deleting a user must not silently delete expenses and shares
            modelBuilder.Entity<Expense>()
                .HasOne(e => e.PaidByUser)
                .WithMany()
                .HasForeignKey(e => e.PaidByUserId)
                .OnDelete(DeleteBehavior.Restrict);  // Prevent deletion of users if they are referenced in Expense
            modelBuilder.Entity<ExpenseSplit>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Restrict);  // Prevent deletion of users if they are referenced in ExpenseSplit
        }
    }
}