using Microsoft.EntityFrameworkCore;
using infra.models;
namespace infra.dbconfig;

public class DataPulseDbContext : DbContext {

      // ESPECIFICA COLUNAS, TABELA E CONFIGURA DB
      public DbSet<Moeda> Moeda {get; set;}
      public DataPulseDbContext(DbContextOptions<DataPulseDbContext> options) : base(options) {}
}
