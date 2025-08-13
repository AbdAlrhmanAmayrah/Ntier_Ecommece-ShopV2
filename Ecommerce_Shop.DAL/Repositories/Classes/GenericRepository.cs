using Ecommerce_Shop.DAL.Data;
using Ecommerce_Shop.DAL.Models;
using Ecommerce_Shop.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.DAL.Repositories.Classes
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseModel
    {
        private readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public int Add(T entity)
        {
            _context.Add(entity);
            return _context.SaveChanges();
        }

        public IEnumerable<T> GetAll(bool withTracking = false)
        {
            if (withTracking)
            {
                return _context.Set<T>().ToList();
            }
            return _context.Set<T>().AsNoTracking().ToList();
        }
        public T? GetById(int id) => _context.Set<T>().Find(id);

        public int Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
            return _context.SaveChanges();
        }
        public int Update(T enitiy)
        {
            _context.Set<T>().Update(enitiy);
            return _context.SaveChanges();
        }

    }
}
