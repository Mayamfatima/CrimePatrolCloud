using CrimePatrol.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace CrimePatrol.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;

        public AdminController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("API");
        }

        // =========================
        // USERS
        // =========================

        public async Task<IActionResult> ManageUsers()
        {
            var response = await _httpClient.GetAsync("api/admin/users");

            var data = await response.Content.ReadAsStringAsync();

            var users = JsonConvert.DeserializeObject<List<UserViewModel>>(data);

            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(int id)
        {
            var response = await _httpClient.GetAsync($"api/admin/user/{id}");

            if (!response.IsSuccessStatusCode)
            {
                TempData["error"] = "User not found";
                return RedirectToAction("ManageUsers");
            }

            var data = await response.Content.ReadAsStringAsync();

            var user = JsonConvert.DeserializeObject<UserViewModel>(data);

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> EditUser(UserViewModel model)
        {
            var dto = new
            {
                FullName = model.FullName,
                Email = model.Email,
                Role = model.Role
            };

            var json = JsonConvert.SerializeObject(dto);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(
                $"api/admin/user/{model.Id}",
                content
            );

            if (response.IsSuccessStatusCode)
                return RedirectToAction("ManageUsers");

            TempData["error"] = await response.Content.ReadAsStringAsync();
            return View(model);
        }

        public async Task<IActionResult> DeleteUser(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/admin/user/{id}");

            if (!response.IsSuccessStatusCode)
                TempData["error"] = "Delete failed";

            return RedirectToAction("ManageUsers");
        }

        // =========================
        // OFFICERS (same as users)
        // =========================

        public async Task<IActionResult> ManageOfficers()
        {
            var response = await _httpClient.GetAsync("api/admin/officers");

            var data = await response.Content.ReadAsStringAsync();

            var officers = JsonConvert.DeserializeObject<List<UserViewModel>>(data);

            return View(officers);
        }

        // =========================
        // REPORTS
        // =========================

        public async Task<IActionResult> ManageReports()
        {
            var response = await _httpClient.GetAsync("api/fir");

            var data = await response.Content.ReadAsStringAsync();

            var reports = JsonConvert.DeserializeObject<List<FIRReportViewModel>>(data);

            return View(reports);
        }

        public async Task<IActionResult> DeleteReport(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/admin/report/{id}");

            if (!response.IsSuccessStatusCode)
                TempData["error"] = "Delete failed";

            return RedirectToAction("ManageReports");
        }

        public IActionResult EditReport(int id)
        {
            return RedirectToAction("Edit", "FIR", new { id });
        }

        public async Task<IActionResult> FIRAnalytics()
        {
            var response =
                await _httpClient.GetAsync(
                    "api/fir/analytics/location");

            var data =
                await response.Content.ReadAsStringAsync();

            var result =
                JsonConvert.DeserializeObject
                <List<FIRLocationChartViewModel>>(data);

            return View(result);
        }
    }
}