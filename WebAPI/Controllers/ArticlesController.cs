using Microsoft.AspNetCore.Mvc;
using WebAPI.Data.Models;
using WebAPI.Data.Repositories;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {
// ------------------------------------------------------ //

        // 2.007 Creamos el repositorio
        private readonly IArticleRepository articleRepository;

        // 2.008 Instanciamos el repositorio
        public ArticlesController(IArticleRepository repository)
        {
            articleRepository = repository;
        }

// ------------------------------------------------------ //

        // 2.009 Implementamos los metodos GetAll
        [HttpGet("GetAll")]
        public IActionResult Get()
        {
            try
            {
                return Ok(articleRepository.GetAll());
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al acceder a los datos !!!" });
            }
        }

        // 2.010 Implementamos el metodo GetByID
        [HttpGet("GetByID/"+"{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                return Ok(articleRepository.GetById(id));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al acceder a los datos !!!" });
            }
        }

        // 2.011 Implementamos el metodo Save / Update
        [HttpPost("SaveArticle")]
        public IActionResult Post([FromBody] Article article)
        {
            try
            {
                return Ok(articleRepository.Save(article));
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al guardar los datos !!!" });
            }
        }

        // 2.012 Implementamos el metodo Delete
        [HttpPut("UpdateArticle")]
        public IActionResult Put(int id, [FromBody] Article articleUpdate)
        {
            try
            {
                if(id != articleUpdate.IdArticle)
                {
                    return BadRequest("El codigo de articulo no coincide con alguno existente");
                }
                var artUpt = articleRepository.Save(articleUpdate);
                if (artUpt != null)
                {
                    return Ok("Articulo actualizado correctamente!");
                }
                return BadRequest("El codigo de articulo no coincide con alguno existente");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al guardar los datos !!!" });
            }
        }

        // 2.013 Implementamos el metodo Delete
        [HttpDelete("DeleteArticle/" + "{id}")]
        public IActionResult Delete(int id, [FromBody] Article articleDelete)
        {
            try
            {
                var artDlt = articleRepository.Delete(id);

                if (artDlt)
                {
                    return Ok("Articulo eliminado correctamente!");
                }
                return BadRequest("El codigo de articulo no coincide con alguno existente");
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { menssage = "Error al guardar los datos !!!" });
            }
        }
    }
}
