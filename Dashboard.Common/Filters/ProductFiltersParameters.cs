using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.Common
{
    public class ProductFiltersParameters:BaseFiltersParameters
    {
        public int MinPrice { get; set; }
        public int MaxPrice { get; set; }

    }
}
