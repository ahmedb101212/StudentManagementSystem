using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using StudentManagementSystem.Models; // ✅ Updated namespace

namespace StudentManagementSystem.Controllers // ✅ Updated namespace
{
    public class LeaveRequestsController : Controller
    {
        private readonly HttpClient _httpClient;

        public LeaveRequestsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("StudentService1"); // ✅ Updated backend service name
        }

        // GET: LeaveRequests
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("/api/leaverequestsapi");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var leaves = JsonConvert.DeserializeObject<List<LeaveRequest>>(json);
                return View(leaves);
            }
            return View(new List<LeaveRequest>());
        }

        // GET: LeaveRequests/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LeaveRequest leaveRequest)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/leaverequestsapi", leaveRequest);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(leaveRequest);
        }

        // GET: LeaveRequests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            var response = await _httpClient.GetAsync($"/api/leaverequestsapi/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var leaveRequest = JsonConvert.DeserializeObject<LeaveRequest>(json);
                return View(leaveRequest);
            }
            return NotFound();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LeaveRequest leaveRequest)
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/leaverequestsapi/{id}", leaveRequest);
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(leaveRequest);
        }

        // GET: LeaveRequests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            var response = await _httpClient.GetAsync($"/api/leaverequestsapi/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var leaveRequest = JsonConvert.DeserializeObject<LeaveRequest>(json);
                return View(leaveRequest);
            }
            return NotFound();
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"/api/leaverequestsapi/{id}");
            return RedirectToAction(nameof(Index));
        }

        // GET: LeaveRequests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var response = await _httpClient.GetAsync($"/api/leaverequestsapi/{id}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var leaveRequest = JsonConvert.DeserializeObject<LeaveRequest>(json);
            if (leaveRequest == null)
                return NotFound();

            return View(leaveRequest);
        }
    }
}
