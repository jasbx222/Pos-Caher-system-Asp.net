using System.Collections.Generic;
using System.Threading.Tasks;
using MyApi.DTOs.Sales;

namespace MyApi.Services.Interfaces
{
    public interface ISalesService
    {
        Task<SaleDto> CheckoutAsync(CheckoutDto checkoutDto);
        Task<IEnumerable<SaleDto>> GetAllSalesAsync();
        Task<SaleDto?> GetSaleByIdAsync(int id);
    }
}
