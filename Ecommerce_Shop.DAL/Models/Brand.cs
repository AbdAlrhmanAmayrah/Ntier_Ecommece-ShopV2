using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Shop.DAL.Models
{
    public class Brand:BaseModel
    {

        public string Name { get; set; }
        public List<Brand> Brands { get; set; } = new List<Brand>();
        public string MainImage { get; set; }


    }
}
