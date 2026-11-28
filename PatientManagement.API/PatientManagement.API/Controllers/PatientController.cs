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

    }
}
