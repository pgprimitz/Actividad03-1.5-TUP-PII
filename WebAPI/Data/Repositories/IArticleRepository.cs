using WebAPI.Data.Models;

namespace WebAPI.Data.Repositories
{
    public interface IArticleRepository
    {
        List<Article> GetAll();
        Article GetById(int id);
        bool Save(Article article);
        bool Delete(int id);
    }
}
