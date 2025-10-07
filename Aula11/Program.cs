namespace Aula11;

public class Program
{
    public static void Main()
    {
        //EX 1
        int number = 1;
        switch (number)
        {
            case 1: Console.WriteLine("O numero é 1");
                break;
            case 2: Console.WriteLine("O numero é 2");
                break;
        }


        bool Condicional = false;
        switch (Condicional)
        {
            case true:
                Console.WriteLine("TRUE");
                break;
            case false:
                Console.WriteLine("FALSE");
                break;
        }


        //EX 2
        Console.WriteLine("\nDIA DA SEMANA");
        Console.WriteLine("Digite um número de 1 a 7");
        int dayOfWeek = Convert.ToInt32(Console.ReadLine());

        switch (dayOfWeek)
        {
            case 1: Console.WriteLine("Dia da semana é Domingo");
                break;

            case 2: Console.WriteLine("Dia da semana é Segunda-Feira");
                break;

            case 3: Console.WriteLine("Dia da semana é Terça-Feira");
                break;

            case 4:
                Console.WriteLine("Dia da semana é Quarta-Feira");
                break;

            case 5:
                Console.WriteLine("Dia da semana é Quinta-Feira");
                break;

            case 6:
                Console.WriteLine("Dia da semana é Sexta-Feira");
                break;

            case 7:
                Console.WriteLine("Dia da semana é Sabado");
                break;

            default: Console.WriteLine("Dia invalido");
                break;
        }



        bool action = true;
        //EX 3
        while (true)
        {
            Console.WriteLine("DESEMPENHO ESCOLAR");
            Console.WriteLine("Digite sua Nota");
            int score = Convert.ToInt32(Console.ReadLine());

            switch (score)
            {
                case 10:
                case 9:
                    Console.WriteLine("ÓTIMA NOTA");
                    break;
                case 8:
                case 7:
                    Console.WriteLine("BOA NOTA");
                    break;
                case 6:
                case 5:
                    Console.WriteLine("MÉDIA");
                    break;
                default:
                    Console.WriteLine("BAIXA");
                    break;
            }
        }


    }
}