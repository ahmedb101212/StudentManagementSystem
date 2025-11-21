using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    public class AttendancesController : Controller
    {
        private readonly HttpClient _httpClient;

        public AttendancesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("StudentService1"); // 👈 StudentService1 is your microservice name
        }

        // GET: Attendances
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("/api/attendancesapi");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var attendances = JsonConvert.DeserializeObject<List<Attendance>>(json);
                return View(attendances);
            }
            return View(new List<Attendance>());
        }

        // GET: Attendances/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var response = await _httpClient.GetAsync($"/api/attendancesapi/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var attendance = JsonConvert.DeserializeObject<Attendance>(json);
                return View(attendance);
            }
            return NotFound();
        }

        // GET: Attendances/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Attendances/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Attendance attendance)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/attendancesapi", attendance);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(attendance);
        }

        // GET: Attendances/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var response = await _httpClient.GetAsync($"/api/attendancesapi/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var attendance = JsonConvert.DeserializeObject<Attendance>(json);
                return View(attendance);
            }
            return NotFound();
        }

        // POST: Attendances/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Attendance attendance)
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/attendancesapi/{id}", attendance);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(attendance);
        }

        // GET: Attendances/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var response = await _httpClient.GetAsync($"/api/attendancesapi/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var attendance = JsonConvert.DeserializeObject<Attendance>(json);
                return View(attendance);
            }
            return NotFound();
        }

        // POST: Attendances/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"/api/attendancesapi/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return RedirectToAction(nameof(Index));
        }
    }
}
