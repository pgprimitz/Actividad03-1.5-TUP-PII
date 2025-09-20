using ProyectoFacturacion_392025_PII.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Data
{
    public interface OldIBudgetRepository
    {
        List<OldBudget> GetAll();
        OldBudget GetById(int id);
        bool Insert(OldBudget budget); // 1.76 Insertar presupuesto | using ProyectoFacturacion_392025_PII.Domain;
        bool Update(OldBudget budget);
        bool Delete(int id);

        /* UnitOfWork patron de diseño soluciona transacciones relacion entre dos tablas en la que realizar un CRUD usas más de 2 SP,
        Resuelve no ejecutar SP por separado sino x conjunto en una sola transaccion y se asegura de que este todo bien. */
    }
}
