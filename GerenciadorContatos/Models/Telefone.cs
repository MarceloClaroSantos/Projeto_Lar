using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace GerenciadorContatos.Models
{
    public class Telefone
    {
        [Key]
        public int Id { get; set; } // Chave única do registro

        [Required]
        public string Tipo { get; set; } = string.Empty; // Residencial, Celular, etc.

        [Required]
        public string Numero { get; set; } = string.Empty; // Número com DDD

        // Chave Estrangeira (Foreign Key) para a tabela Pessoa
        [ForeignKey("Pessoa")]
        public int PessoaId { get; set; }

        // Propriedade de navegação (Ignorada no JSON para evitar loops)
        [JsonIgnore]
        public Pessoa? Pessoa { get; set; }
    }
}