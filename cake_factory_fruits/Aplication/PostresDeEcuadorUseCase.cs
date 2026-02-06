using System.Collections.Generic;
using cake_factory_fruits.entities;
using System.Linq;

namespace cake_factory_fruits.Aplication
{
    public class PostresDeEcuadorUseCase : IPostresDeEcuador
    {
        private readonly IConsultarPostres _consultarPostres;

        public PostresDeEcuadorUseCase()
        {
            _consultarPostres = new ConsultarPostresUseCase();
        }

        public List<Postre> ConsultarPostresDeEcuador()
        {
            var allPostres = _consultarPostres.ConsultarPostres();
            return allPostres.Where(p => p.PaisDeOrigen == "Ecuador").ToList();
        }
    }
}
