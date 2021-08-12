using System.Collections.Generic;
using System.Threading.Tasks;

namespace DepotIQ.Data.Repositories
{
    public interface ICategoryRepository
    {
        Task<List<CategoryDto>> GetCategoriesAsync(string searchTerm = null);
        Task<int> CreateCategoryAsync(string name, short status);
        Task<bool> UpdateCategoryAsync(int id, string name, short status);
        Task<bool> DeleteCategoryAsync(int id);
    }

    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
    }
}

