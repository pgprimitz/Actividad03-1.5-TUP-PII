using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProyectoFacturacion_392025_PII.Domain;

namespace ProyectoFacturacion_392025_PII.Services
{
    public interface OldIBudgetServices
    {
        List<OldBudget> GetAllBudgets();
        OldBudget GetBudgetById(int id);
        bool AddBudget(OldBudget budget); // 1.76 Insertar presupuesto | using ProyectoFacturacion_392025_PII.Domain;
        bool UpdateBudget(OldBudget budget);
        bool DeleteBudget(int id);
    }
}
