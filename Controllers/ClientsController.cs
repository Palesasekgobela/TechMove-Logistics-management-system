using GLMS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace GLMS.Controllers
{
    public class ClientsController : Controller
    {
        private readonly HttpClient _httpClient;

        public ClientsController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("GLMSApi");
        }

        public async Task<IActionResult> Index()
        {
            var clients =
                await _httpClient.GetFromJsonAsync<List<Client>>(
                    "api/clients");

            return View(clients);
        }

        public async Task<IActionResult> Details(int id)
        {
            var client =
                await _httpClient.GetFromJsonAsync<Client>(
                    $"api/clients/{id}");

            return View(client);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Client client)
        {
            var response =
                await _httpClient.PostAsJsonAsync(
                    "api/clients",
                    client);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(client);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var client =
                await _httpClient.GetFromJsonAsync<Client>(
                    $"api/clients/{id}");

            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Client client)
        {
            var response =
                await _httpClient.PutAsJsonAsync(
                    $"api/clients/{id}",
                    client);

            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            return View(client);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var client =
                await _httpClient.GetFromJsonAsync<Client>(
                    $"api/clients/{id}");

            return View(client);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync(
                $"api/clients/{id}");

            return RedirectToAction(nameof(Index));
        }
    }
}