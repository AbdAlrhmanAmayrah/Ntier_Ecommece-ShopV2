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
    public interface IGenericService<TRequest,TResponse,TEntity> 
    {
        int Create(TRequest request);
        int Update(int id, TRequest request);
        int Remove(int id);
        IEnumerable<TResponse> GetAll(bool onlyActive = false);
        TResponse? GetByID(int id);
        bool ToggleStatus(int id);

    }
}
