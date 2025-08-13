using Ecommerce_Shop.DAL.DTO.Requests;
using Ecommerce_Shop.DAL.DTO.Responses;
using Ecommerce_Shop.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.BLL.Services.Interfaces
{
    public interface IProductService:IGenericService<ProductRequest,ProductResponse,Product>
    {
        Task<int> CreateFile(ProductRequest request);
    }
}
