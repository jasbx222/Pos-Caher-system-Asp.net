using System;
using System.Collections.Generic;

namespace MyApi.DTOs.Sales
{
    public class SaleDto
    {
        public int Id { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime Date { get; set; }
        public List<SaleItemDto> Items { get; set; } = new List<SaleItemDto>();
    }
}
