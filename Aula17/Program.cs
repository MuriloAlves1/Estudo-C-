using System.Collections.Generic;

namespace Aula17;

public class Program
{
    public static void Main()
    {
        string separator = "\n==================================";

        // 1.Declaração com inicialização de valores

        List<string> fruits = new List<string>()
        {
            "Manga",
            "Abacate",
            "Pera"
        };

        Console.WriteLine(separator);

        foreach (string item in fruits)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine(separator);

        // 2. Acessar itens

        Console.WriteLine(fruits[0]);


        // 3.Adicionar itens

        fruits.Add("Limao");
        fruits.Add("Laranja");

        foreach (string item in fruits)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine(separator);

        // 4.Remover itens

        fruits.Remove("Limao");

        foreach (string item in fruits)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine(separator);

        // 5.Contagem de elementos

        Console.WriteLine("Quantidade de Frutas: " + fruits.Count);

        Console.WriteLine(separator);

        // 6.Modificar um elemento

        fruits[2] = "Maracujá";

        foreach (string item in fruits)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine(separator);


        // 7. Limpar Lista

        fruits.Clear();

        foreach (string item in fruits)
        {
            Console.WriteLine(item);
        }

        // 8. Declaração sem inicializar

        List<int> numbers = new List<int>();

        numbers.Add(1);
        numbers.Add(2);
        numbers.Add(3);

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}