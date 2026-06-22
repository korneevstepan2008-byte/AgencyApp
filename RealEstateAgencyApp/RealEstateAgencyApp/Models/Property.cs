using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateAgencyApp.Models
{
    public class Property
    {
        public int ID_Property { get; set; }
        public int ID_Realtor { get; set; }
        public int ID_Owner { get; set; }
        public decimal Area { get; set; }
        public decimal Price { get; set; }
        public string Address { get; set; }
    }
}
