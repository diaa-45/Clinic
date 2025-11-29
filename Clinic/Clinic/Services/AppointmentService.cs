
using Microsoft.EntityFrameworkCore;
using Clinic.Models;
using Clinic.Data;
using Clinic.DTOs;

namespace ClinicApi.Services
{
    public class AppointmentService
    {
        private readonly DbClinicContext _context;
        private const int VisitDurationMinutes = 30;

        public AppointmentService(DbClinicContext context)
        {
            _context = context;
        }

        // Get available slots for a doctor by date
        public async Task<List<TimeSpan>> GetFreeSlotsAsync(int doctorId, DateTime date)
        {
            var schedule = await _context.DoctorSchedules
                .Where(s => s.DoctorId == doctorId && s.DayOfWeek == date.DayOfWeek)
                .ToListAsync();

            if (!schedule.Any())
                return new List<TimeSpan>();

            var allSlots = new List<TimeSpan>();
            foreach (var shift in schedule)
            {
                for (var time = shift.StartTime;
                     time + TimeSpan.FromMinutes(VisitDurationMinutes) <= shift.EndTime;
                     time += TimeSpan.FromMinutes(VisitDurationMinutes))
                {
                    allSlots.Add(time);
                }
            }

            var bookedAppointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId
                         && a.AppointmentDate.Date == date.Date
                         && a.Status == "Active")
                .ToListAsync();

            var freeSlots = allSlots
                .Where(slot => !IsSlotBooked(slot, bookedAppointments))
                .OrderBy(x => x)
                .ToList();

            return freeSlots;
        }

        private bool IsSlotBooked(TimeSpan slotStart, List<Appointment> appointments)
        {
            var slotEnd = slotStart + TimeSpan.FromMinutes(VisitDurationMinutes);

            return appointments.Any(a =>
                slotStart < a.EndTime && a.StartTime < slotEnd);
        }

        // Book an appointment
        public async Task<(bool Success, string Error, Appointment Appointment)> CreateAppointmentAsync(CreateAppointmentDto dto)
        {
            var endTime = TimeSpan.Parse(dto.StartTime) + TimeSpan.FromMinutes(VisitDurationMinutes);

            
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                
                var freeSlots = await GetFreeSlotsAsync(dto.DoctorId, dto.AppointmentDate.Date);
                if (!freeSlots.Contains(TimeSpan.Parse( dto.StartTime)))
                {
                    return (false, "This time is not available", null);
                }

                
                var appointment = new Appointment
                {
                    PatientId = dto.PatientId,
                    DoctorId = dto.DoctorId,
                    AppointmentDate = dto.AppointmentDate.Date,
                    StartTime = TimeSpan.Parse(dto.StartTime),
                    EndTime = endTime,
                    Status = "Active"
                };

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return (true, null, appointment);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, ex.Message, null);
            }
        }
    }
}