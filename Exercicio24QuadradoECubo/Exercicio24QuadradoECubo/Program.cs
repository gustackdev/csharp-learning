using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Insira um número inteiro positivo: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("\nNúmero | Quadrado | Cubo");

        for (int i = 1; i <= n; i++)
        {
            int quadrado = i * i;
            int cubo = i * i * i;

            Console.WriteLine($"{i} {quadrado} {cubo}");
        }

        Console.WriteLine("\nPressione qualquer tecla para encerrar...");
        Console.ReadKey();
    }
}