using JobMarketAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace JobMarketAPI.DTO
{
    public class JobCreatDto
    {
        public class JobDetailsDto
        {
            [Required]
            [MaxLength(50)]
            public string Description { get; set; } = null!;

            [Required]
            [Range(1, 1000000)]
            public decimal Budget { get; set; } = 1;

            
            public DateTime StartDate { get; set; } = DateTime.Now;

            
            public DateTime DueDate { get; set; } = DateTime.Now.AddMonths(6);

            [Required]
            [MaxLength(50)]
            public string AcceptedBy { get; set; } = null!;
        }

    }
}
