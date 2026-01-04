using YumBlazor.Data;

namespace YumBlazor.Repository.IRepository
{
    public interface ICategoryRepository
    {
        public Category Get(int categoriId);
        public IEnumerable<Category> GetAll();
        public Category Create(Category category);
        public Category Update(Category category);
        public bool Delete(int id);

    }
}
