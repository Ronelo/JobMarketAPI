using System.ComponentModel.DataAnnotations;

namespace JobMarketAPI.DTO
{
    public class CustomerDto
    {
        public class CustomerDetailsDto
        {
            [Required]
            [MaxLength(50)]
            public string FirstName { get; set; } = null!;

            [Required]
            [MaxLength(50)]
            public string LastName { get; set; } = null!;
        }
       
    }
}
