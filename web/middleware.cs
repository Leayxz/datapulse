using System.Net;
namespace web.middleware;

public class MiddlewareException {
      private readonly RequestDelegate _next; ILogger<MiddlewareException> _logger;
      public MiddlewareException(RequestDelegate next, ILogger<MiddlewareException> logger) { _next = next; _logger = logger; }

      public async Task InvokeAsync(HttpContext context) {

            try { await _next(context); }

            catch (HttpRequestException erro) {
                  _logger.LogWarning("Erro ao buscar moeda na coingecko: {Mensagem}.", erro.Message);
                  context.Response.StatusCode = (int) (erro.StatusCode ?? HttpStatusCode.BadGateway);
                  await context.Response.WriteAsJsonAsync(new {msg = "Erro ao buscar moeda na coingecko.", code = (int) (erro.StatusCode ?? HttpStatusCode.BadGateway), timestamp = DateTime.UtcNow});
            }


            catch (Exception erro) {
                  _logger.LogError("Erro prioritário não tratado: {Mensagem}", erro.Message);
                  context.Response.StatusCode = 500;
                  await context.Response.WriteAsJsonAsync(new {msg = "Erro interno no servidor.", code = 500, timestamp = DateTime.UtcNow});
            }
      }
}

// MIDDLEWARE TRATANDO EXCEPTIONS DE TODO O SISTEMA
// ISSO AQUI + HEXAGONAL + DDD E SIMPLESMENTE ABSURDO, EU AMO ESSA PORA
