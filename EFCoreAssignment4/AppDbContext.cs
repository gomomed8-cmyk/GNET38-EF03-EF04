using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFCoreAssignment4.Models;
using Microsoft.EntityFrameworkCore;
namespace EFCoreAssignment4
{
    internal class AppDbContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=BankSystem;Trusted_Connection=true;TrustServerCertificate=true;");
        }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }

        public DbSet<Account> Accounts { get; set; }

        public DbSet<Customer> Customers { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // one to one 
            modelBuilder.Entity<Manager>()
                .HasOne(m => m.Branch)
                .WithOne(b => b.Manager)
                .HasForeignKey<Branch>(b => b.ManagerId)
                .IsRequired();

            // one to many

            modelBuilder.Entity<Account>()
                .HasOne(a => a.Branch)
                .WithMany(b => b.Account)
                .HasForeignKey(a => a.BranchCode)
                .IsRequired();

            modelBuilder.Entity<Account>()
                .Property(a => a.CurrentBalance)
                .HasPrecision(18, 2);

            //one to many account transaction

            modelBuilder.Entity<Transaction>()
                .HasOne(t=>t.Account)
                .WithMany(a=>a.Transaction)
                .HasForeignKey(t=>t.AccountNumber)
                .IsRequired()
              .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Transaction>()
                .Property(t=>t.Amount)
                .HasPrecision(18, 2);

            // own account info   customer

            modelBuilder.Entity<Account>()
                .OwnsOne(c => c.AccountInfo);

            // many to many

            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Account)
                .WithMany(a => a.Customer);
        }
    }
}
