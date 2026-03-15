namespace JobMarketAPI.Models
{
    public class JobOffer
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid JobId { get; set; }
        public int ContractorId { get; set; }
        public decimal Price { get; set; }
    }
}
