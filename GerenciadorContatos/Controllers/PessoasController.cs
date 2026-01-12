using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GerenciadorContatos.Data;
using GerenciadorContatos.Models;

namespace GerenciadorContatos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PessoasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PessoasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Pessoas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pessoa>>> GetPessoas()
        {
            return await _context.Pessoas
                                 .Include(p => p.Telefones)
                                 .ToListAsync();
        }

        // GET: api/Pessoas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Pessoa>> GetPessoa(int id)
        {
            var pessoa = await _context.Pessoas
                                       .Include(p => p.Telefones)
                                       .FirstOrDefaultAsync(p => p.Id == id);

            if (pessoa == null)
            {
                return NotFound();
            }

            return pessoa;
        }

        // POST: api/Pessoas
        [HttpPost]
        public async Task<ActionResult<Pessoa>> PostPessoa(Pessoa pessoa)
        {
            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPessoa", new { id = pessoa.Id }, pessoa);
        }

        // PUT: api/Pessoas/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPessoa(int id, Pessoa pessoa)
        {
            if (id != pessoa.Id)
            {
                return BadRequest("O ID da URL difere do ID do corpo da requisição.");
            }

            // 1. Busca a pessoa no banco INCLUINDO os telefones atuais
            var pessoaBanco = await _context.Pessoas
                                            .Include(p => p.Telefones)
                                            .FirstOrDefaultAsync(p => p.Id == id);

            if (pessoaBanco == null)
            {
                return NotFound();
            }

            // 2. Atualiza os dados simples da Pessoa
            pessoaBanco.Nome = pessoa.Nome;
            pessoaBanco.Cpf = pessoa.Cpf;
            pessoaBanco.DataNascimento = pessoa.DataNascimento;
            pessoaBanco.Ativo = pessoa.Ativo;

            // 3. Atualiza os Telefones (Estratégia: Limpar e Recriar)
            // Isso resolve o problema de saber qual telefone foi editado/excluído/criado.
            // Removemos todos os antigos...
            pessoaBanco.Telefones.Clear();

            // ... e adicionamos os que vieram da tela
            foreach (var tel in pessoa.Telefones)
            {
                // Criamos um novo objeto para garantir que o EF entenda como inserção
                pessoaBanco.Telefones.Add(new Telefone
                {
                    Tipo = tel.Tipo,
                    Numero = tel.Numero,
                    PessoaId = id // Garante o vínculo
                });
            }

            try
            {
                // O Entity Framework percebe as mudanças e gera o SQL correto
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PessoaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Pessoas/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePessoa(int id)
        {
            var pessoa = await _context.Pessoas.FindAsync(id);
            if (pessoa == null)
            {
                return NotFound();
            }

            _context.Pessoas.Remove(pessoa);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PessoaExists(int id)
        {
            return _context.Pessoas.Any(e => e.Id == id);
        }
    }
}