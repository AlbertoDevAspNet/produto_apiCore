using Microsoft.AspNetCore.Mvc;
using ProdutoApi.Models;
using ProdutoApi.Repositories.Interfaces;

namespace ProdutoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly IProdutoRepository _repository;

        public ProdutosController(IProdutoRepository repository)
        {
            _repository = repository;
        }

        // GET: api/produtos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>>
            GetAll()
        {
            var produtos = await _repository.GetAllAsync();
            return Ok(produtos);
        }

        // GET: api/produtos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>>
            GetById(int id)
        {
            var produto = await _repository.GetByIdAsync(id);

            if (produto == null)
                return NotFound(new { message = "Produto não encontrado" });

            return Ok(produto);
        }

        // GET: api/produtos/categoria/Eletrônicos
        [HttpGet("categoria/{categoria}")]
        public async Task<ActionResult<IEnumerable<Produto>>>
            GetByCategoria(string categoria)
        {
            var produtos = await _repository
                .GetByCategoriaAsync(categoria);
            return Ok(produtos);
        }

        // POST: api/produtos
        [HttpPost]
        public async Task<ActionResult<Produto>>
            Create(Produto produto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var novoProduto = await _repository
                .CreateAsync(produto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = novoProduto.Id },
                novoProduto
            );
        }

        // PUT: api/produtos/5
        [HttpPut("{id}")]
        public async Task<ActionResult<Produto>>
            Update(int id, Produto produto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var atualizado = await _repository
                .UpdateAsync(id, produto);

            if (atualizado == null)
                return NotFound(new { message = "Produto não encontrado" });

            return Ok(atualizado);
        }

        // DELETE: api/produtos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deletado = await _repository.DeleteAsync(id);

            if (!deletado)
                return NotFound(new { message = "Produto não encontrado" });

            return NoContent();
        }
    }
}
