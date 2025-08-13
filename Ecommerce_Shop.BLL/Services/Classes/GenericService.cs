using Ecommerce_Shop.BLL.Services.Interfaces;
using Ecommerce_Shop.DAL.DTO.Requests;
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
    public class GenericService<TRequest, TResponse, TEntity> : IGenericService<TRequest,TResponse,TEntity> where TEntity:BaseModel
    {
        private readonly IGenericRepository<TEntity> _genericRepository;
        public GenericService(IGenericRepository<TEntity> genericRepository) { 
            _genericRepository = genericRepository;
        }

        public int Create(TRequest request)
        {
            var entity = request.Adapt<TEntity>();
            return _genericRepository.Add(entity);
        }

        public IEnumerable<TResponse> GetAll(bool onlyActive=false)
        {
            var data = _genericRepository.GetAll();
            if (onlyActive == true)
            {
                data=data.Where(e=>e.Status==Status.Active);

            }
            return data.Adapt<IEnumerable<TResponse>>() ;
        }

        public TResponse? GetByID(int id)
        {
           var data = _genericRepository.GetById(id);

            return data is null ? default : data.Adapt<TResponse>() ;
        }

        public int Remove(int id)
        {
            var data = _genericRepository.GetById(id);
            if (data == null)
            {
                return 0;
            }

           return _genericRepository.Remove(data);

        }

        public bool ToggleStatus(int id)
        {
            var data = _genericRepository.GetById(id);
            if (data == null) { return false; }

            data.Status = data.Status == Status.Active ? Status.InActive : Status.Active;
            _genericRepository.Update(data);
            return true;
        }

        public int Update(int id, TRequest request)
        {
            var entity = _genericRepository.GetById(id);
            if (entity == null) { return 0; }

            var updatedEntity=request.Adapt<TEntity>();

            return _genericRepository.Update(updatedEntity);
        }
    }
}
