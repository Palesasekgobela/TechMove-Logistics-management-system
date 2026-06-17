using GLMS.Services;
using Microsoft.AspNetCore.Mvc;

public class AuthController : Controller
{
    private readonly IHttpClientFactory _factory;

    public AuthController(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var client = _factory.CreateClient("GLMSApi");

        var response = await client.PostAsJsonAsync("api/auth/login", new
        {
            Username = username,
            Password = password
        });

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Invalid login";
            return View();
        }

        var result = await response.Content.ReadFromJsonAsync<dynamic>();

        TokenService.Token = result.token;

        return RedirectToAction("Index", "Contracts");
    }
}