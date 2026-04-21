using MI_PRIMER_API_1.Models;
using MI_PRIMER_API_1.Repositories;

namespace MI_PRIMER_API_1.Services
{
    public class ProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo) => _repo = repo;
        public Task<IEnumerable<Product>> GetAllProducts() =>
        _repo.GetAllAsync();
    }

}
