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
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService brandService)
        {
            _productService = brandService;
        }

        [HttpPost("")]

        public async Task<ActionResult<string>> CreateProduct([FromForm]ProductRequest request)
        {
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _productService.CreateFile(request);
            return Ok(result);

        }

        [HttpGet("")]
        public ActionResult GetAllBrands()
        {
            var pruducts = _productService.GetAll();
            return Ok(pruducts);
        }




    }
}
