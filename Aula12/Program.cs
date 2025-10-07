namespace Aula12;


public class Program
{
    public static void Main()
    {
        int i = 0;

        //WHILE = ENQUANTO
        while (i <= 5)
        {
            Console.WriteLine("Loop Infinito");
            i++;
            if(i == 6)
            {
                Console.WriteLine("Loop acabou");
            }
        }
    }
}