public class Program
{
    public static void Main()
    {
        Console.WriteLine("OPERADORES LÓGICOS");
        Console.WriteLine("========================================");

        bool isLogged = true;
        bool hasAdminAcess = false;

        Console.WriteLine("\nINFORMAÇÕES DO USUÁRIO");
        Console.WriteLine("Usuário logado: " + isLogged);
        Console.WriteLine("Acesso ao painel de administrador: " + hasAdminAcess);

        Console.WriteLine("\n========================================");

         
        //Operador (&&) - E
        Console.WriteLine("OPERADOR (&&) = E");
        if (isLogged & hasAdminAcess)
        {
            Console.WriteLine("Acesso ao painel de administrador concedido");
        }
        else
        {
            Console.WriteLine("Acesso ao painel de administrador negado");
        }


        //Operador (||) - OU
        Console.WriteLine("\nOPERADOR (||) = OU");
        if (isLogged || hasAdminAcess)
        {
            Console.WriteLine("Acesso ao sistema concedido");
        }
        else
        {
            Console.WriteLine("Acesso ao sistema negado");
        }

        //Operador (!) - NÃO
        Console.WriteLine("\nOPERADOR (!) = NÃO");
        if (!isLogged)
        {
            Console.WriteLine("Usuário não esta logado");
        }
        else
        {
            Console.WriteLine("Usuário esta logado");
        }
    }
}