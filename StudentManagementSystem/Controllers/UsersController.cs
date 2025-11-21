using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Json;
using StudentManagementSystem.Models; // ✅ Updated namespace

namespace StudentManagementSystem.Controllers
{
    public class UsersController : Controller
    {
        private readonly HttpClient _httpClient;

        public UsersController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("UserServices"); // ✅ Updated to match your backend alias
        }

        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("/api/usersapi");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var users = JsonConvert.DeserializeObject<List<User>>(json);
                return View(users);
            }
            return View(new List<User>());
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/usersapi", user);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(user);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var user = await _httpClient.GetFromJsonAsync<User>($"/api/usersapi/{id}");
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(User user)
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/usersapi/{user.UserId}", user);
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));
            return View(user);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _httpClient.GetFromJsonAsync<User>($"/api/usersapi/{id}");
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"/api/usersapi/{id}");
            return RedirectToAction(nameof(Index));
        }
        
        
        public async Task<IActionResult> Details(int id)
        {
            var user = await _httpClient.GetFromJsonAsync<User>($"/api/usersapi/{id}");
            if (user == null)
                return NotFound();

            return View(user); // This should return Details.cshtml
        }

    }
}

