using DriveNow.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;
using System.Text.Json;

namespace DriveNow.MVC.Controllers
{
    public class VeiculosController : Controller
    {
        private readonly HttpClient _apiClient;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly IWebHostEnvironment _environment;

        public VeiculosController(IHttpClientFactory httpClientFactory, IWebHostEnvironment environment)
        {
            _apiClient = httpClientFactory.CreateClient("DriveNow.Api");
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _environment = environment;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> CriarVeiculo()
        {
            var respAgencias = await _apiClient.GetAsync("api/Agencias");
            var listAgencias = new List<Agencia>();
            if (respAgencias.IsSuccessStatusCode)
            {
                var json = await respAgencias.Content.ReadAsStringAsync();
                listAgencias = JsonSerializer.Deserialize<List<Agencia>>(json, _jsonOptions);
            }
            ViewBag.Agencias = new SelectList(listAgencias, "Id", "NomeFantasia");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CriarVeiculo(VeiculoView v)
        {
            if (!ModelState.IsValid) return View(v);

            if (v.FotoUpload != null)
            {
                string pastaImagens = Path.Combine(_environment.WebRootPath, "imagens", "veiculos");

                if (!Directory.Exists(pastaImagens))
                    Directory.CreateDirectory(pastaImagens);

                string nomeArquivo = Guid.NewGuid().ToString() + "-" + v.FotoUpload.FileName;
                string caminhoCompleto = Path.Combine(pastaImagens, nomeArquivo);

                using (var fileStream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    await v.FotoUpload.CopyToAsync(fileStream);
                }
                v.FotoUrl = "/imagens/veiculos" + nomeArquivo;
            }

            var content = new StringContent(JsonSerializer.Serialize(v), Encoding.UTF8, "application/json");

            var resp = await _apiClient.PostAsync("api/Veiculos", content);

            if (resp.IsSuccessStatusCode) return RedirectToAction("CriarVeiculo");

            ModelState.AddModelError("", "Erro ao cadastrar o Veiculo");

            return View(v);
        }
    }
}
