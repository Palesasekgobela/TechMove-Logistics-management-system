using GLMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace GLMS.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ServiceRequestsController(
            IHttpClientFactory factory)
        {
            _httpClient =
                factory.CreateClient("GLMSApi");
        }

        public async Task<IActionResult> Index()
        {
            var requests =
                await _httpClient.GetFromJsonAsync<List<ServiceRequest>>(
                    "api/servicerequests");

            return View(requests);
        }

        public async Task<IActionResult> Details(int id)
        {
            var request =
                await _httpClient.GetFromJsonAsync<ServiceRequest>(
                    $"api/servicerequests/{id}");

            return View(request);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            ServiceRequest request)
        {
            var response =
                await _httpClient.PostAsJsonAsync(
                    "api/servicerequests",
                    request);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(request);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var request =
                await _httpClient.GetFromJsonAsync<ServiceRequest>(
                    $"api/servicerequests/{id}");

            return View(request);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ServiceRequest request)
        {
            var response =
                await _httpClient.PutAsJsonAsync(
                    $"api/servicerequests/{id}",
                    request);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(request);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var request =
                await _httpClient.GetFromJsonAsync<ServiceRequest>(
                    $"api/servicerequests/{id}");

            return View(request);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync(
                $"api/servicerequests/{id}");

            return RedirectToAction(nameof(Index));
        }
    }
}