using Microsoft.EntityFrameworkCore;
using wprawka1_1.Models;

namespace wprawka1_1.Data
{
    public class Db : DbContext
    {
        public Db(DbContextOptions<Db> options) : base(options)
        {
        }

        public DbSet<Event> Event { get; set; }
        public DbSet<Ticket> Ticket { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<TicketUser> TicketUser { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TicketUser>()
                .HasKey(tu => new { tu.TicketId, tu.UserId });

            base.OnModelCreating(modelBuilder);
        }
    }
}

//tabela posrednai dajemy info , PK to ticketid i eventid