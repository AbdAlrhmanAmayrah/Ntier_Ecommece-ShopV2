using Ecommerce_Shop.BLL.Services.Classes;
using Ecommerce_Shop.BLL.Services.Interfaces;
using Ecommerce_Shop.DAL.DTO.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ecommerce_Shop.PL.Areas.Admin.Controllers
{
    [Route("api/[area]/[controller]")]
    [Area("Admin")]
    [ApiController]
    [Authorize]
    public class BrandController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet("")]
        public IActionResult GetAllBrands()
        {
            var brands = _brandService.GetAll();
            return Ok(brands);
        }

        [HttpGet("{id}")]
        public IActionResult GetBrand([FromRoute] int id)
        {
            var brand = _brandService.GetByID(id);
            if (brand == null)
            {
                return NotFound(new { message = "Brand does not exist" });
            }

            return Ok(brand);
        }

        [HttpPost("")]

        public async Task<ActionResult<string>> CreateBrand([FromForm] BrandRequest request)
        {
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _brandService.CreateFile(request);
            return Ok(result);

        }

        [HttpPut("{id}")]
        public IActionResult UpdateBrand([FromRoute] int id, [FromBody] BrandRequest request)
        {
            var brand = _brandService.GetByID(id);
            if (brand == null)
            {
                return NotFound(new { message = "Brand does not exist" });
            }

            _brandService.Update(id, request);
            return Ok(new { message = "Brand updated successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBrand([FromRoute] int id)
        {
            var brand = _brandService.GetByID(id);
            if (brand == null)
            {
                return NotFound(new { message = "Brand does not exist" });
            }

            _brandService.Remove(id);
            return Ok(new { message = "Brand deleted successfully" });
        }

        [HttpPatch("{id}/toggle-status")]
        public IActionResult UpdateToggleStatus([FromRoute] int id)
        {
            var updated = _brandService.ToggleStatus(id);
            if (!updated)
            {
                return NotFound(new { message = "Brand not found" });
            }

            return Ok(new { message = "Status updated successfully" });
        }
    }
}
