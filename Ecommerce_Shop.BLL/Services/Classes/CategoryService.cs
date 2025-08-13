using Ecommerce_Shop.BLL.Services.Classes;
using Ecommerce_Shop.BLL.Services.Interfaces;
using Ecommerce_Shop.DAL.DTO.Requests;
using Ecommerce_Shop.DAL.DTO.Responses;
using Ecommerce_Shop.DAL.Models;
using Ecommerce_Shop.DAL.Repositories;
using Ecommerce_Shop.DAL.Repositories.Interfaces;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.BLL.Services
{
    public class CategoryService :GenericService<CategoryRequest, CategoryResponse, Category>, ICategoryService
    {
        public CategoryService(ICategoryRepository _ICategoryRepository) : base(_ICategoryRepository)
        {

        }

    }
}
