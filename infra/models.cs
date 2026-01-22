using System.ComponentModel.DataAnnotations;
namespace infra.models;

public class Moeda {

      [Key]
      public int Id {get; set;}

      [Required]
      public string? Simbolo {get; set;}

      public decimal Valor {get; set;}
}

// DEFINICAO DOS DADOS E MODELAGEM DA TABELA