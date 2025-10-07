namespace Aula04;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("------------LOGIN------------");

        //Solicitar Login
        Console.WriteLine("Login");
        string Nome = Console.ReadLine();

        //Solicitar Senha
        Console.WriteLine("Insira senha");
        int Senha = Convert.ToInt32(Console.ReadLine());

        //Retorno
        Console.WriteLine("Nome do usuário: " + Nome);
        Console.WriteLine("Senha: " + Senha);



        //Console.ReadLine só leve tipo STRING
        
    }
}