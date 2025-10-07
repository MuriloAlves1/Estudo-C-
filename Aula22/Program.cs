namespace Aula22;

public class Program
{
    public static void Main()
    {
        //1. Instancia (OBJETO) da classe Cake - 'New'
        var cakeStrawberry = new Cake();

        //2. Setar as informações do nosso bolo de monrago
        cakeStrawberry.Id = 472;
        cakeStrawberry.Name = "Bolo de morango recheado";
        cakeStrawberry.Description = "Intolerantes a lactose, não consumir";
        cakeStrawberry.Value = 30;
        cakeStrawberry.IsFilling = true;

        //======================================================================
        var cakeChocolate = new Cake();

        //2. Setar as informações do nosso bolo de monrago
        cakeChocolate.Id = 519;
        cakeChocolate.Name = "Bolo de Chocolate recheado";
        cakeChocolate.Description = "Cacau meio amrargo 30%";
        cakeChocolate.Value = 40;
        cakeChocolate.IsFilling = false;

        //3. Mostrar o usuário

        List <Cake> cakeList = new List<Cake>();
        cakeList.Add(cakeStrawberry);
        cakeList.Add (cakeChocolate);



        foreach (Cake cake in cakeList)
        {
            Console.WriteLine("Id: " + cake.Id);
            Console.WriteLine("Nome: " + cake.Name);
            Console.WriteLine("Descrição: " + cake.Description);
            Console.WriteLine("Valor: " + cake.Value);
            Console.WriteLine("Cobertura: " + cake.IsFilling);
            Console.WriteLine("\n================================");
        }

    }
}