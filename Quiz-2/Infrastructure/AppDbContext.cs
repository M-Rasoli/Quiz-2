using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Quiz_2.Entities;

namespace Quiz_2.Infrastructure
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-I05OKD5\SQLEXPRESS;Database=BankSystem;Integrated Security=true;TrustServerCertificate=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Card>().HasKey(x => x.CardNumber);
            modelBuilder.Entity<Transaction>().HasKey(x => x.TransactionId);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.SourceCard)
                .WithMany(c => c.SourceTransactions)
                .HasForeignKey(t => t.SourceCardNumber)   
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.DestinationCard)
                .WithMany(c => c.DestinationTransactions)
                .HasForeignKey(t => t.DestinationCardNumber) 
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Card>()
                .HasData(new List<Card>()
                {
                    new Card() {CardNumber = "6219861911221122", HolderName = "Mohammad" ,Password = "123", Balance = 200,IsActive = true},
                    new Card() {CardNumber = "6219861933443344", HolderName = "Mahdi" ,Password = "123", Balance = 100,IsActive = true}
                });
        }

        public DbSet<Card> Cards { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}
