using ApiConciertos.Models;
using ApiConciertos.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiConciertos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConciertosController : ControllerBase
    {
        private RepositoryConciertos repo;

        public ConciertosController(RepositoryConciertos repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<List<CategoriaEvento>>> Categorias()
        {
            return await this.repo.GetCategoriasAsync();
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<List<Evento>>> Eventos()
        {
            return await this.repo.GetEventosAsync();
        }

        [HttpGet]
        [Route("[action]/{idCategoria}")]
        public async Task<ActionResult<List<Evento>>> EventosCategoria(int idCategoria)
        {
            return await this.repo.GetEventosByCategoriaAsync(idCategoria);
        }
    }
}
