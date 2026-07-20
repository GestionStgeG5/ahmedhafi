namespace JobPortal.Models
{
    public class JobOffer
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TechnologiesRequired { get; set; } = string.Empty;
        public int DurationMonths { get; set; }
        public string RequiredEducationLevel { get; set; } = string.Empty;
        public int NumberOfPositions { get; set; } = 1;
        public string Status { get; set; } = "Publiée";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
