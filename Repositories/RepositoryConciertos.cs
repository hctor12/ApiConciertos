using ApiConciertos.Data;
using ApiConciertos.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiConciertos.Repositories
{
    public class RepositoryConciertos
    {
        private ConciertosContext context;

        public RepositoryConciertos(ConciertosContext context)
        {
            this.context = context;
        }

        public async Task<List<CategoriaEvento>> GetCategoriasAsync()
        {
            return await this.context.Categorias.ToListAsync();
        }

        public async Task<List<Evento>> GetEventosAsync()
        {
            return await this.context.Eventos.ToListAsync();
        }

        public async Task<List<Evento>> GetEventosByCategoriaAsync(int idCategoria)
        {
            return await this.context.Eventos
                .Where(x => x.IdCategoria == idCategoria)
                .ToListAsync();
        }
    }
}
