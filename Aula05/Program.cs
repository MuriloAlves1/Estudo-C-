using System.ComponentModel;

namespace Aula05;

public class Program
{
    public static void Main()
    {
        int number1 = 10;
        int number2 = 20;

        int sum = number1 + number2;
        int subtraction = number1 - number2;
        int division = number2 / number1;
        int multiplication = number2 * number1;
        int module  = number1 % number2;
        Console.WriteLine("O valor da soma: " + sum);
        Console.WriteLine("O Valor da subtração:" + subtraction);
        Console.WriteLine("O Valor da divisão: " + division);
        Console.WriteLine("O Valor da multiplicação: " + multiplication);
        Console.WriteLine("O resto da divisão: " + module);

        //===========================================================================================

        Console.WriteLine("=====CALCULADORA=====");
        int valor1 = Convert.ToInt32(Console.ReadLine());
        int valor2 = Convert.ToInt32(Console.ReadLine());
        int valor3 = valor1 + valor2;
        Console.WriteLine("O valor da soma de valor1 + valor2 é igual a: " + valor3);
    }
}