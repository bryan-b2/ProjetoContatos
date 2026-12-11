
using System.Net.Http.Json;
using System.Text.Json;
using Contatos.Domain.Entites;
using Contato.Application.Interfaces;

namespace Contato.Infrastructure
{
    public class AgendaService : IContatoRepository
    {
        private readonly HttpClient _http;

        private static readonly JsonSerializerOptions _json = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public AgendaService()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(
                    "https://app-contatos-api-egacbdgyf8e8g5gg.brazilsouth-01.azurewebsites.net/")
            };
        }

        private static async Task GarantirSucesso(HttpResponseMessage resp)
        {
            if (resp.IsSuccessStatusCode)
                return;

            var erro = await resp.Content.ReadFromJsonAsync<ErroApi>(_json);

            throw new Exception(
                erro?.Erro ?? $"Erro HTTP {(int)resp.StatusCode}");
        }

        public async Task<List<Contact>> ListarAsync()
        {
            var resp = await _http.GetAsync("api/contatos");

            await GarantirSucesso(resp);

            return await resp.Content.ReadFromJsonAsync<List<Contact>>(_json)
                   ?? new List<Contact>();
        }

        public async Task<Contact> BuscarAsync(int id)
        {
            var resp = await _http.GetAsync($"api/contatos/{id}");

            await GarantirSucesso(resp);

            return (await resp.Content.ReadFromJsonAsync<Contact>(_json))!;
        }

        public async Task<Contact> CriarAsync(Contact contato)
        {
            var resp = await _http.PostAsJsonAsync("api/contatos", contato);

            await GarantirSucesso(resp);

            return (await resp.Content.ReadFromJsonAsync<Contact>(_json))!;
        }

        public async Task<Contact> AtualizarAsync(int id, Contact contato)
        {
            var resp = await _http.PutAsJsonAsync(
                $"api/contatos/{id}", contato);

            await GarantirSucesso(resp);

            return (await resp.Content.ReadFromJsonAsync<Contact>(_json))!;
        }

        public async Task ExcluirAsync(int id)
        {
            var resp = await _http.DeleteAsync($"api/contatos/{id}");

            await GarantirSucesso(resp);
        }
    }
}