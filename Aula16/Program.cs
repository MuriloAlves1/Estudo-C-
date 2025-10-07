namespace Aula16;

public class Program
{
    public static void Main()
    {
        // 1.Declaração Array
        string[] fruits = { "Maça", "Banana", "Caju", "Manga"};

  
        // 2.Acessar valores
        Console.WriteLine(fruits[0]);


        Console.WriteLine("\n===============================");
        Console.WriteLine("LISTA FRUTAS FOR-EACH");

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }


        // 3.Contagem de Indices
        Console.WriteLine("\nQUANTIDADE DE FRUTAS: " + fruits.Length);


        // 4.Alterar valores
        Console.WriteLine("\nValor antes da alteração: " + fruits[1]);
        fruits[1] = "Abacaxi";

        Console.WriteLine("Valor após alteração: " + fruits[1]);


        // 5.Declaração sem inicializar
        int[] numbers = new int[3];
        numbers[0] = 10;
        numbers[1] = 20; 
        numbers[2] = 30;

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}