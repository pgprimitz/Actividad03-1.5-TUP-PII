using Microsoft.AspNetCore.Mvc;
using WebAPI.Data.Models;
using WebAPI.Data.Repositories;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BudgetsController : ControllerBase
    {
// ------------------------------------------------------ //

        // 2.007 Creamos el repositorio
        private readonly IBudgetRepository budgetRepository;

        // 2.008 Instanciamos el repositorio
        public BudgetsController(IBudgetRepository repository)
        {
            budgetRepository = repository;
        }

// ------------------------------------------------------ //

        // 2.021 Implementamos los metodos GetAll
        [HttpGet("GetAll")]
        public IActionResult Get()
        {
            try
            {
                return Ok(budgetRepository.GetAll());
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al acceder a los datos !!!" });
            }
        }

        // 2.021 Implementamos los metodos GetByID
        [HttpGet("GetByID"+"{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(budgetRepository.GetById(id));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al acceder a los datos !!!" });
            }
        }

        // 2.022 Implementamos el metodo Insert
        [HttpPost("InsertBudget")]
        public IActionResult Post([FromBody] Budget budget)
        {
            try
            {
                return Ok(budgetRepository.Insert(budget));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al acceder a los datos !!!" });
            }
        }

        // 2.023 Implementamos el metodo Update
        [HttpPut("UpdateBudget")]
        public IActionResult Put(int id, [FromBody] Budget budgetUpdate)
        {
            try
            {
                if (id != budgetUpdate.IdBudget)
                {
                    return BadRequest("El codigo de factura no coincide con alguna existente");
                }
                var budUpdt = budgetRepository.Update(budgetUpdate);
                if (budUpdt == null)
                {
                    return Ok("Factura actualizada correctamente!");
                }
                return BadRequest("El codigo de factura no coincide con alguna existente");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al acceder a los datos !!!" });
            }
        }

        // 2.024 Implementamos el metodo Delete
        [HttpDelete("DeleteBudget/"+"{id}")]
        public IActionResult Delete(int id, [FromBody] Budget budgetDelete)
        {
            try
            {
                var budDel = budgetRepository.Delete(id);

                if (budDel)
                {
                    return Ok("Factura eliminada correctamente!");
                }
                return BadRequest("El codigo de factura no coincide con alguna existente");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al acceder a los datos !!!" });
            }
        }
    }
}
