using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyApi.DTOs.Sales;
using MyApi.Exceptions;
using MyApi.Services.Interfaces;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly ISalesService _salesService;

        public SalesController(ISalesService salesService)
        {
            _salesService = salesService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SaleDto>>> GetAll()
        {
            var sales = await _salesService.GetAllSalesAsync();
            return Ok(sales);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SaleDto>> GetById(int id)
        {
            var sale = await _salesService.GetSaleByIdAsync(id);
            if (sale == null)
            {
                return NotFound(new { Message = $"الفاتورة ذات المعرف {id} غير موجودة." });
            }
            return Ok(sale);
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<SaleDto>> Checkout([FromBody] CheckoutDto checkoutDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var saleDto = await _salesService.CheckoutAsync(checkoutDto);
                return CreatedAtAction(nameof(GetById), new { id = saleDto.Id }, saleDto);
            }
            catch (BusinessException ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
