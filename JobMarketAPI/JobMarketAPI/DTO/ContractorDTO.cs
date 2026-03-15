using System.ComponentModel.DataAnnotations;

public class ContractorDetailsDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public float Rating { get; set; } = 5;

}