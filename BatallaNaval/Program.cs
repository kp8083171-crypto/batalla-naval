using System;

class Program
{
    // Función para dibujar el mapa
    static void DibujarMapa(int[,] mapa)
    {
        Console.WriteLine("\n  0 1 2 3 4");
        for (int i = 0; i < 5; i++)
        {
            Console.Write(i + " ");
            for (int j = 0; j < 5; j++)
            {
                char simbolo;
                switch (mapa[i, j])
                {
                    case 1: simbolo = 'B'; break; // Barco
                    case 8: simbolo = 'X'; break; // Impacto
                    case 9: simbolo = 'O'; break; // Fallo
                    default: simbolo = '~'; break; // Agua
                }
                Console.Write(simbolo + " ");
            }
            Console.WriteLine();
        }
    }

    static void Main()
    {
        // 1. Declarar la matriz de 5x5
        int[,] oceano = new int[5, 5];

        // 2. Posicionar 3 barcos manualmente
        oceano[1, 2] = 1;
        oceano[3, 4] = 1;
        oceano[4, 0] = 1;

        Console.WriteLine("¡Océano generado y flota desplegada!");

        // 3. Mostrar el radar inicial
        DibujarMapa(oceano);
    }
}
