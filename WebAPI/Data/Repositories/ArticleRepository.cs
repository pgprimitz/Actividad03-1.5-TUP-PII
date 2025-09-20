using WebAPI.Data.Models;

namespace WebAPI.Data.Repositories
{
    public class ArticleRepository : IArticleRepository
    {
// ------------------------------------------------------ //

        // 2.001 Creamos la dbContext
        private FacturacionDbContext dbContext;

        // 2.002 Instanciamos el dbContext
        public ArticleRepository(FacturacionDbContext context)
        {
            dbContext = context;
        }

// ------------------------------------------------------ //

        // 2.003 Implementamos los metodos de la interfaz, Trae todo
        public List<Article>? GetAll()
        {
            var lstArticles = dbContext.Articles.ToList();

            if (lstArticles.Count > 0 && lstArticles != null)
            {
                return lstArticles;
            }
            return null;
        }

        // 2.004 Buscamos el Article por ID "?" por si no esta o existe
        public Article? GetById(int id)
        {
            var lstArticlesById = dbContext.Articles.Find(id);

            if (lstArticlesById != null)
            {
                return lstArticlesById;
            }

            return null;
        }

        // 2.005 Guardamos el Article o Actualizamos dependiendo el ID
        public bool Save(Article article)
        {
            if (article.IdArticle == 0)
            {
                dbContext.Articles.Add(article);
                dbContext.SaveChanges();
            }
            else
            {
                dbContext.Articles.Update(article);
                dbContext.SaveChanges();
            }
            return true;
        }

        // 2.006 Borramos (Logicamente) el Article por ID
        public bool Delete(int id)
        {
            var articleDeleted = dbContext.Articles.Find(id);
            if (articleDeleted == null)
            {
                return false;
            }
            else
            {
                dbContext.Articles.Remove(articleDeleted);
                dbContext.SaveChanges();
                return true;
            }
        }
    }
}
