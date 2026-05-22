using System.ComponentModel.DataAnnotations;

namespace MyApi.DTOs.Product
{
    public class CreateProductDto
    {
        [Required(ErrorMessage = "اسم المنتج مطلوب.")]
        [StringLength(100, ErrorMessage = "اسم المنتج لا يمكن أن يتجاوز 100 حرف.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "سعر المنتج مطلوب.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "يجب أن يكون السعر أكبر من 0.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "كمية المنتج مطلوبة.")]
        [Range(0, int.MaxValue, ErrorMessage = "يجب أن تكون الكمية 0 أو أكثر.")]
        public int Stock { get; set; }
    }
}
