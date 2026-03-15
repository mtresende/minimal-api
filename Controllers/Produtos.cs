using Microsoft.AspNetCore.Mvc;
using PersistenciaDeDados.Models;
using PersistenciaDeDados.Data;

namespace PersistenciaDeDados.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Produtos : ControllerBase
    {
        private readonly AppDbContext _context;

        public Produtos(AppDbContext context)
        {
            _context = context;
        }

        // POST
        [HttpPost]
        public IActionResult CriarProduto([FromBody] Produto produto)
        {
            _context.Produtos.Add(produto);
            _context.SaveChanges();
            return StatusCode(201, produto);
        }

        // GET
        [HttpGet]
        public IActionResult ListarTodos()
        {
            return Ok(_context.Produtos.ToList());
        }

        // GET (id)
        [HttpGet("codigo/{codigo}")]
        public IActionResult ListarPorCodigo(string codigo)
        {
            var produto = _context.Produtos.FirstOrDefault(p => p.codigo == codigo);
            if (produto == null) return NotFound();
            return Ok(produto);
        }

        // GET (categoria)
        [HttpGet("categoria/{categoria}")]
        public IActionResult ListarPorCategoria(string categoria)
        {
            var produto = _context.Produtos.Where(p => p.categoria == categoria).ToList();
            if (produto == null) return NotFound();
            return Ok(produto);
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult AtualizarProduto(int id, [FromBody] Produto produtoAtualizado)
        {
            var produtoParaAlterar = _context.Produtos.Find(id);
            if (produtoParaAlterar == null) return NotFound();

            produtoParaAlterar.nome = produtoAtualizado.nome;
            produtoParaAlterar.codigo = produtoAtualizado.codigo;
            produtoParaAlterar.preco = produtoAtualizado.preco;
            produtoParaAlterar.descricao = produtoAtualizado.descricao;
            produtoParaAlterar.quantiade = produtoAtualizado.quantiade;
            produtoParaAlterar.avaliacao = produtoAtualizado.avaliacao;
            produtoParaAlterar.categoria = produtoAtualizado.categoria;

            _context.SaveChanges();
            return NoContent();
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult DeletarProduto(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto == null) return NotFound();

            _context.Produtos.Remove(produto);
            _context.SaveChanges();
            return NoContent();
        }
    }
}

