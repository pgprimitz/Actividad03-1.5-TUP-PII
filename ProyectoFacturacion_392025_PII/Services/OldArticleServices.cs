using ProyectoFacturacion_392025_PII.Data;
using ProyectoFacturacion_392025_PII.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Services
{
    public class OldArticleServices : OldIArticleServices
    {
        private OldIArticleRepository _articleRepository; // 1.54 Creamos la variable de la interfaz

        public OldArticleServices()
        {
            _articleRepository = new OldArticleRepository(); // 1.55 Instanciamos la variable
        }

        public List<OldArticle> GetAll() // 1.56 Creamos el metodo que va a llamar al repositorio
        {
            return _articleRepository.GetAll(); // 1.57 Retornamos todos los articulos | using ProyectoFacturacion_392025_PII.Domain;
        }

        public OldArticle GetById(int id)
        {
            return _articleRepository.GetById(id); // 1.58 Retornamos el articulo por ID
        }

        public bool Save(OldArticle article)
        {
            return _articleRepository.Save(article); // 1.59 Guardamos el articulo
        }
        public bool Delete(int id)
        {
            return _articleRepository.Delete(id); // 1.60 Borramos el articulo por ID
        }
    }
}
