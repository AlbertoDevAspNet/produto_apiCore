using Microsoft.EntityFrameworkCore;
using ProdutoApi.Data;
using ProdutoApi.Models;
using ProdutoApi.Repositories.Interfaces;

namespace ProdutoApi.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;

        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Produto>> GetAllAsync()
        {
            return await _context.Produtos
                .Where(p => p.Ativo)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        public async Task<Produto?> GetByIdAsync(int id)
        {
            return await _context.Produtos
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Produto>> GetByCategoriaAsync(
            string categoria)
        {
            return await _context.Produtos
                .Where(p => p.Categoria == categoria && p.Ativo)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }

        public async Task<Produto> CreateAsync(Produto produto)
        {
            produto.DataCriacao = DateTime.UtcNow;
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
            return produto;
        }

        public async Task<Produto?> UpdateAsync(
            int id, Produto produto)
        {
            var existente = await _context.Produtos
                .FindAsync(id);

            if (existente == null)
                return null;

            existente.Nome = produto.Nome;
            existente.Descricao = produto.Descricao;
            existente.Preco = produto.Preco;
            existente.QuantidadeEstoque = produto.QuantidadeEstoque;
            existente.Categoria = produto.Categoria;
            existente.Ativo = produto.Ativo;
            existente.DataAtualizacao = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existente;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);

            if (produto == null)
                return false;

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Produtos
                .AnyAsync(p => p.Id == id);
        }
    }
}
