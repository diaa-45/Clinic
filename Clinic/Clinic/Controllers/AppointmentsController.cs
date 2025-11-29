using Microsoft.AspNetCore.Mvc;
using ClinicApi.Services;
using Clinic.DTOs;
using Clinic.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly DbClinicContext _context;
        private readonly AppointmentService _appointmentService;

        public AppointmentsController(DbClinicContext context, AppointmentService appointmentService)
        {
            _context = context;
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int? doctorId, DateTime? date)
        {
            var query = _context.Appointments.AsQueryable();

            if (doctorId.HasValue) query = query.Where(a => a.DoctorId == doctorId.Value);
            if (date.HasValue) query = query.Where(a => a.AppointmentDate.Date == date.Value.Date);

            var list = await query
                .Select(a => new {
                    a.Id,
                    a.DoctorId,
                    a.PatientId,
                    AppointmentDate = a.AppointmentDate.Date,
                    StartTime = a.StartTime.ToString(@"hh\:mm"),
                    EndTime = a.EndTime.ToString(@"hh\:mm"),
                    a.Status
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/appointments/slots?doctorId=1&date=2025-11-30
        [HttpGet("slots")]
        public async Task<IActionResult> GetFreeSlots(int doctorId, DateTime date)
        {
            var slots = await _appointmentService.GetFreeSlotsAsync(doctorId, date.Date);
            var formatted = slots.Select(ts => ts.ToString(@"hh\:mm")).ToList();
            return Ok(formatted);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
        {
            // basic validation
            var doctor = await _context.Doctors.FindAsync(dto.DoctorId);
            if (doctor == null) return BadRequest("Doctor not found.");

            var patient = await _context.Patients.FindAsync(dto.PatientId);
            if (patient == null) return BadRequest("Patient not found.");

            var (success, error, appt) = await _appointmentService.CreateAppointmentAsync(dto);
            if (!success)
            {
                return Conflict(new { message = error ?? "Unable to create appointment." });
            }

            return CreatedAtAction(nameof(GetAll), new { id = appt!.Id }, new
            {
                appt.Id,
                appt.DoctorId,
                appt.PatientId,
                AppointmentDate = appt.AppointmentDate.Date,
                StartTime = appt.StartTime.ToString(@"hh\:mm"),
                EndTime = appt.EndTime.ToString(@"hh\:mm"),
                appt.Status
            });
        }
    }
}
