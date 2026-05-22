using System;
using System.Collections.Generic;

namespace MyApi.Models
{
    public class Sale
    {
        public int Id { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    }
}
