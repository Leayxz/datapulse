using Microsoft.AspNetCore.Mvc;
using aplic.service;
namespace web.controller;

[ApiController]
[Route("api/v1/preco")]
public class CoingeckoController : ControllerBase {

      private readonly CoingeckoService _service;
      public CoingeckoController(CoingeckoService service) { _service = service; }


      [HttpGet("{moeda}")] public async Task<IActionResult> PrecoCoingecko(string moeda) {

            // SERVICE RESPONSAVEL PELA ROTA + VALIDACAO
            var resultado = await _service.ProcessarPrecoMoeda(moeda);
            if (resultado == null) { return StatusCode(404, new {msg = "Moeda não encontrada.", code = 404, timestamp = DateTime.UtcNow}); }

            return StatusCode(200, new {data = resultado, code = 200, timestamp = DateTime.UtcNow});
      }
}

// CONTROLLER ABSOLUTAMENTE MAGRO, EXCEPTIONS ESTOURAM ATE O MIDDLEWARE
// PODERIA VALIDAR SE O INPUT E VAZIO MAS SEREI DIDATICO
// PREFIRO SER EXPLICITO USANDO StatusCode() EM VEZ DE BadRequest() OU NotFound()