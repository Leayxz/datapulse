using aplic.interfaces;
namespace aplic.service;

public class CoingeckoService {
      private readonly InterfaceDB _db; InterfaceCoingecko _coingecko;
      public CoingeckoService(InterfaceDB db, InterfaceCoingecko coingecko) { _db = db; _coingecko = coingecko; }

      // UNICO SERVICO PARA A ROTA PROCESSAR MOEDA
      public async Task<DTOCoingecko?> ProcessarPrecoMoeda(string moeda) {

            // REQ PARA BUSCAR MOEDA + VALIDACAO 
            var valor = await _coingecko.CoingeckoPrecoMoeda(moeda);
            if (valor == null) { return null; }

            // PERSISTENCIA + RETORNO EM DTO
            await _db.SalvarMoedaCoingecko(moeda, valor.Value);
            return new DTOCoingecko(moeda, valor.Value);
      }
}

// PODERIA RETORNAR new {} AO FINAL, POREM DTOs TAMBEM RETORNAM OBJETOS, PERMITEM TIPAR, REUTILIZAR E TESTAR
