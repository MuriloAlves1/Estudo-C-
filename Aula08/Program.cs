using System.ComponentModel;

namespace Aula08;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("OPERADORES RELACIONAIS");
        Console.WriteLine("=====================================================");

        Console.WriteLine("Digite 1 valor");
        int x = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Digite 2 valor");
        int y = Convert.ToInt32(Console.ReadLine());

        string result;

        //Operador de Igualdade (==)
        if(x == y)
        {
            result = "É igual";
        }else
        {
            result = "É Diferente";
        }
        Console.WriteLine("\n" + result);



        //Operador de Diferença (!=)
        if (x != y)
        {
            result = "É diferente";
        }
        else
        {
            result = "É ígual";
        }
        Console.WriteLine("\n" + result);




    }
}