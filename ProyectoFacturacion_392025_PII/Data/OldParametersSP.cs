using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Data
{
    public class OldParametersSP // 1.4-A Creamos esto
    {
        public string Name { get; set; }
        public object Value { get; set; }

        public OldParametersSP() { }

        public OldParametersSP(string name, object value)
        {
            Name = name;
            Value = value;
        }

        public ParameterDirection Direction { get; set; } = ParameterDirection.Input; // 1.4-B Por defecto es Input <- Traemos los ID de c/cosa pero es identity para establecerselos a los objetos
    }
}
