using CrimePatrol.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace CrimePatrol.Web.Controllers
{
    public class FIRController : Controller
    {
        private readonly HttpClient _httpClient;

        public FIRController(
            IHttpClientFactory factory)
        {
            _httpClient =
                factory.CreateClient("API");
        }

        // =====================================
        // CREATE FIR PAGE
        // =====================================

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // =====================================
        // SUBMIT FIR
        // =====================================

        [HttpPost]
        public async Task<IActionResult> Create(
            FIRReportViewModel model)
        {
            model.UserId =
                Convert.ToInt32(
                    HttpContext.Session
                    .GetString("UserId"));

            model.Status = "Pending";

            var jsonData =
                JsonConvert.SerializeObject(model);

            var content =
                new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PostAsync(
                    "api/fir",
                    content);

            if (response.IsSuccessStatusCode)
            {
                TempData["success"] =
                    "FIR Submitted Successfully";
            }
            else
            {
                var error =
                    await response.Content
                    .ReadAsStringAsync();

                TempData["error"] =
                    "Failed To Submit FIR";
            }

            return View();
        }

        // =====================================
        // ALL FIR CASES
        // =====================================

        [HttpGet]
        public async Task<IActionResult> AllCases()
        {
            var response =
                await _httpClient.GetAsync(
                    "api/fir");

            var data =
                await response.Content
                .ReadAsStringAsync();

            var reports =
                JsonConvert.DeserializeObject
                <List<FIRReportViewModel>>(data);

            return View(reports);
        }

        // =====================================
        // MY CASES
        // =====================================

        [HttpGet]
        public async Task<IActionResult> MyCases()
        {
            var response =
                await _httpClient.GetAsync(
                    "api/fir");

            var data =
                await response.Content
                .ReadAsStringAsync();

            var reports =
                JsonConvert.DeserializeObject
                <List<FIRReportViewModel>>(data);

            int userId =
                Convert.ToInt32(
                    HttpContext.Session
                    .GetString("UserId"));

            var myCases =
                reports.Where(x =>
                    x.UserId == userId)
                .ToList();

            return View(myCases);
        }

        // =====================================
        // EDIT FIR STATUS PAGE
        // =====================================

        [HttpGet]
        public async Task<IActionResult> Edit(
            int id)
        {
            var response =
                await _httpClient.GetAsync(
                    $"api/fir/{id}");

            var data =
                await response.Content
                .ReadAsStringAsync();

            var report =
                JsonConvert.DeserializeObject
                <FIRReportViewModel>(data);

            return View(report);
        }

        // =====================================
        // UPDATE FIR STATUS
        // =====================================

        [HttpPost]
        public async Task<IActionResult> Edit(
        FIRReportViewModel model)
        {
            var jsonData =
                JsonConvert.SerializeObject(model);

            var content =
                new StringContent(
                    jsonData,
                    Encoding.UTF8,
                    "application/json");

            var response =
                await _httpClient.PutAsync(
                    $"api/fir/{model.Id}",
                    content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(
                    "AllCases");
            }

            var error =
                await response.Content
                .ReadAsStringAsync();

            TempData["error"] = error;

            return View(model);
        }

        // =====================================
        // UPLOAD EVIDENCE PAGE
        // =====================================

        [HttpGet]
        public IActionResult UploadEvidence(int firId)
        {
            ViewBag.FIRId = firId;

            return View();
        }

        // =====================================
        // UPLOAD EVIDENCE
        // =====================================

        [HttpPost]
        public async Task<IActionResult> UploadEvidence(
        IFormFile file,
        int firId)
        {
            if (file == null || file.Length == 0)
            {
                TempData["error"] =
                    "Please select a file";

                ViewBag.FIRId = firId;

                return View();
            }

            using var form =
                new MultipartFormDataContent();

            using var stream =
                file.OpenReadStream();

            var fileContent =
                new StreamContent(stream);

            form.Add(
                fileContent,
                "file",
                file.FileName);

            // IMPORTANT
            form.Add(
                new StringContent(
                    firId.ToString()),
                "firId");

            var response =
                await _httpClient.PostAsync(
                    "api/evidence/upload",
                    form);

            if (response.IsSuccessStatusCode)
            {
                TempData["success"] =
                    "Evidence Uploaded Successfully";

                return RedirectToAction(
                    "AllCases");
            }

            var error =
                await response.Content
                .ReadAsStringAsync();

            TempData["error"] =
                error;

            ViewBag.FIRId = firId;

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> ViewEvidence(
        int firId)
        {
            var response =
                await _httpClient.GetAsync(
                    $"api/evidence/fir/{firId}");

            var data =
                await response.Content
                .ReadAsStringAsync();

            var evidence =
                JsonConvert.DeserializeObject
                <List<EvidenceFileViewModel>>(data);

            return View(evidence);
        }
    }
}