using Dashboard.DAl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.DAL
{
    public interface ICategoryRepository :IGeniricRepository<Category>
    {
        public Category GetCategoryWithProduct(int id);
    }
}
