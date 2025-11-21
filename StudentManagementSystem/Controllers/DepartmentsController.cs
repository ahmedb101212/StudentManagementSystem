using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StudentManagementSystem.Models; // ✅ Update this namespace based on your new project

namespace StudentManagementSystem.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly HttpClient _httpClient;

        public DepartmentsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("StudentService1"); // ✅ Updated to your new backend service name
        }

        // GET: Departments
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("/api/departmentsapi");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var departments = JsonConvert.DeserializeObject<List<Department>>(json);
                return View(departments);
            }
            return View(new List<Department>());
        }

        // GET: Departments/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department department)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/departmentsapi", department);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }

        // GET: Departments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var response = await _httpClient.GetAsync($"/api/departmentsapi/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var department = JsonConvert.DeserializeObject<Department>(json);
                return View(department);
            }
            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Department department)
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/departmentsapi/{id}", department);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(department);
        }

        // GET: Departments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var response = await _httpClient.GetAsync($"/api/departmentsapi/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var department = JsonConvert.DeserializeObject<Department>(json);
                return View(department);
            }
            return NotFound();
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"/api/departmentsapi/{id}");
            return RedirectToAction(nameof(Index));
        }

        // GET: Departments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var response = await _httpClient.GetAsync($"/api/departmentsapi/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var department = JsonConvert.DeserializeObject<Department>(json);
            if (department == null)
                return NotFound();

            return View(department);
        }
    }
}
