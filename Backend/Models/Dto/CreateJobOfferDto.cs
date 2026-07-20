using System.ComponentModel.DataAnnotations;

namespace JobPortal.Models.Dto
{
    public class CreateJobOfferDto
    {
        [Required(ErrorMessage = "L'intitulé du poste est obligatoire.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le département/service est obligatoire.")]
        public string Department { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description détaillée est obligatoire.")]
        public string Description { get; set; } = string.Empty;

        public string TechnologiesRequired { get; set; } = string.Empty;

        public int DurationMonths { get; set; }

        public string RequiredEducationLevel { get; set; } = string.Empty;

        public int NumberOfPositions { get; set; } = 1;
    }
}
