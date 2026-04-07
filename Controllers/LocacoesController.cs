using DriveNow.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;
using System.Text.Json;

namespace DriveNow.MVC.Controllers
{
    public class LocacoesController : Controller
    {
        private readonly HttpClient _apiClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public LocacoesController(IHttpClientFactory httpClientFactory)
        {
            _apiClient = httpClientFactory.CreateClient("DriveNow.Api");
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }
        public async Task<IActionResult> Index()
        {
            var resp = await _apiClient.GetAsync("api/Locacoes");
            if (resp.IsSuccessStatusCode)
            {
                var json = await resp.Content.ReadAsStringAsync();
                var locacoes = JsonSerializer.Deserialize<List<LocacaoView>>(json, _jsonOptions);
                return View(locacoes);
            }

            return View(new List<LocacaoView>());
        }
    }
}
