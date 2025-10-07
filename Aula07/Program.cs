namespace Aula07;

public class Program
{
    public static void Main()
    {
        //AULA DE OPERADORES DE ATRIBUIÇÃO

        Console.WriteLine("OPERADORES DE ATRIBUIÇÃO");
        Console.WriteLine("=========================================");

        int x = 10;
        Console.WriteLine("Valor Inicial de X: " + x);



        //ATRIBUIÇÃO SIMPLES
        x = 20;
        Console.WriteLine("\nAtribuição simples: variavel = novo valor ");
        Console.WriteLine("Valor novo X: " + x);


         
        //ATRIBUIÇÃO COMPOSTA (INCREMENTO)
        x++; //Equivale a x + 1 
       Console.WriteLine("\nAtribuição composta incremento: variavel++");
       Console.WriteLine("Valor novo X: " + x);

        //ATRIBUIÇÃO COMPOSTA (+ * -) Serve pra Multiplicar,diminuir e adicionar
        x += 10; //Equivale x + 10
        Console.WriteLine("\nAtribuição composta: variavel+10");
        Console.WriteLine("Valor novo X: " + x);
    }
}