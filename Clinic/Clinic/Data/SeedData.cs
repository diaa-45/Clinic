using System;
using System.Linq;
using Clinic.Data;
using Clinic.Models;

namespace ClinicApi.Data
{
    public static class SeedData
    {
        public static void Initialize(DbClinicContext context)
        {
            if (context.Doctors.Any()) return;

            var doctor1 = new Doctor { Name = "Dr Ali", Specialty = "General" };
            var doctor2 = new Doctor { Name = "Dr Soliman", Specialty = "Dental" };
            context.Doctors.AddRangeAsync(doctor1,doctor2);
            context.SaveChanges();

            var workingDays = new[] {
                DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday,
                DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Saturday
            };

            foreach (var day in workingDays)
            {
                context.DoctorSchedules.Add(new DoctorSchedule
                {
                    DoctorId = doctor1.Id,
                    DayOfWeek = day,
                    StartTime = new TimeSpan(16, 0, 0),
                    EndTime = new TimeSpan(20, 0, 0)
                });
                context.DoctorSchedules.Add(new DoctorSchedule
                {
                    DoctorId = doctor2.Id,
                    DayOfWeek = day,
                    StartTime = new TimeSpan(16, 0, 0),
                    EndTime = new TimeSpan(20, 0, 0)
                });
            }

            var patient = new Patient
            {
                Name = "Ahmed Hamada",
                BirthDate = new DateTime(2002, 9, 20),
                Phone = "01023456789"
            };
            context.Patients.Add(patient);
            context.SaveChanges();

            context.Appointments.Add(new Appointment
            {
                DoctorId = doctor1.Id,
                PatientId = patient.Id,
                AppointmentDate = DateTime.Today,
                StartTime = new TimeSpan(16, 30, 0),
                EndTime = new TimeSpan(17, 0, 0),
                Status = "Active"
            });

            context.SaveChanges();
        }
    }
}