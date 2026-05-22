using System.ComponentModel.DataAnnotations;

namespace MyApi.DTOs.Sales
{
    public class CartItemDto
    {
        [Required(ErrorMessage = "معرف المنتج مطلوب.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "الكمية مطلوبة.")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب أن تكون الكمية 1 على الأقل.")]
        public int Quantity { get; set; }
    }
}
