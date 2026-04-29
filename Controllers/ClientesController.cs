using DriveNow.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text;
using System.Text.Json;

namespace DriveNow.MVC.Controllers
{
    public class ClientesController : Controller
    {
        private readonly HttpClient _apiClient;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly IWebHostEnvironment _environment;

        public ClientesController(IHttpClientFactory httpClientFactory, IWebHostEnvironment environment)
        {
            _apiClient = httpClientFactory.CreateClient("DriveNow.Api");
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _environment = environment;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult CriarCliente()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CriarCliente(ClienteView c)
        {
            if (!ModelState.IsValid) return View(c);

            if (c.FotoUpload != null)
            {
                string pastaImagens = Path.Combine(_environment.WebRootPath, "imagens", "clientes");

                if (!Directory.Exists(pastaImagens))
                    Directory.CreateDirectory(pastaImagens);

                string nomeArquivo = Guid.NewGuid().ToString() + "-" + c.FotoUpload.FileName;
                string caminhoCompleto = Path.Combine(pastaImagens, nomeArquivo);

                using (var fileStream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    await c.FotoUpload.CopyToAsync(fileStream);
                }
                c.FotoUrl = "/imagens/clientes" + nomeArquivo;
            }

            var content = new StringContent(JsonSerializer.Serialize(c), Encoding.UTF8, "application/json");

            var resp = await _apiClient.PostAsync("api/Clientes", content);

            if (resp.IsSuccessStatusCode) return RedirectToAction("CriarCliente");

            ModelState.AddModelError("", "Erro ao cadastrar o cliente");

            return View(c);
        }
    }
}
