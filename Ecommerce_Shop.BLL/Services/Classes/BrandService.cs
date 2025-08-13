using Ecommerce_Shop.BLL.Services.Interfaces;
using Ecommerce_Shop.DAL.DTO.Requests;
using Ecommerce_Shop.DAL.DTO.Responses;
using Ecommerce_Shop.DAL.Models;
using Ecommerce_Shop.DAL.Repositories.Classes;
using Ecommerce_Shop.DAL.Repositories.Interfaces;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.BLL.Services.Classes
{
    public class BrandService : GenericService<BrandRequest, BrandResponse, Brand>, IBrandService
    {
        private readonly IFileService _fileService;
        private readonly IBrandRepository _brandRepository;

        public BrandService(IBrandRepository brandRepository, IFileService fileService) : base(brandRepository)
        {
            _fileService = fileService;
            _brandRepository = brandRepository;
        }

        public async Task<int> CreateFile(BrandRequest request)
        {
            var entity = request.Adapt<Brand>();
            entity.CreatedAt = DateTime.UtcNow;

            if (request.MainImage != null)
            {

                var imagePath = await _fileService.UploadAsync(request.MainImage);
                entity.MainImage = imagePath;

            }

            return _brandRepository.Add(entity);


        }
    }
}

