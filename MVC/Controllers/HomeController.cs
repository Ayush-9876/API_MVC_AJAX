using Microsoft.AspNetCore.Mvc;
using Models;

namespace MVC.Controllers
{
    public class HomeController : Controller
    {


        private readonly HttpClient _httpClient;

        public HomeController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("WebAPI");
        }

        
        [HttpGet("")]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> getalldata()
        {
            var employees = await _httpClient.GetFromJsonAsync<List<Employee>>("api/EmployeeAPI/GetAllemployee");

            return View(employees);
        }
    }
}
