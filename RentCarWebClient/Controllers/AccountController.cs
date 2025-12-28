using Microsoft.AspNetCore.Mvc;
using RentCar.WebClient.Models.LoginModels;
using RentCarWebClient.Models;
using System.Net.Http.Json;

namespace RentCar.WebClient.Controllers;

public class AccountController : Controller
{
    private readonly HttpClient _httpClient;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("RentCarApi");
    }

    // LOGIN 

    [HttpGet]
    public IActionResult Login()
    {
        if (HttpContext.Session.GetString("UserName") != null)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var response = await _httpClient.PostAsJsonAsync(
            "api/account/login",
            model
        );

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError("", "Username atau password salah");
            return View(model);
        }

        var result = await response.Content
            .ReadFromJsonAsync<LoginResponse>();

        HttpContext.Session.SetString("UserId", result!.CustomerId.ToString());
        HttpContext.Session.SetString("UserName", result.Name);
        HttpContext.Session.SetString("UserEmail", result.Email);

        return RedirectToAction("Index", "Home");
    }

    // REGISTER

    [HttpGet]
    public IActionResult Register()
    {
        if (HttpContext.Session.GetString("UserName") != null)
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError(
                "ConfirmPassword",
                "Password dan Re-Password tidak sama"
            );
            return View(model);
        }

        var registerResponse = await _httpClient.PostAsJsonAsync(
            "api/account/register",
            model
        );

        if (!registerResponse.IsSuccessStatusCode)
        {
            var json = await registerResponse.Content.ReadAsStringAsync();

            try
            {
                var doc = System.Text.Json.JsonDocument.Parse(json);

                if (doc.RootElement.TryGetProperty("errors", out var errors))
                {
                    foreach (var field in errors.EnumerateObject())
                    {
                        var message = field.Value[0].GetString();
                        ModelState.AddModelError(field.Name, message!);
                    }
                }
                else
                {
                    if (json.Contains("Email"))
                        ModelState.AddModelError("Email", json);
                    else if (json.Contains("Nomor") || json.Contains("Phone"))
                        ModelState.AddModelError("PhoneNumber", json);
                    else
                        ModelState.AddModelError("", json);
                }
            }
            catch
            {
                ModelState.AddModelError("", json);
            }

            return View(model);
        }

        // Auto-login after register
        var loginResponse = await _httpClient.PostAsJsonAsync(
            "api/account/login",
            new LoginViewModel
            {
                Email = model.Email,
                Password = model.Password
            }
        );

        if (!loginResponse.IsSuccessStatusCode)
        {
            ModelState.AddModelError(
                "",
                "Registrasi berhasil, tetapi login gagal"
            );
            return View(model);
        }

        var result = await loginResponse.Content
            .ReadFromJsonAsync<LoginResponse>();

        HttpContext.Session.SetString("UserId", result!.CustomerId.ToString());
        HttpContext.Session.SetString("UserName", result.Name);
        HttpContext.Session.SetString("UserEmail", result.Email);

        return RedirectToAction("Index", "Home");
    }

    //  LOGOUT 

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
