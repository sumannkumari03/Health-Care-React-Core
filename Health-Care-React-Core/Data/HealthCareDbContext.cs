using Health_Care_React_Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Health_Care_React_Core.Data
{
    public class HealthCareDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Invoice> Invoices { get; set; }

        public HealthCareDbContext(DbContextOptions<HealthCareDbContext> options)
            : base(options)
        {
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<User>()
        //        .HasIndex(u => u.Email)
        //        .IsUnique();

        //    modelBuilder.Entity<Doctor>()
        //        .HasOne(d => d.User)
        //        .WithMany()
        //        .HasForeignKey(d => d.UserId)
        //        .OnDelete(DeleteBehavior.Cascade);

        //    //modelBuilder.Entity<Patient>()
        //    //    .HasOne(p => p.User)
        //    //    .WithMany()
        //    //    .HasForeignKey(p => p.UserId)
        //    //    .OnDelete(DeleteBehavior.SetNull);
        //}
    }

}
