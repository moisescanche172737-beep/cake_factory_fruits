using System.Collections.Generic;
using cake_factory_fruits.entities;
using System.Linq;

namespace cake_factory_fruits.Aplication
{
    public class FrutasDeNoruegaUseCase : IFrutasDeNoruega
    {
        private readonly IConsultarFrutas _consultarFrutas;

        public FrutasDeNoruegaUseCase()
        {
            _consultarFrutas = new ConsultarFrutasUseCase();
        }

        public List<Fruta> ConsultarFrutasDeNoruega()
        {
            var allFrutas = _consultarFrutas.ConsultarFrutas();
            return allFrutas.Where(f => f.PaisDeOrigen == "Noruega").ToList();
        }
    }
}
