
using System.Collections.Generic;
using System.Threading.Tasks;
using UESAN.Ecommerce.CORE.Data;

namespace UESAN.Ecommerce.CORE.Infrastructure.Repositories
{
    public interface ICategoryRepository
    {
        IEnumerable<Category> GetCategoriesAll();
        Task<IEnumerable<Category>> GetCategories();
        Task<Category> GetCategoryById(int id);
        Task<int> InsertCategory(Category category);
        Task UpdateCategory(Category category);
        Task DeleteCategory(int id);
        Task DeleteCategoryLogic(int id);
    }
}

