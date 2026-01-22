using Microsoft.EntityFrameworkCore;
using aplic.interfaces;
using infra.dbconfig;
using infra.models;
namespace infra.db;

public class EFCoreDB : InterfaceDB {

      private readonly DataPulseDbContext _db;
      public EFCoreDB(DataPulseDbContext db) { _db = db; }

      public async Task SalvarMoedaCoingecko(string moeda, decimal valor) {
            _db.Add(new Moeda {Simbolo = moeda, Valor = valor});
            await _db.SaveChangesAsync();
      }
}

// CLASSE RESPONSAVEL PELAS OPERACOES RELACIONADAS AO DB
