using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Diagnostics;

namespace StudentManagementSystem.Controllers // ✅ Updated namespace
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _clientFactory;

        public HomeController(ILogger<HomeController> logger, IHttpClientFactory clientFactory)
        {
            _logger = logger;
            _clientFactory = clientFactory;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("Dashboard")]
        public async Task<IActionResult> Dashboard(string searchTerm)
        {
            var token = HttpContext.Session.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            var client = _clientFactory.CreateClient("StudentService1"); // ✅ Using named backend service
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            int studentCount = 0;
            int departmentCount = 0;
            int todayPresent = 0;
            int pendingLeaves = 0;
            int maleCount = 0;
            int femaleCount = 0;
            List<JObject> students = new List<JObject>();

            try
            {
                async Task<int> GetIntValueAsync(string endpoint)
                {
                    var response = await client.GetAsync(endpoint);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        if (int.TryParse(content, out int value))
                            return value;
                    }
                    return 0;
                }

                async Task<List<JObject>> GetListAsync(string endpoint)
                {
                    var response = await client.GetAsync(endpoint);
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<List<JObject>>(content) ?? new List<JObject>();
                    }
                    return new List<JObject>();
                }

                // 📊 Fetch Stats
                studentCount = await GetIntValueAsync("/api/studentsapi/count");
                departmentCount = await GetIntValueAsync("/api/departmentsapi/count");
                todayPresent = await GetIntValueAsync("/api/attendancesapi/todaycount");
                pendingLeaves = await GetIntValueAsync("/api/leaverequestsapi/pendingcount");
                maleCount = await GetIntValueAsync("/api/studentsapi/malecount");
                femaleCount = await GetIntValueAsync("/api/studentsapi/femalecount");

                // 👥 Fetch Students
                students = await GetListAsync("/api/studentsapi");

                // 🔍 Search Filter
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    students = students
                        .Where(s => s["fullName"] != null && s["fullName"].ToString().ToLower().Contains(searchTerm.ToLower()))
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching data from StudentService1.");
            }

            // 📦 Pass to View
            ViewBag.StudentCount = studentCount;
            ViewBag.DepartmentCount = departmentCount;
            ViewBag.TodayPresent = todayPresent;
            ViewBag.PendingLeaves = pendingLeaves;
            ViewBag.MaleCount = maleCount;
            ViewBag.FemaleCount = femaleCount;
            ViewBag.Students = students;
            ViewBag.SearchTerm = searchTerm;

            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new Models.ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
