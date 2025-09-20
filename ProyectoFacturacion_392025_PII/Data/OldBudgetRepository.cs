using DocumentFormat.OpenXml.Presentation;
using Microsoft.Data.SqlClient;
using ProyectoFacturacion_392025_PII.Domain;
using System.Data;

namespace ProyectoFacturacion_392025_PII.Data
{
    public class OldBudgetRepository : OldIBudgetRepository // 1.89 Implementamos el budgetrepository y la interfaz del | IBudgetRepository
    {
        public readonly SqlConnection _connection; // 1.90 Creamos la conexion
        public readonly SqlTransaction _trasaction; // 1.91 Creamos la transaccion
        private ParameterDirection Direction;

        public OldBudgetRepository(SqlConnection connection, SqlTransaction transaction) // 1.92 Constructor que recibe la conexion y la transaccion
        {
            _connection = connection;
            _trasaction = transaction;
        }

        public List<OldBudget> GetAll() // 1.93 Implementamos el metodo GetAll
        {
            var budgets = new List<OldBudget>();

            using (var cmd = new SqlCommand("SP_RECUPERAR_FACTURA", _connection, _trasaction)) // 1.94 Traemos el SP
            {
                cmd.CommandType = CommandType.StoredProcedure; // 1.95 Especificamos que es un SP

                using (var reader = cmd.ExecuteReader()) // 1.96 Creamos el reader en local
                {
                    while (reader.Read()) // 1.97 Leemos cada fila
                    {
                        OldBudget budget = new OldBudget // 1.98 Creamos el objeto factura
                        {
                            Id = (int)reader["idBudget"], // Asignamos los valores de la BD a las propiedades del objeto
                            Date = (DateTime)reader["budgetDate"],
                            Client = (string)reader["client"],
                            PayMethod = new OldPayMethod()
                            {
                                Id = (int)reader["idPaymentMethod"]
                            },
                            Active = (bool)reader["active"]
                        };

                        OldBudgetDetails detail = new OldBudgetDetails // 1.99 Creamos el objeto detalle factura
                        {
                            Id = (int)reader["idBudgetDetails"],
                            Article = new OldArticle
                            {
                                idArticle = (int)reader["idArticle"]
                            },
                            Quantity = (int)reader["quantity"],
                        };

                        budget.AddDetail(detail); // 1.101 Agregamos el detalle al factura
                        budgets.Add(budget); // 1.102 Agregamos el factura a la lista
                    }
                }
            }
            return budgets; // 1.103 Retornamos la lista de factura
        }

        public OldBudget GetById(int id) // 1.104 Implementamos el metodo GetById
        {
            OldBudget budget = null;
            using (var cmd = new SqlCommand("SP_RECUPERAR_FACTURA_POR_ID", _connection, _trasaction))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", id); // 1.105 Añadimos el parametro
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (budget == null) // 1.106 Si el presupuesto es nulo, lo creamos
                        {
                            budget = new OldBudget
                            {
                                Id = (int)reader["idBudget"],
                                Date = (DateTime)reader["budgetDate"],
                                Client = (string)reader["client"],
                                PayMethod = new OldPayMethod()
                                {
                                    Id = (int)reader["idPaymentMethod"]
                                },
                                Active = (bool)reader["active"]
                            };
                        }
                        OldBudgetDetails budgetDetail = new OldBudgetDetails
                        {
                            Id = (int)reader["idBudgetDetails"],
                            Article = new OldArticle
                            {
                                idArticle = (int)reader["idArticle"],
                            },
                            Quantity = (int)reader["quantity"],
                        };
                        budget.AddDetail(budgetDetail); // 1.107 Agregamos el detalle al presupuesto
                    }
                }
            }
            return budget; // 1.108 Retornamos el presupuesto
        }

        public bool Insert(OldBudget budget)
        {
            try
            {
                // Esto ya inserta la factura
                using (var cmd = new SqlCommand("SP_INSERTAR_FACTURA", _connection, _trasaction)) // Factura todo separado
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@client", budget.Client);
                    cmd.Parameters.AddWithValue("@idPaymentMethod", budget.PayMethod.Id);
                    cmd.Parameters.AddWithValue("@active", budget.Active);

                    SqlParameter param = new SqlParameter("@idBudget", SqlDbType.Int); // 1.109 Creamos el parametro de salida // Ver clase de pollioto del añao pasado del 30/08/2024 !!!
                    param.Direction = ParameterDirection.Output; // VER DESPUES !!!!!!!!!!!!!

                    cmd.Parameters.Add(param);

                    cmd.ExecuteNonQuery();

                    budget.Id = (int)param.Value; // 1.110 Asignamos el valor del parametro al Id del presupuesto
                }

                foreach (var detail in budget.GetDetails())
                {
                    using (var cmdDetail = new SqlCommand("SP_INSERTAR_DETALLE_FACTURA", _connection, _trasaction)) 
                    // Detalle de la factura | SIEMPRE _connection y _trasaction por el UnitOfWork
                    {
                        cmdDetail.CommandType = CommandType.StoredProcedure;
                        cmdDetail.Parameters.AddWithValue("@idArticle", detail.Article.idArticle);
                        cmdDetail.Parameters.AddWithValue("@quantity", detail.Quantity);
                        cmdDetail.Parameters.AddWithValue("@idBudget", budget.Id);

                        cmdDetail.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                // Loguear el error
                Console.WriteLine(ex);
                return false;
            }
        }

        public bool Update(OldBudget budget) // 1.111 Implementamos el metodo Update
        {
            try
            {
                using (var cmd = new SqlCommand("SP_ACTUALIZAR_FACTURA", _connection, _trasaction)) // Factura todo separado
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", budget.Id);
                    cmd.Parameters.AddWithValue("@cliente", budget.Client);
                    cmd.Parameters.AddWithValue("@formaPago", budget.PayMethod.Id);

                    cmd.ExecuteNonQuery();
                }

                using (var cmdDelete = new SqlCommand("SP_ELIMINAR_FACTURA_POR_ID", _connection, _trasaction))
                {
                    cmdDelete.Parameters.AddWithValue("@idFactura", budget.Id);

                    cmdDelete.ExecuteNonQuery();
                }
                foreach (var detail in budget.GetDetails())
                {
                    using (var cmdDetail = new SqlCommand("SP_INSERTAR_DETALLE_FACTURA", _connection, _trasaction)) // Detalle de la factura
                    {
                        cmdDetail.CommandType = CommandType.StoredProcedure;
                        cmdDetail.Parameters.AddWithValue("@idFactura", budget.Id);
                        cmdDetail.Parameters.AddWithValue("@idArticulo", detail.Article.idArticle);
                        cmdDetail.Parameters.AddWithValue("@cantidad", detail.Quantity);

                        cmdDetail.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                // Loguear el error
                return false;
            }
        }
        public bool Delete(int id)
        {
            try
            {
                using (var cmd = new SqlCommand("SP_ELIMINAR_FACTURA_POR_ID", _connection, _trasaction)) // 1.112 Usamos el SP para eliminar la factura por ID -- Elimina todos los detalles en cascada los detalles tambien
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idFactura", id); // 1.113 Añadimos el parametro

                    cmd.ExecuteNonQuery(); // 1.114 Ejecutamos el comando
                }
                return true; // 1.115 Si todo sale bien, retornamos true
            }
            catch
            {
                // Loguear el error
                return false; // 1.116 Si hay un error, retornamos false
            }
        }
    }
}