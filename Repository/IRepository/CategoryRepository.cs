using YumBlazor.Data;

namespace YumBlazor.Repository.IRepository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _db;
        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }
        public Category Create(Category category)
        {
           var categoryAdded = _db.Category.Add(category);
            _db.SaveChanges();
            return category;
        }

        public bool Delete(int id)
        {
           var objFromDb = _db.Category.FirstOrDefault(x => x.Id == id);
            if(objFromDb == null)
            {
                return false;
            }
            _db.Category.Remove(objFromDb);
            return true;
        }

        public Category Get(int categoriId)
        {
            var objFromDb = _db.Category.FirstOrDefault(x => x.Id == categoriId);
            if (objFromDb == null)
            {
                return new Category();
            }
            return objFromDb;
        }

        public IEnumerable<Category> GetAll()
        {
            return _db.Category.ToList();
        }

        public Category Update(Category category)
        {
           var objFromDb = _db.Category.FirstOrDefault(x => x.Id == category.Id);
            if (objFromDb == null)
            {
                return category;
            }
            objFromDb.Name = category.Name;
            
            _db.Category.Update(objFromDb);
            _db.SaveChanges();
            return objFromDb;
        }
    }
}
