using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace api.Dtos.Dto.Stock
{
    public class UpdateStockRequestDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Symbol must be at least 1 character long")]
        [MaxLength(5, ErrorMessage = "Symbol must be maximum 5 characters long")]
        public string Symbol { get; set; } = string.Empty;
        [Required]
        [MinLength(3, ErrorMessage = "Company's Name must be at least 3 character long")]
        [MaxLength(20, ErrorMessage = "Company's Name must be maximum 20 characters long")]
        public string CompanyName { get; set; } = string.Empty;
        [Required]
        [Range(1, 1000000, ErrorMessage = "Purchase must be between 1 and 1,000,000")]
        public decimal Purchase { get; set; }
        [Required]
        [Range(0.001, 100, ErrorMessage = "Purchase must be between 1 and 1,000,000")]
        public decimal LastDiv { get; set; }
        [Required]
        [MinLength(1, ErrorMessage = "Industry must be at least 1 character long")]
        [MaxLength(20, ErrorMessage = "Industry must be maximum 20 characters long")]
        public string Industry { get; set; } = string.Empty;
        [Required]
        [Range(1000, 1000000000000, ErrorMessage = "Market Cap must be between 1,000 and 1,000,000,000,000")]
        public long MarketCap { get; set; }
    }
}