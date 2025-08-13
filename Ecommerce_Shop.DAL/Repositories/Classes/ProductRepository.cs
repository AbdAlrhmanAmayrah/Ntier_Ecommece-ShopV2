using Ecommerce_Shop.DAL.Data;
using Ecommerce_Shop.DAL.Models;
using Ecommerce_Shop.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.DAL.Repositories.Classes
{
    public class ProductRepository:GenericRepository<Product>,IProductRepository
    {

        public ProductRepository(ApplicationDbContext context) : base(context) {
            
        }


    }
}
