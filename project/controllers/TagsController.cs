using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyProject.Models;
using MyProject.Services;


namespace MyProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        private int GetUserId()
        {
            // Log all claims to console
            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"Claim Type: {claim.Type}, Value: {claim.Value}");
            }

            // Try to extract ID from sub or NameIdentifier
            var userIdClaim =
                User.FindFirst(JwtRegisteredClaimNames.Sub)
                ?? User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                throw new UnauthorizedAccessException("User ID not found in token");

            return int.Parse(userIdClaim.Value);
        }

        // GET: api/Tags
        [HttpGet]
        public async Task<IActionResult> GetTags()
        {
            int userId = GetUserId();
            var tags = await _tagService.GetTagsAsync(userId);
            return Ok(tags);
        }

        // GET: api/Tags/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTag(int id)
        {
            int userId = GetUserId();
            var tag = await _tagService.GetTagByIdAsync(id, userId);
            if (tag == null)
                return NotFound();
            return Ok(tag);
        }

        // POST: api/Tags
        [HttpPost]
        public async Task<IActionResult> AddTag([FromBody] string name)
        {
            int userId = GetUserId();
            var tag = await _tagService.AddTagAsync(userId, name);
            return CreatedAtAction(nameof(GetTag), new { id = tag.Id }, tag);
        }

        // PUT: api/Tags/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTag(int id, [FromBody] string name)
        {
            int userId = GetUserId();
            var updated = await _tagService.UpdateTagAsync(userId, id, name);
            if (updated == null)
                return NotFound();
            return Ok(updated);
        }

        // DELETE: api/Tags/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTag(int id)
        {
            int userId = GetUserId();
            var deleted = await _tagService.DeleteTagAsync(userId, id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
