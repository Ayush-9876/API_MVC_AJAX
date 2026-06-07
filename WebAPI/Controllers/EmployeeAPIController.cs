using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Models;
using WebAPI.Repository;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeAPIController : ControllerBase
    {
        private readonly EmployeeInterface _interface;
        public EmployeeAPIController(EmployeeInterface interfaces)
        {
            _interface = interfaces;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> GetAllemployee()
        {
            var getall = await _interface.getallemployee();
            return Ok(getall);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetemployeebyId(int Id)
        {
            var getwithId = await _interface.GetEmployeeById(Id);
            if (getwithId != null)
                return Ok(getwithId);
            else
                return NotFound();
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Createemployee(Employee employee)
        {
            if (ModelState.IsValid)
            {
                var createemployee = await _interface.CreateEmployee(employee);
                return CreatedAtAction(nameof(GetemployeebyId), new { id = employee.Id }, employee);
            }
            return BadRequest(new
            {
                Message = "Validation failed",
                Errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
            });
            
        }
    }
}
