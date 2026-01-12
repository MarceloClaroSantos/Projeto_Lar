using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorContatos.Models
{
    public class Pessoa
    {
        // Construtor para iniciar a lista de telefones vazia
        public Pessoa()
        {
            Telefones = new Collection<Telefone>();
        }

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório")]
        [StringLength(100, MinimumLength = 3)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CPF é obrigatório")]
        public string Cpf { get; set; } = string.Empty;

        public DateTime DataNascimento { get; set; }

        public bool Ativo { get; set; } = true;

        // Relacionamento: Uma pessoa tem VÁRIOS telefones
        public ICollection<Telefone> Telefones { get; set; }
    }
}