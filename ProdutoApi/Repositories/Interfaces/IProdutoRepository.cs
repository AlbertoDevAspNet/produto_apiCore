using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProdutoApi.Models;

namespace ProdutoApi.Repositories.Interfaces
{
    public interface IProdutoRepository
    {
         Task<IEnumerable<Produto>> GetAllAsync();
        Task<Produto?> GetByIdAsync(int id);
        Task<IEnumerable<Produto>> GetByCategoriaAsync(string categoria);
        Task<Produto> CreateAsync(Produto produto);
        Task<Produto?> UpdateAsync(int id, Produto produto);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}