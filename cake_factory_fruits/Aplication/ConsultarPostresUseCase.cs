using System;
using System.Collections.Generic;
using cake_factory_fruits.entities;
using System.Linq; // Added for .Take() method

namespace cake_factory_fruits.Aplication
{
    public class ConsultarPostresUseCase : IConsultarPostres
    {
        public List<Postre> ConsultarPostres()
        {
            var postres = new List<Postre>();
            var random = new Random();

            // Get a list of fruits to associate with desserts
            var consultarFrutasUseCase = new ConsultarFrutasUseCase();
            var availableFrutas = consultarFrutasUseCase.ConsultarFrutas();

            string[] nombres = { "Tarta de Frutas", "Pastel de Chocolate", "Mousse de Limón", "Flan de Vainilla", "Gelatina Arcoíris" };
            string[] descripciones = { "Delicioso postre casero", "Receta tradicional", "Ligero y refrescante", "El favorito de la abuela" };
            string[] paises = { "Francia", "Italia", "México", "USA", "Argentina", "Ecuador" };

            for (int i = 0; i < 10; i++) // Generate 10 random desserts
            {
                var selectedFrutas = new List<Fruta>();
                // Only select fruits if available
                if (availableFrutas.Any())
                {
                    int numberOfFruits = random.Next(1, availableFrutas.Count + 1); // Select 1 to all available fruits
                    // Randomly select fruits without repetition
                    var shuffledFrutas = availableFrutas.OrderBy(x => random.Next()).ToList();
                    selectedFrutas = shuffledFrutas.Take(numberOfFruits).ToList();
                }

                postres.Add(new Postre
                {
                    Nombre = nombres[random.Next(nombres.Length)],
                    Descripcion = descripciones[random.Next(descripciones.Length)],
                    Calorias = random.Next(150, 600), // Random calories between 150 and 600
                    Precio = Math.Round((decimal)(random.NextDouble() * (15.0 - 5.0) + 5.0), 2), // Random price between 5.00 and 15.00
                    PaisDeOrigen = paises[random.Next(paises.Length)],
                    Frutas = selectedFrutas
                });
            }

            // Add a guaranteed dessert from Ecuador
            postres.Add(new Postre
            {
                Nombre = "Figada Ecuatoriana",
                Descripcion = "Dulce tradicional de higos",
                Calorias = 350,
                Precio = 8.50M,
                PaisDeOrigen = "Ecuador",
                Frutas = availableFrutas.Where(f => f.Nombre == "Higo" || f.Nombre == "Uva").ToList() // Assuming some fruits might be figs or grapes
            });

            return postres;
        }
    }
}
