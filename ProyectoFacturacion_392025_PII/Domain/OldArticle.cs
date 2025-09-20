using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Domain
{
    public class OldArticle // 1.21A Creamos el articulo y retornamos su contenido
    {
        public int idArticle { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        public bool Active { get; set; }

        public override string ToString() // 1.21B
        {
            return "ID: " + idArticle + " | Nombre: " + Name + " | Precio: " + Price; //+" | Activo: " + Active; // 1.21C Retornamos el articulo en string
        }
    }
}
