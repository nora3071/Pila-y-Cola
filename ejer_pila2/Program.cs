using System;
using System.Collections.Generic;

class PilaDePalabras
{
    static void Main()
    {
        Stack<string> pila = new Stack<string>();

        // 2. Solicitar al usuario que ingrese cinco palabras
        Console.WriteLine("Ingresa cinco palabras:");
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Palabra {i}: ");
            string palabra = Console.ReadLine();
            pila.Push(palabra); // 3. Insertar en la pila
        }

        // 4. Mostrar las palabras en orden inverso
        Console.WriteLine("\nPalabras en orden inverso:");
        if (pila.Count == 0)
        {
            Console.WriteLine("La pila está vacía."); // 5. Mensaje si está vacía
        }
        else
        {
            foreach (string palabra in pila)
            {
                Console.WriteLine(palabra);
            }
        }

        // 6. Eliminar una palabra de la pila
        Console.WriteLine("\n¿Deseas eliminar la última palabra ingresada? (s/n)");
        string respuesta = Console.ReadLine();
        if (respuesta.ToLower() == "s")
        {
            if (pila.Count > 0)
            {
                string eliminada = pila.Pop();
                Console.WriteLine($"Palabra eliminada: {eliminada}");
            }
            else
            {
                Console.WriteLine("No se puede eliminar, la pila está vacía.");
            }
        }

        // Mostrar pila final
        Console.WriteLine("\nContenido final de la pila:");
        if (pila.Count == 0)
        {
            Console.WriteLine("La pila está vacía.");
        }
        else
        {
            foreach (string palabra in pila)
            {
                Console.WriteLine(palabra);
            }
        }
    }
}
