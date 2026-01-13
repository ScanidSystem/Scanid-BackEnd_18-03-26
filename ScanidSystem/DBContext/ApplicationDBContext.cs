using Microsoft.EntityFrameworkCore;
using ScanidSystem.Models;

namespace ScanidSystem.DBContext
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
           : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        //public DbSet<EmailOtp> EmailOtps { get; set; }
        //public DbSet<LoginAudit> LoginAudits { get; set; }
        //public DbSet<ErrorLog> ErrorLogs { get; set; }
        //public DbSet<UserActivityAudit> UserActivityAudits { get; set; }
        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<User>(entity =>
            //{
            //    entity.HasKey(e => e.UserId);
            //    entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            //    entity.Property(e => e.RoleId).IsRequired().HasMaxLength(200);
            //});


        }
       

    }
}