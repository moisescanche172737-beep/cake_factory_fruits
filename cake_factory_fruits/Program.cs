using System;
using System.Collections.Generic;
using cake_factory_fruits.Aplication;
using cake_factory_fruits.entities;

namespace cake_factory_fruits
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Consultando Frutas ---");
            IConsultarFrutas consultarFrutas = new ConsultarFrutasUseCase();
            List<Fruta> frutas = consultarFrutas.ConsultarFrutas();

            if (frutas.Count == 0)
            {
                Console.WriteLine("No se encontraron frutas.");
            }
            else
            {
                foreach (var fruta in frutas)
                {
                    Console.WriteLine($"- Nombre: {fruta.Nombre}, Tipo: {fruta.Tipo}, País: {fruta.PaisDeOrigen}, Sabor: {fruta.Sabor}, Color: {fruta.Color}");
                }
            }

            Console.WriteLine("\n--- Consultando Postres ---");
            IConsultarPostres consultarPostres = new ConsultarPostresUseCase();
            List<Postre> postres = consultarPostres.ConsultarPostres();

            if (postres.Count == 0)
            {
                Console.WriteLine("No se encontraron postres.");
            }
            else
            {
                foreach (var postre in postres)
                {
                    Console.WriteLine($"- Nombre: {postre.Nombre}, Descripción: {postre.Descripcion}, Calorías: {postre.Calorias}, Precio: {postre.Precio:C}, País: {postre.PaisDeOrigen}");
                    if (postre.Frutas != null && postre.Frutas.Any())
                    {
                        Console.WriteLine("  Frutas en el postre:");
                        foreach (var fruta in postre.Frutas)
                        {
                            Console.WriteLine($"    - {fruta.Nombre} ({fruta.Tipo})");
                        }
                    }
                    else
                    {
                        Console.WriteLine("  No hay frutas asociadas a este postre.");
                    }
                }
            }
            Console.WriteLine("\n--- Consultando Frutas de Noruega ---");
            IFrutasDeNoruega frutasDeNoruega = new FrutasDeNoruegaUseCase();
            List<Fruta> norwegianFrutas = frutasDeNoruega.ConsultarFrutasDeNoruega();

            if (norwegianFrutas.Count == 0)
            {
                Console.WriteLine("No se encontraron frutas de Noruega.");
            }
            else
            {
                foreach (var fruta in norwegianFrutas)
                {
                    Console.WriteLine($"- Nombre: {fruta.Nombre}, Tipo: {fruta.Tipo}, País: {fruta.PaisDeOrigen}, Sabor: {fruta.Sabor}, Color: {fruta.Color}");
                }
            }

            Console.WriteLine("\n--- Consultando Postres de Ecuador ---");
            IPostresDeEcuador postresDeEcuador = new PostresDeEcuadorUseCase();
            List<Postre> ecuadorianPostres = postresDeEcuador.ConsultarPostresDeEcuador();

            if (ecuadorianPostres.Count == 0)
            {
                Console.WriteLine("No se encontraron postres de Ecuador.");
            }
            else
            {
                foreach (var postre in ecuadorianPostres)
                {
                    Console.WriteLine($"- Nombre: {postre.Nombre}, Descripción: {postre.Descripcion}, Calorías: {postre.Calorias}, Precio: {postre.Precio:C}, País: {postre.PaisDeOrigen}");
                    if (postre.Frutas != null && postre.Frutas.Any())
                    {
                        Console.WriteLine("  Frutas en el postre:");
                        foreach (var fruta in postre.Frutas)
                        {
                            Console.WriteLine($"    - {fruta.Nombre} ({fruta.Tipo})");
                        }
                    }
                    else
                    {
                        Console.WriteLine("  No hay frutas asociadas a este postre.");
                    }
                }
            }
        }
    }
}
