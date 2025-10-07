namespace Aula06;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Verificadores de Números Pares ou Ímpares");
        Console.WriteLine("Digite um número");
        int valor = Convert.ToInt32(Console.ReadLine());

        int result = valor % 2;

        if(result == 0)
        {
            Console.WriteLine("O número é par");
        }else
        {
            Console.WriteLine("O número é impar");
        }
    }
}