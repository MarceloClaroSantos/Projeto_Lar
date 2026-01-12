using System.ComponentModel.DataAnnotations;

namespace GerenciadorContatos.Web.Models
{
    // Adicionamos IValidatableObject para criar regras personalizadas
    public class Telefone : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Tipo é obrigatório")]
        public string Tipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O Número é obrigatório")]
        public string Numero { get; set; } = string.Empty;

        public int PessoaId { get; set; }

        public string NumeroFormatado
        {
            get
            {
                if (string.IsNullOrEmpty(Numero)) return "";
                var digitos = new string(Numero.Where(char.IsDigit).ToArray());

                if (digitos.Length == 11) return long.Parse(digitos).ToString(@"(00) 00000-0000");
                if (digitos.Length == 10) return long.Parse(digitos).ToString(@"(00) 0000-0000");

                return Numero;
            }
        }

        // Aqui acontece a mágica da validação
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var digitos = new string(Numero.Where(char.IsDigit).ToArray());

            if (Tipo == "Celular")
            {
                if (digitos.Length != 11)
                {
                    yield return new ValidationResult(
                        "Celular deve ter 11 dígitos (DDD + 9 + número).", 
                        new[] { nameof(Numero) });
                }
            }
            else if (Tipo == "Residencial" || Tipo == "Comercial")
            {
                if (digitos.Length != 10)
                {
                    yield return new ValidationResult(
                        "Telefone fixo deve ter 10 dígitos (DDD + número).", 
                        new[] { nameof(Numero) });
                }
            }
        }
    }
}