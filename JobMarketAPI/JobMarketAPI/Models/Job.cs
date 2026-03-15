namespace JobMarketAPI.Models
{
    public class Job
    {
        public Guid Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Budget { get; set; }
        public string Description { get; set; }
        public string AcceptedBy { get; set; }
    }
}
