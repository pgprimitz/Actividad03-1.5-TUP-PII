using WebAPI.Data.Models;

namespace WebAPI.Data.Repositories
{
    public interface IBudgetRepository
    {
        List<Budget> GetAll();
        Budget GetById(int id);
        bool Insert(Budget budget);
        bool Update(Budget budget);
        bool Delete(int id);
    }
}
