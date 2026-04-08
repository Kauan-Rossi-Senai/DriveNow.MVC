using DriveNow.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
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
        public async Task<IActionResult> CriarLocacao()
        {
            var respVeiculos = await _apiClient.GetAsync("api/Veiculos");
            var respClientes = await _apiClient.GetAsync("api/Clientes");
            var listVeiculos = new List<VeiculoView>();
            var listClientes = new List<ClienteView>();
            if (respVeiculos.IsSuccessStatusCode && respClientes.IsSuccessStatusCode)
            {
                var jsonVeiculos = await respVeiculos.Content.ReadAsStringAsync();
                var jsonClientes = await respClientes.Content.ReadAsStringAsync();
                listVeiculos = JsonSerializer.Deserialize<List<VeiculoView>>(jsonVeiculos, _jsonOptions);
                listClientes = JsonSerializer.Deserialize<List<ClienteView>>(jsonClientes, _jsonOptions);
            }
            ViewBag.Clientes = new SelectList(listClientes, "Id", "Nome");
            ViewBag.Veiculos = new SelectList(listVeiculos, "Id", "Modelo");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CriarLocacao(LocacaoView l)
        {
            if (!ModelState.IsValid) return View(l);

            var content = new StringContent(JsonSerializer.Serialize(l), Encoding.UTF8, "application/json");

            var resp = await _apiClient.PostAsync("api/Locacoes", content);

            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");

            ModelState.AddModelError("", "Erro ao cadastrar a Locação");

            return View(l);
        }
        public async Task<IActionResult> DeletarLocacao(int id)
        {
            var response = await _apiClient.GetAsync($"api/Locacoes/{id}");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var locacao = JsonSerializer.Deserialize<LocacaoView>(json, _jsonOptions);
                return View(locacao);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Deletar(int id)
        {
            var response = await _apiClient.DeleteAsync($"api/Locacoes/{id}");
            if (response.IsSuccessStatusCode) return RedirectToAction("Index");
            return RedirectToAction(nameof(DeletarLocacao), new { id });
        }
        public async Task<IActionResult> EditarLocacao(int id)
        {
            var response = await _apiClient.GetAsync($"api/Locacoes/{id}");
            if (response.IsSuccessStatusCode)
            {
                var respVeiculos = await _apiClient.GetAsync("api/Veiculos");
                var respClientes = await _apiClient.GetAsync("api/Clientes");
                var listVeiculos = new List<VeiculoView>();
                var listClientes = new List<ClienteView>();
                if (respVeiculos.IsSuccessStatusCode && respClientes.IsSuccessStatusCode)
                {
                    var jsonVeiculos = await respVeiculos.Content.ReadAsStringAsync();
                    var jsonClientes = await respClientes.Content.ReadAsStringAsync();
                    listVeiculos = JsonSerializer.Deserialize<List<VeiculoView>>(jsonVeiculos, _jsonOptions);
                    listClientes = JsonSerializer.Deserialize<List<ClienteView>>(jsonClientes, _jsonOptions);
                }
                ViewBag.Clientes = new SelectList(listClientes, "Id", "Nome");
                ViewBag.Veiculos = new SelectList(listVeiculos, "Id", "Modelo");
                var json = await response.Content.ReadAsStringAsync();
                var locacao = JsonSerializer.Deserialize<LocacaoView>(json, _jsonOptions);
                return View(locacao);
            }
            return NotFound();
        }
        [HttpPost]
        public async Task<IActionResult> EditarLocacao(LocacaoView l, int id)
        {
            if (!ModelState.IsValid) return View(l);
            if (id != l.Id) return BadRequest();

            var content = new StringContent(JsonSerializer.Serialize(l), Encoding.UTF8, "application/json");
            var resp = await _apiClient.PutAsync($"api/Locacoes/{id}", content);

            if (resp.IsSuccessStatusCode) return RedirectToAction("Index");
            ModelState.AddModelError("", "Erro ao atualizar a Locação");

            return View(l);
        }
    }
}

