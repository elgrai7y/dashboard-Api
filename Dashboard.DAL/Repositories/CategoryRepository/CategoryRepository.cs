using Dashboard.DAl;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.DAL
{
    public class CategoryRepository : GeniricRepository<Category>, ICategoryRepository

    {
        public CategoryRepository(AppDbContext db) : base(db)
        {
        }
        public Category GetCategoryWithProduct(int id)
        {
            return _db.Set<Category>().Include(c => c.Products).FirstOrDefault(p => p.Id == id)!;

        }
    }
}
