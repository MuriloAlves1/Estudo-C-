namespace Aula24;

public class Program
{ 
    public static void Main()
    {
        //1. Criar instância da classe Person
        Person person = new Person();


        //2. Métodos
        Console.WriteLine("Digite uma idade: ");
        int age = Convert.ToInt32(Console.ReadLine());

        bool IfLegalPerson = person.IfLegalPerson(age);

        if (IfLegalPerson == true)
        {
            Console.WriteLine("Você é maior de idade: " + age);
        }
        else
        {
            Console.WriteLine("Você é menor de idade: " + age);
        }


        //3. Método refatorado

        string IfLegalPersonRefactor = person.IfLegalPersonRefactor(age);
        Console.WriteLine(IfLegalPersonRefactor);
    }

}