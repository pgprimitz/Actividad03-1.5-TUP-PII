using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using ProyectoFacturacion_392025_PII.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Data
{
    public class OldArticleRepository : OldIArticleRepository // 1.26 Implementamos la interfaz
    {
        public List<OldArticle> GetAll()
        {
            List<OldArticle> lst = new List<OldArticle>();
            var dt = OldDataHelper.GetInstance().ExecuteSPQuery("SP_GetAll_Articles"); // 1.34 Traemos todos los articulos
            foreach (DataRow row in dt.Rows) // 1.35 Recorremos todos
            {
                OldArticle rArticle = new OldArticle();
                rArticle.idArticle = (int)row[0];
                rArticle.Name = (string)row[1];
                rArticle.Price = (int)row[2];
                rArticle.Active = (bool)row[3];

                lst.Add(rArticle); // 1.36 Añadimos cada articulo a la lista
            }
            return lst;
        }

        public bool Delete(int id) // 1.27 Creamos el parametro que va ser el ID q le pasamos
        {
            List<OldParametersSP> param = new List<OldParametersSP>() // 1.28 Creamos la lista de parametros
            {
                new OldParametersSP() // 1.29 Creamos el parametro
                {
                    Name = "@idFilter", // 1.30 Nombre del parametro
                    Value = id // 1.31 Valor del parametro
                }
            };

            int rowsAffected = OldDataHelper.GetInstance().ExecuteSPDML("SP_Delete_Article", param); // 1.32 Ejecutamos el SP y le pasamos los parametros
            return rowsAffected > 0; // 1.33 Si las filas afectadas son mayores a 0, retornamos true
        }

        public OldArticle GetById(int id)
        {
            // 1.37 Creamos la lista de parametros
            List<OldParametersSP> param = new List<OldParametersSP>()
            {
                new OldParametersSP()
                {
                    Name = "@idFilter", // 1.39 Nombre del parametro | TIENE Q SER IGUAL AL SP
                    Value = id // 1.40 Valor del parametro
                }
            };

            var dt = OldDataHelper.GetInstance().ExecuteSPQuery("SP_GetById_Article ", param); // 1.41 Traemos el articulo por ID

            if (dt != null && dt.Rows.Count > 0) // 1.42 Validamos si no es algo vacio y/o nulo
            {
                DataRow row = dt.Rows[0];
                OldArticle rArticle = new OldArticle();
                {
                    rArticle.idArticle = (int)row["idArticle"];
                    rArticle.Name = (string)row["articleName"];
                    rArticle.Price = (int)row["priceUnitary"];
                    rArticle.Active = (bool)row["active"];
                }
                ;
                return rArticle; // 1.44 Retornamos el articulo
            }
            else
            {
                return null; // 1.45 Si no existe retornamos nulo
            }
        }

        public bool Save(OldArticle article)
        {
            List<OldParametersSP> paramList = new List<OldParametersSP>() // 1.46 Creamos la lista de parametros
            {
                /* 1.47 Creamos los parametros */
                new OldParametersSP() { Name = "@idArticle", Value = article.idArticle}, /* 1.49 Valor del parametro Direction = ParameterDirection.InputOutput 1.50 Es InputOutput porque puede ser un Insert o un Update */ 
                new OldParametersSP() { Name = "@articleName", Value = article.Name },
                new OldParametersSP() { Name = "@priceUnitary", Value = article.Price },
                new OldParametersSP() { Name = "@active", Value = article.Active }
            };

            int rowsAffected = OldDataHelper.GetInstance().ExecuteSPDML("SP_Save_Article", paramList); // 1.51 Ejecutamos el SP y le pasamos los parametros

            article.idArticle = (int)paramList[0].Value; // 1.52 Asignamos el ID del articulo al parametro

            return rowsAffected > 0; // 1.53 Si las filas afectadas son mayores a 0, retornamos true
        }
    }
}
