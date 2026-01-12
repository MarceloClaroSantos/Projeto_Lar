using System.ComponentModel.DataAnnotations;

namespace GerenciadorContatos.Web.Models
{
    public class Pessoa
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "O nome é obrigatório")]
        public string Nome { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "O CPF é obrigatório")]
        [Cpf]
        public string Cpf { get; set; } = string.Empty;
        
        public DateTime DataNascimento { get; set; } = DateTime.Today;
        
        public bool Ativo { get; set; } = true;
        
        // Inicializa a lista para não dar erro se vier vazia
        public List<Telefone> Telefones { get; set; } = new List<Telefone>();

        public string CpfFormatado
        {
            get
            {
                if (string.IsNullOrEmpty(Cpf)) return "";
                
                // Remove sujeira
                var apenasDigitos = new string(Cpf.Where(char.IsDigit).ToArray());

                if (apenasDigitos.Length == 11)
                {
                    return Convert.ToUInt64(apenasDigitos).ToString(@"000\.000\.000\-00");
                }
                
                return Cpf;
            }
        }
    } // Fim da classe
}