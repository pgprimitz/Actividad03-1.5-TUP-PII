using ProyectoFacturacion_392025_PII.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Data
{
    public interface OldIArticleRepository // 1.22 CRUD TIENE ESTO
    {
        List<OldArticle> GetAll(); // 1.23 using ProyectoFacturacion_392025_PII.Domain;
        OldArticle GetById(int id);
        bool Save(OldArticle article); // 1.24 bool porque devuelve si se guardo o no (Update y Insert es lo mismo)
        bool Delete(int id); // 1.25 Delete por id
    }
}
