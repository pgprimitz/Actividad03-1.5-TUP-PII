using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFacturacion_392025_PII.Data
{
    // Primera clase metodos estaticos, no hace falta instanciarlos solo se accede una sola vez.
    // DataHelper.{metodos}
    public class OldDataHelper
    {
        private static OldDataHelper _instance; // 1
        private SqlConnection _connection; // 1.1 Añadir el "using Microsoft.Data.SqlClient;"

        private OldDataHelper()
        {
            _connection = new SqlConnection(Properties.Resources.ConnectionString); // 1.2 <- Conexion a datos
        }

        public static OldDataHelper GetInstance() // 1.3 <- Traemos las instancias y retornamos
        {
            if (_instance == null)
            {
                _instance = new OldDataHelper();
            }
            return _instance;
        }

        public DataTable ExecuteSPQuery(string sp, List<OldParametersSP>? param = null) // 1.4-C (Creamos la clase Data/ParametersSP.cs)
        {
            DataTable dt = new DataTable();

            try
            {
                _connection.Open();

                var cmd = new SqlCommand(sp, _connection); // 1.5 Enviamos si hay SP
                cmd.CommandType = CommandType.StoredProcedure; // 1.6 Es lo que le enviamos
                // cmd.CommandText = sp; // 1.7 El nombre del SP --------------------------- NO SE SI HACE FALTA
                if (param != null) // 1.8 Si hay parametros
                {
                    foreach (OldParametersSP p in param) // 1.9 Recorremos la lista de parametros
                    {
                        cmd.Parameters.AddWithValue(p.Name, p.Value); // 1.10 Añadimos el parametro al comando
                    }
                }

                dt.Load(cmd.ExecuteReader());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en ExecuteSPQuery({sp}): {ex.Message}"); // ayuda de chatgpt para encontrar mi error hacer esto para ver cual exepcion salta
            }
            finally
            {
                _connection.Close();
            }

            return dt;
        }

        public int ExecuteSPDML(string sp, List<OldParametersSP>? param = null) // 1.11 Recibimos un SP y capaz una lista de parametros
        {
            int rowsAffected = 0;
            try
            {
                _connection.Open();
                var cmd = new SqlCommand(sp, _connection); // 1.12 Enviamos si hay SP
                cmd.CommandType = CommandType.StoredProcedure; // 1.13 Es lo que le enviamos
                cmd.CommandText = sp; // 1.14 El nombre del SP
                if (param != null) // 1.15 Si hay parametros
                {
                    foreach (OldParametersSP p in param) // 1.16 Recorremos la lista de parametros
                    {
                        cmd.Parameters.AddWithValue(p.Name, p.Value); // 1.17 Añadimos el parametro al comando
                    }
                }
                rowsAffected = cmd.ExecuteNonQuery(); // 1.18 Ejecutamos el comando y retornamos las filas afectadas
            }
            catch (SqlException ex)
            {
                rowsAffected = -1;
            }
            finally
            {
                _connection.Close();
            }

            return rowsAffected;
        }

        public SqlConnection GetConnection() // 1.19 Creamos la conexion get
        {
            return _connection;
        }
    }
}
