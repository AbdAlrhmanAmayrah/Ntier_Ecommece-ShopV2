using Ecommerce_Shop.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Shop.PL.Areas.Customer.Controllers
{
    [Route("api/[area]/[controller]")]
    [Area("Customer")]
    [Authorize(Roles ="Customer")]
    [ApiController]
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
            var brands = _brandService.GetAll(false);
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


    }
}
