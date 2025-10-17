using System;
using System.Collections.Generic;

class ColaDeImpresion
{
    static void Main()
    {
        Queue<string> colaImpresion = new Queue<string>();

        Console.WriteLine("Simulación de Cola de Impresión");
        Console.WriteLine("Ingresa los nombres de los documentos a imprimir (escribe 'fin' para terminar):");

        // 2. Ingreso de documentos
        while (true)
        {
            Console.Write("Documento: ");
            string documento = Console.ReadLine();

            if (documento.ToLower() == "fin")
                break;

            colaImpresion.Enqueue(documento); // Agregar a la cola
        }

        // 3. Mostrar cola completa
        Console.WriteLine("\nDocumentos en cola:");
        if (colaImpresion.Count == 0)
        {
            Console.WriteLine("No hay documentos pendientes.");
        }
        else
        {
            foreach (string doc in colaImpresion)
            {
                Console.WriteLine("- " + doc);
            }

            // 4. Atender el primer documento
            string impreso = colaImpresion.Dequeue();
            Console.WriteLine($"\nImprimiendo: {impreso}");

            // 5. Mostrar documentos restantes
            Console.WriteLine("\nDocumentos restantes en la cola:");
            if (colaImpresion.Count == 0)
            {
                Console.WriteLine("No hay documentos pendientes.");
            }
            else
            {
                foreach (string doc in colaImpresion)
                {
                    Console.WriteLine("- " + doc);
                }
            }
        }
    }
}
