using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        //GET : BaseUrl/api/Doctors
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
            => Ok(await _doctorService.GetAllAsync(ct));

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //GET : BaseUrl/api/Doctors/id
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetByIdAsync(id, ct);
            return doctor is null ? NotFound() : Ok(doctor);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        //POST : BaseUrl/api/Doctors
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto dto, CancellationToken ct)
        {
            try
            {
                var doctor = await _doctorService.CreateAsync(dto, ct);
                return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
            }
            catch (DbUpdateException)
            {
                return Problem(detail: "Duplicate email/phone, or the clinic does not exist.", statusCode: StatusCodes.Status409Conflict);
            }
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        //PUT : BaseUrl/api/Doctors/id
        public async Task<IActionResult> Update(int id, UpdateDoctorDto dto, CancellationToken ct)
        {
            try
            {
                return await _doctorService.UpdateAsync(id, dto, ct) ? NoContent() : NotFound();
            }
            catch (DbUpdateException)
            {
                return Problem(detail: "Duplicate email/phone, or the clinic does not exist.", statusCode: StatusCodes.Status409Conflict);
            }
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //DELETE : BaseUrl/api/Doctors/id
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            return await _doctorService.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }
    }
}
