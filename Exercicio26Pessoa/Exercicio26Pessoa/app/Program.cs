using System;
using Exercicio26Pessoa.model;

namespace Exercicio26Pessoa.app
{
    public class Program
    {
        static void Main(string[] args)
        {
            Pessoa a, b = new Pessoa();

            a = new Pessoa();
            b = new Pessoa();

            Console.WriteLine("Digite o nome da PRIMEIRA pessoa:");
            a.Nome = Console.ReadLine();
            Console.WriteLine("Digite a idade da PRIMEIRA pessoa:");
            a.Idade = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o nome da SEGUNDA pessoa:");
            b.Nome = Console.ReadLine();
            Console.WriteLine("Digite a idade da SEGUNDA pessoa:");
            b.Idade = int.Parse(Console.ReadLine());

            if (a.Idade > b.Idade)
            {
                Console.WriteLine($"A pessoa mais velha é {a.Nome} com {a.Idade} anos.");
            }
            else if (b.Idade > a.Idade)
            {
                Console.WriteLine($"A pessoa mais velha é {b.Nome} com {b.Idade} anos.");
            }
            else
            {
                Console.WriteLine($"As duas pessoas têm a mesma idade de {a.Idade} anos.");
            }
        }
    }
}