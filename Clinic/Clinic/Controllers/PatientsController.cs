using Clinic.Data;
using Clinic.DTOs;
using Clinic.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly DbClinicContext _context;

        public PatientsController(DbClinicContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Patients.AsNoTracking().ToListAsync();
            return Ok(list);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreatePatientDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Name is required.");

            var patient = new Patient
            {
                Name = dto.Name.Trim(),
                BirthDate = dto.BirthDate,
                Phone = dto.Phone
            };

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = patient.Id }, patient);
        }
    }
}
