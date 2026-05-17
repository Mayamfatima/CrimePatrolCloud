using CrimePatrol.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace CrimePatrol.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("API");
        }

        // =========================
        // REGISTER
        // =========================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var jsonData = JsonConvert.SerializeObject(model);

            var content = new StringContent(
                jsonData,
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("api/auth/register", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Login");
            }

            var error = await response.Content.ReadAsStringAsync();
            TempData["error"] = $"Registration Failed: {error}";

            return View(model);
        }

        // =========================
        // LOGIN
        // =========================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var jsonData = JsonConvert.SerializeObject(model);

            var content = new StringContent(
                jsonData,
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("api/auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["error"] = $"Invalid Login: {error}";
                return View(model);
            }

            HttpContext.Session.SetString(
                "Email",
             model.Email);

            return RedirectToAction("VerifyOTP");
        }

        // =========================
        // VERIFY OTP
        // =========================

        [HttpGet]
        public IActionResult VerifyOTP()
        {
            VerifyOTPViewModel model =
                new VerifyOTPViewModel();

            model.Email =
                HttpContext.Session.GetString(
                    "Email");

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOTP(VerifyOTPViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var jsonData = JsonConvert.SerializeObject(model);

            var content = new StringContent(
                jsonData,
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("api/auth/verify-otp", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                TempData["error"] = $"Invalid OTP: {error}";
                return View(model);
            }

            var data = await response.Content.ReadAsStringAsync();

            var user = JsonConvert.DeserializeObject<AuthResponse>(data);

            if (user == null)
            {
                TempData["error"] = "Invalid response from server";
                return View(model);
            }

            HttpContext.Session.SetString("UserId", user.Id);
            HttpContext.Session.SetString("FullName", user.FullName);
            HttpContext.Session.SetString("Role", user.Role);

            if (user.Role == "Admin")
                return RedirectToAction("Admin", "Dashboard");

            if (user.Role == "Officer")
                return RedirectToAction("Officer", "Dashboard");

            return RedirectToAction("Citizen", "Dashboard");
        }

            // =========================
            // LOGOUT
            // =========================
            public IActionResult Logout()
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login");
            }
    }
}