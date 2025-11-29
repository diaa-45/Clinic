using Clinic.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Clinic.Data
{
    public class DbClinicContext : DbContext
    {
        public DbClinicContext(DbContextOptions<DbClinicContext> options) : base(options) { }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<DoctorSchedule> DoctorSchedules { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>(b =>
            {
                b.HasMany(d => d.Schedules).WithOne(s => s.Doctor).HasForeignKey(s => s.DoctorId).OnDelete(DeleteBehavior.Cascade);
                b.HasMany(d => d.Appointments).WithOne(a => a.Doctor).HasForeignKey(a => a.DoctorId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Patient>(b =>
            {
                b.HasMany(p => p.Appointments).WithOne(a => a.Patient).HasForeignKey(a => a.PatientId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<DoctorSchedule>(b =>
            {
                b.Property(s => s.DayOfWeek).HasConversion<int>();
            });

            
            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.DoctorId, a.AppointmentDate });

            modelBuilder.Entity<Appointment>()
                .HasIndex(a => new { a.DoctorId, a.AppointmentDate, a.StartTime })
                .IsUnique(false);
        }
    }
}
