using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyApi.DTOs.Sales;
using MyApi.Exceptions;
using MyApi.Models;
using MyApi.Repositories.Interfaces;
using MyApi.Services.Interfaces;

namespace MyApi.Services.Implementations
{
    public class SalesService : ISalesService
    {
        private readonly ISaleRepository _saleRepository;
        private readonly IProductRepository _productRepository;

        public SalesService(ISaleRepository saleRepository, IProductRepository productRepository)
        {
            _saleRepository = saleRepository;
            _productRepository = productRepository;
        }

        public async Task<SaleDto> CheckoutAsync(CheckoutDto checkoutDto)
        {
            // 1. تجميع المنتجات حسب المعرف لمنع تكرار معالجة نفس المنتج في السلة
            var groupedItems = checkoutDto.Items
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
                .ToList();

            var saleItemsToCreate = new List<SaleItem>();
            decimal totalSalePrice = 0;

            // في Entity Framework Core، عمليات الحفظ تكون ذرية (Atomic) وتجري في Transaction افتراضي عند استدعاء SaveChangesAsync
            foreach (var cartItem in groupedItems)
            {
                // 2. التحقق من وجود المنتج
                var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
                if (product == null)
                {
                    throw new BusinessException($"المنتج ذو المعرف {cartItem.ProductId} غير موجود في النظام.");
                }

                // 3. التحقق من توفر كمية كافية في المخزن
                if (product.Stock < cartItem.Quantity)
                {
                    throw new BusinessException($"المخزون غير كافٍ للمنتج '{product.Name}'. المتاح حالياً: {product.Stock}، المطلوب: {cartItem.Quantity}.");
                }

                // 4. تقليل المخزن
                product.Stock -= cartItem.Quantity;
                await _productRepository.UpdateAsync(product);

                // 5. حساب السعر الإجمالي وتسجيل سعر المنتج الحالي وقت عملية البيع
                var itemPrice = product.Price;
                var itemTotalPrice = cartItem.Quantity * itemPrice;
                totalSalePrice += itemTotalPrice;

                saleItemsToCreate.Add(new SaleItem
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = cartItem.Quantity,
                    UnitPrice = itemPrice
                });
            }

            // 6. إنشاء الفاتورة
            var sale = new Sale
            {
                Date = DateTime.UtcNow,
                TotalPrice = totalSalePrice,
                Items = saleItemsToCreate
            };

            // 7. حفظ الفاتورة في قاعدة البيانات
            var createdSale = await _saleRepository.CreateAsync(sale);

            // 8. تحويل الكيان إلى DTO وإعادته
            return MapToSaleDto(createdSale);
        }

        public async Task<IEnumerable<SaleDto>> GetAllSalesAsync()
        {
            var sales = await _saleRepository.GetAllAsync();
            return sales.Select(MapToSaleDto);
        }

        public async Task<SaleDto?> GetSaleByIdAsync(int id)
        {
            var sale = await _saleRepository.GetByIdAsync(id);
            if (sale == null) return null;

            return MapToSaleDto(sale);
        }

        private SaleDto MapToSaleDto(Sale sale)
        {
            return new SaleDto
            {
                Id = sale.Id,
                TotalPrice = sale.TotalPrice,
                Date = sale.Date,
                Items = sale.Items.Select(si => new SaleItemDto
                {
                    ProductId = si.ProductId,
                    ProductName = si.Product?.Name ?? "منتج غير معروف",
                    Quantity = si.Quantity,
                    UnitPrice = si.UnitPrice
                }).ToList()
            };
        }
    }
}
