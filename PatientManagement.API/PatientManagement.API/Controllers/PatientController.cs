using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PatientManagement.API.Models;

namespace PatientManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientController : ControllerBase
    {
        [HttpPost]
        public IActionResult RegisterPatient(Patient patient)
        {
            return Ok(new
            {
                message = "Patient registered Successfully.",
                patient = patient

            });

        }

        [HttpPut("{id}")]
        public IActionResult UpdatePatient(int id, Patient patient)
        {
            if (id != patient.Id)
            {
                return BadRequest();
            }

            return Ok("Patient updated successfully");
        }

    }
}
