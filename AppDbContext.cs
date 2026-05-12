using Microsoft.EntityFrameworkCore;
using ExpenceAPI.Models;
using System.Collections.Generic;


namespace ExpenceAPI
{
    public class AppDbContext : DbContext
    {
       

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
         modelBuilder.Entity<Expense>()
                 .Property(e => e.Category)
    .HasConversion<string>();
                modelBuilder.Entity<Expense>()
                .Property(e => e.Amount)
                .HasPrecision(18, 2);

        }
        public DbSet<Expense> Expenses { get; set; }

        public DbSet<QualityCheck> QualityChecks { get; set; }
        //   public DbSet<Expense> DailyExpenses { get; set; }
    }

}
