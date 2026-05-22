using System.Collections.Generic;
using System.Threading.Tasks;
using MyApi.DTOs.Product;

namespace MyApi.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
    }
}
