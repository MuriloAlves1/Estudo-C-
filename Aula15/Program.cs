namespace Aula15;

public class Program
{
    public static void Main()
    {
        //FOR EACH


        //Coleções (Listas)
        List<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        foreach (int i in list)
        {

            //Faça algo
            Console.WriteLine(i);
        }
    }
}