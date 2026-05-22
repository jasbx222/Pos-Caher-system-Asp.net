using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MyApi.DTOs.Sales
{
    public class CheckoutDto
    {
        [Required(ErrorMessage = "يجب إضافة صنف واحد على الأقل في السلة لإتمام عملية البيع.")]
        [MinLength(1, ErrorMessage = "يجب إضافة صنف واحد على الأقل في السلة.")]
        public List<CartItemDto> Items { get; set; } = new List<CartItemDto>();
    }
}
