using System.ComponentModel.DataAnnotations;

namespace JobMarketAPI.DTO
{
    public class JobOfferDto
    {
        public class JobOfferCreateDto
        {
            [Required]
            public Guid JobId { get; set; }

            [Required]
            [Range(1, int.MaxValue, ErrorMessage = "ContractorId must be greater than 0")]
            public int ContractorId { get; set; }

            [Required]
            [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
            public decimal Price { get; set; }
        }
    }
    public class JobOfferUpdateDto
    {
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }
    }
}
