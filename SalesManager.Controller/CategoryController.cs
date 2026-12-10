using SalesManager.Repository;
using SalesManager.Util;

namespace SalesManager.Controller
{
    public class CategoryController
    {
        private readonly CategoryRepository _categoryRepository;

        public CategoryController()
        {
            _categoryRepository = new CategoryRepository();
        }

        public async Task<List<string>> GetAllNamesAsync()
        {
            SessionUtil.Instance.RequireLogin();
            return await _categoryRepository.GetAllNamesAsync();
        }

        public async Task<int> GetTotalCountAsync()
        {
            SessionUtil.Instance.RequireLogin();
            return await _categoryRepository.GetTotalCountAsync();
        }
    }
}
