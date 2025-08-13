using Ecommerce_Shop.BLL.Services.Interfaces;
using Ecommerce_Shop.DAL.DTO.Requests;
using Ecommerce_Shop.DAL.DTO.Responses;
using Ecommerce_Shop.DAL.Models;
using Ecommerce_Shop.DAL.Repositories.Interfaces;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.BLL.Services.Classes
{
    public  class ProductService:GenericService<ProductRequest,ProductResponse,Product>,IProductService
    {
        private readonly IFileService _fileService;
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository,IFileService fileService):base(productRepository) {
            _fileService= fileService;
            _productRepository= productRepository;
        }

        public async Task<int> CreateFile(ProductRequest request)
        {
            var entity = request.Adapt<Product>();
            entity.CreatedAt= DateTime.UtcNow;

            if (request.MainImage != null) { 
            
            var imagePath=  await _fileService.UploadAsync(request.MainImage);
                entity.MainImage = imagePath;
               
            }

            return _productRepository.Add(entity);  

        }



    }
}
