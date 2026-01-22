namespace aplic.interfaces;

public interface InterfaceDB {
      Task SalvarMoedaCoingecko(string moeda, decimal valor);
}


public interface InterfaceCoingecko {
      Task<decimal?> CoingeckoPrecoMoeda(string moeda);
}
