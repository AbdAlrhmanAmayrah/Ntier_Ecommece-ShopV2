using Ecommerce_Shop.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.DAL.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseModel 
    {
        int Add(T entity);
        int Update(T entity);
        int Remove(T entity);
        IEnumerable<T> GetAll(bool withTracking = false);
        T? GetById(int id);

    }
}
