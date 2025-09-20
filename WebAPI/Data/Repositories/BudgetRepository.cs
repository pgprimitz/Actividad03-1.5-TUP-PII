using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using WebAPI.Data.Models;

namespace WebAPI.Data.Repositories
{
    public class BudgetRepository : IBudgetRepository
    {
// ------------------------------------------------------ //

        // 2.014 Creamos la dbContext
        private readonly FacturacionDbContext dbContext;

        // 2.015 Instanciamos el dbContext
        public BudgetRepository(FacturacionDbContext context)
        {
            dbContext = context;
        }

// ------------------------------------------------------ //

        // 2.016 Traemos todos las facturas y que este referencia a los detalles
        public List<Budget>? GetAll()
        {
            var lstBudget = dbContext.Budgets.Include(f => f.BudgetsDetails).ToList();

            if (lstBudget.Count > 0 && lstBudget != null)
            {
                return lstBudget;
            }
            return null;
        }

        // 2.017 Buscamos el presupuesto por ID y que este referencia a los detalles
        public Budget? GetById(int id)
        {
            var lstBudgetByID = dbContext.Budgets.Include(f => f.BudgetsDetails).FirstOrDefault(b => b.IdBudget == id);

            if (lstBudgetByID != null)
            {
                return lstBudgetByID;
            }
            return null;
        }

        // 2.018 Insertar presupuesto
        public bool Insert(Budget budget)
        {
            if (budget.IdBudget == 0)
            {
                dbContext.Budgets.Add(budget);
            }
            else
            {
                dbContext.Budgets.Update(budget);
            }
            return dbContext.SaveChanges() > 0;
        }


        // 2.019 Actualizar presupuesto
        public bool Update(Budget budget)
        {
            if (budget.IdBudget == 0)
            {
                dbContext.Budgets.Add(budget);
            }
            else
            {
                dbContext.Budgets.Update(budget);
            }
            return dbContext.SaveChanges() > 0;
        }

        // 2.020 Eliminar presupuesto
        public bool Delete(int id)
        {
            var budgetDelete = dbContext.Budgets.Find(id);

            if (id == null)
            {
                return false;
            }
            else
            {
                dbContext.Remove(budgetDelete);
                dbContext.SaveChanges();
                return true;
            }
        }
    }
}
