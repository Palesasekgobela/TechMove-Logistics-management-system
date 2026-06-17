using GLMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace GLMS.Controllers
{
    public class ContractsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ContractsController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("GLMSApi");
        }

        public async Task<IActionResult> Index(
            string? status,
            DateTime? startDate,
            DateTime? endDate)
        {
            var url =
                $"api/contracts?status={status}&startDate={startDate}&endDate={endDate}";

            var contracts =
                await _httpClient.GetFromJsonAsync<List<Contract>>(url);

            return View(contracts);
        }

        public async Task<IActionResult> Details(int id)
        {
            var contract =
                await _httpClient.GetFromJsonAsync<Contract>(
                    $"api/contracts/{id}");

            return View(contract);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contract contract)
        {
            var response =
                await _httpClient.PostAsJsonAsync(
                    "api/contracts",
                    contract);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(contract);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var contract =
                await _httpClient.GetFromJsonAsync<Contract>(
                    $"api/contracts/{id}");

            return View(contract);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Contract contract)
        {
            var response =
                await _httpClient.PutAsJsonAsync(
                    $"api/contracts/{id}",
                    contract);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(contract);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var contract =
                await _httpClient.GetFromJsonAsync<Contract>(
                    $"api/contracts/{id}");

            return View(contract);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync(
                $"api/contracts/{id}");

            return RedirectToAction(nameof(Index));
        }
    }
}