using IASHOP.DAL.Data;
using IASHOP.DAL.DTO.Request;
using IASHOP.DAL.DTO.Response;
using IASHOP.DAL.Models;
using IASHOP.PL.Resources;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace IASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public CategoriesController(ApplicationDbContext context, IStringLocalizer<SharedResources> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        [HttpGet("")]

        public IActionResult GetCategories()
        {
            var categories = _context.Categories.Include(c=>c.Translations).ToList();
            var response = categories.Adapt<List<CategoryResponse>>();
            return Ok(new { massage = _localizer["success"].Value, response });
        }


        [HttpPost("")]

        public IActionResult CreateCategory(CategoryRequest categoryRequest)
        {
            var category = categoryRequest.Adapt<Category>();
            _context.Categories.Add(category);
            _context.SaveChanges();
            return Ok();
        }
    }
}
