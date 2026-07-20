using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JobPortal.Data;
using JobPortal.Models;
using JobPortal.Models.Dto;

namespace JobPortal.Controllers
{
    [ApiController]
    [Route("api/offers")]
    public class JobOffersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public JobOffersController(AppDbContext context)
        {
            _context = context;
        }

        // GET api/offers -> liste des offres, la plus récente en premier
        [HttpGet]
        public async Task<IActionResult> GetOffers()
        {
            var offers = await _context.JobOffers
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return Ok(offers);
        }

        // POST api/offers -> création d'une nouvelle offre
        [HttpPost]
        public async Task<IActionResult> CreateOffer([FromBody] CreateJobOfferDto dto)
        {
            // Validation des champs obligatoires (Title, Department, Description)
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var offer = new JobOffer
            {
                Title = dto.Title,
                Department = dto.Department,
                Description = dto.Description,
                TechnologiesRequired = dto.TechnologiesRequired,
                DurationMonths = dto.DurationMonths,
                RequiredEducationLevel = dto.RequiredEducationLevel,
                NumberOfPositions = dto.NumberOfPositions,
                Status = "Publiée" // statut par défaut imposé côté serveur
            };

            _context.JobOffers.Add(offer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetOffers), new { id = offer.Id }, offer);
        }
    }
}
