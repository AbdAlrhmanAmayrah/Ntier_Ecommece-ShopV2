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
    public class BrandRepository:GenericRepository<Brand>,IBrandRepository
    {
        public BrandRepository(ApplicationDbContext context):base(context)
        {
        }

    }
}
