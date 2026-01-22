using System.Net.Http;
using System.Text.Json;
using aplic.interfaces;
namespace infra.coingecko;

public class Coingecko : InterfaceCoingecko {

      private readonly HttpClient _http;
      public Coingecko(HttpClient http) { _http = http; }

      public async Task<decimal?> CoingeckoPrecoMoeda(string moeda) {

            // REQ HTTP + VALIDACAO
            var resposta = await _http.GetAsync($"https://api.coingecko.com/api/v3/simple/price?ids={moeda}&vs_currencies=usd");
            if (!resposta.IsSuccessStatusCode) { throw new HttpRequestException($"{(int) resposta.StatusCode} | {resposta.ReasonPhrase} | {DateTime.UtcNow}", null, resposta.StatusCode); }

            // JSON + VALIDACAO
            var json = await resposta.Content.ReadAsStringAsync();
            var dados = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, decimal>>>(json);
            if (dados == null || !dados.ContainsKey(moeda)) { return null; }

            return dados[moeda]["usd"];
      }
}

// INFRA APENAS CUMPRE SEU PAPEL DE RETORNAR DADOS
// EXCEPTIONS CUSTAM CARO, NAO DEVEM FAZER PAPEL DE VALIDACAO
// RETORNAR MAIS DADOS PARA O SERVICE EM TUPLA NAO SERIA PROBLEMA, MAS O IDEAL E DTO
