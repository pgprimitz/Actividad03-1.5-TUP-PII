using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Domain
{
    public class OldBudgetDetails
    {
        public int Id { get; set; }
        public OldArticle? Article { get; set; } // Creamos la clase para el articulo
        public int Quantity { get; set; }
        public OldBudget? Budget { get; set; } // Creamos para las facturas
    }
}
