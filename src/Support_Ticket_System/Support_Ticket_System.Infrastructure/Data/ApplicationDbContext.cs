using Microsoft.EntityFrameworkCore;
using Support_Ticket_System.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Support_Ticket_System.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketCategory> TicketCategories { get; set; }
        public DbSet<TicketStorage> TicketStorages { get; set; }
        public DbSet<TicketReply> TicketReplies { get; set; }
        public DbSet<TicketReplyStorage> TicketReplyStorages { get; set; }
        public DbSet<TicketAssignment> TicketAssignments { get; set; }
        public DbSet<TicketHistory> TicketHistories { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User Configurations
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Handle)
                .IsUnique();

            // Account -> User
            modelBuilder.Entity<Account>()
                .HasOne(a => a.User)
                .WithMany(u => u.Accounts)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // TicketCategory (Primary Key is Slug)
            modelBuilder.Entity<TicketCategory>()
                .HasKey(c => c.Slug);

            // Ticket -> User (Creator)
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.User)
                .WithMany(u => u.CreatedTickets)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket -> AssignedAgent (User)
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.AssignedAgent)
                .WithMany(u => u.AssignedTickets)
                .HasForeignKey(t => t.AgentAssignedTo)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket -> TicketCategory
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Category)
                .WithMany(c => c.Tickets)
                .HasForeignKey(t => t.CategorySlug)
                .OnDelete(DeleteBehavior.Restrict);

            // TicketStorage -> Ticket
            modelBuilder.Entity<TicketStorage>()
                .HasOne(ts => ts.Ticket)
                .WithMany(t => t.Storages)
                .HasForeignKey(ts => ts.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            // TicketReply -> Ticket
            modelBuilder.Entity<TicketReply>()
                .HasOne(tr => tr.Ticket)
                .WithMany(t => t.Replies)
                .HasForeignKey(tr => tr.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            // TicketReply -> User
            modelBuilder.Entity<TicketReply>()
                .HasOne(tr => tr.User)
                .WithMany(u => u.Replies)
                .HasForeignKey(tr => tr.RepliedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // TicketReplyStorage -> TicketReply
            modelBuilder.Entity<TicketReplyStorage>()
                .HasOne(trs => trs.Reply)
                .WithMany(tr => tr.Storages)
                .HasForeignKey(trs => trs.ReplyId)
                .OnDelete(DeleteBehavior.Cascade);

            // TicketHistory -> Ticket
            modelBuilder.Entity<TicketHistory>()
                .HasOne(th => th.Ticket)
                .WithMany(t => t.Histories)
                .HasForeignKey(th => th.TicketId)
                .OnDelete(DeleteBehavior.Cascade);

            // TicketHistory -> User (Actor)
            modelBuilder.Entity<TicketHistory>()
                .HasOne(th => th.Actor)
                .WithMany(u => u.TicketHistories)
                .HasForeignKey(th => th.ActorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket <-> Feedback (One-to-One)
            modelBuilder.Entity<Feedback>()
                .HasOne(f => f.Ticket)
                .WithOne(t => t.Feedback)
                .HasForeignKey<Feedback>(f => f.TicketId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
