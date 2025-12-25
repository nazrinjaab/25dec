using OnionPronia.Domain.Entities.common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionPronia.Domain.Entities
{
    public class Category:BaseNameableEntity
    {
        //reletional
       public ICollection<Product> Products { get; set; }
    }
}
