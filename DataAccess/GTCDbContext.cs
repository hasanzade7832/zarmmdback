using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DM.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using DM;

namespace DataAccess
{
    public class GTCDbContext(DbContextOptions<GTCDbContext> options) : DbContext(options)
    {

        private static readonly JObject o1 = JObject.Parse(File.ReadAllText("appsettings.json"));
        public static string ConectionString = o1["ConnectionStrings"]!["GTCDbContext"]!.ToString();

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<Transaction>()
        //        .HasOne(t => t.SellOrder)
        //        .WithMany()
        //        .HasForeignKey(t => t.SellOrderID)
        //        .OnDelete(DeleteBehavior.NoAction);

        //    modelBuilder.Entity<Transaction>()
        //        .HasOne(t => t.BuyOrder)
        //        .WithMany()
        //        .HasForeignKey(t => t.BuyOrderID)
        //        .OnDelete(DeleteBehavior.NoAction);

        //    modelBuilder.Entity<TicketMessage>()
        //        .HasOne(tm => tm.ReferenceMessage)
        //        .WithMany() // Self-referencing
        //        .HasForeignKey(tm => tm.ReferenceMessageID)
        //        .OnDelete(DeleteBehavior.NoAction);

        //        modelBuilder.Entity<TicketMessage>()
        //        .HasOne(tm => tm.CreatedBy)
        //        .WithMany()
        //        .HasForeignKey(tm => tm.CreatedByID);
        //}

        public DbSet<User> User { get; set; } = default!;
        public DbSet<UserCard> UserCard { get; set; } = default!;
        public DbSet<MoneyTransaction> MoneyTransaction { get; set; } = default!;
        public DbSet<Order> Order { get; set; } = default!;
        public DbSet<Stock> Stock { get; set; } = default!;
        public DbSet<Ticket> Ticket { get; set; } = default!;
        public DbSet<TicketMessage> TicketMessage { get; set; } = default!;
        public DbSet<Transaction> Transaction { get; set; } = default!;
        public DbSet<UserFinancial> UserFinancial { get; set; } = default!;
        public DbSet<UserPortfolio> UserPortfolio { get; set; } = default!;
        public DbSet<UserProfile> UserProfile { get; set; } = default!;
        public DbSet<AppSetting> AppSetting { get; set; } = default!;
        public DbSet<Store> Store { get; set; } = default!;
        public DbSet<StockPriceSource> StockPriceSource { get; set; } = default!;
        public DbSet<Group> Group { get; set; } = default!;
    }
}
