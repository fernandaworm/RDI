using System;

namespace TabuadaProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Tabuada ===");
            Console.Write("Digite um número inteiro: ");

            string entrada = Console.ReadLine() ?? "";
            int numero;

            if (int.TryParse(entrada, out numero))
            {
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{numero} x {i} = {numero * i}");
                }
            }
            else
            {
                Console.WriteLine("Número inválido.");
            }

            Console.WriteLine("Pressione ENTER para sair...");
            Console.ReadLine();
        }
    }
}
