using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Json;
using StudentManagementSystem.Models; // ✅ Ensure this matches your actual namespace

namespace StudentManagementSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("UserServices"); // ✅ Make sure this matches your backend alias
        }

        public IActionResult Login() => View();

        public IActionResult Signup() => View();

        [HttpPost]
        public async Task<IActionResult> Login(Login model)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/authapi/login", model);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result != null && !string.IsNullOrEmpty(result.Token))
                {
                    // ✅ Store JWT and user info in session
                    HttpContext.Session.SetString("JWTToken", result.Token);
                    HttpContext.Session.SetString("UserRole", result.Role);
                    HttpContext.Session.SetString("UserId", result.UserId.ToString());
                    HttpContext.Session.SetString("UserName", result.UserName ?? "Unknown");

                    // ✅ Redirect to HomeController's Dashboard action
                    return RedirectToAction("Dashboard", "Home");
                }
            }

            ViewBag.Error = "Login failed. Please check credentials.";
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Signup(SignUp model)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/authapi/signup", model);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Signup failed.");
            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
