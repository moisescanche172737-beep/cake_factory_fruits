using System;
using System.Collections.Generic;
using cake_factory_fruits.entities;

namespace cake_factory_fruits.Aplication
{
    public class ConsultarFrutasUseCase : IConsultarFrutas
    {
        public List<Fruta> ConsultarFrutas()
        {
            var frutas = new List<Fruta>();
            var random = new Random();

            string[] nombres = { "Manzana", "Plátano", "Fresa", "Mango", "Uva", "Piña", "Cereza" };
            string[] tipos = { "Fruta de árbol", "Fruta tropical", "Baya", "Cítrico" };
            string[] paises = { "México", "Colombia", "España", "Ecuador", "Perú", "Chile", "Noruega" };
            string[] sabores = { "Dulce", "Ácido", "Agrio", "Amargo" };
            string[] colores = { "Rojo", "Verde", "Amarillo", "Azul", "Morado", "Naranja" };

            for (int i = 0; i < 15; i++) // Generate 15 random fruits
            {
                frutas.Add(new Fruta
                {
                    Nombre = nombres[random.Next(nombres.Length)],
                    Tipo = tipos[random.Next(tipos.Length)],
                    PaisDeOrigen = paises[random.Next(paises.Length)],
                    Sabor = sabores[random.Next(sabores.Length)],
                    Color = colores[random.Next(colores.Length)]
                });
            }

            // Add a guaranteed fruit from Noruega
            frutas.Add(new Fruta
            {
                Nombre = "Cloudberry",
                Tipo = "Baya",
                PaisDeOrigen = "Noruega",
                Sabor = "Agrio",
                Color = "Naranja"
            });

            return frutas;
        }
    }
}

