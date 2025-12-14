using System;
using System.Collections.Generic;

class ColaDinamica
{
    static void Main()
    {
        Queue<int> cola = new Queue<int>();

        cola.Enqueue(5);
        cola.Enqueue(15);
        cola.Enqueue(25);

        Console.WriteLine("Elemento eliminado: " + cola.Dequeue());

        Console.WriteLine("Elementos de la cola:");
        foreach (int item in cola)
        {
            Console.WriteLine(item);
        }
    }
}