using Microsoft.AspNetCore.Mvc;

namespace Health_Care_React_Core.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetDashboardStats()
        {
            var kpis = new
            {
                totalPatients = 120,
                totalDoctors = 15,
                totalAppointments = 300,
                totalRevenue = 50000
            };

            var patientTrend = new[]
            {
            new { month = "Jan", count = 20 },
            new { month = "Feb", count = 25 },
            new { month = "Mar", count = 30 }
        };

            var appointmentTrend = new[]
            {
            new { month = "Jan", count = 50 },
            new { month = "Feb", count = 70 },
            new { month = "Mar", count = 80 }
        };

            return Ok(new { kpis, patientTrend, appointmentTrend });
        }
    }

}
