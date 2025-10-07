public class Program
{
    public static void Main()
    {

        bool ContinueOperations = true;

        while (ContinueOperations)
        {
            Console.WriteLine("\nCALCULADORA IF-ELSE");
            Console.WriteLine("=============================================================");

            Console.WriteLine("Digite Primeiro Valor");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("\nDigite Segundo Valor");
            double num2 = Convert.ToDouble(Console.ReadLine());

            //SELECIONAR OPERAÇÃO

            Console.WriteLine("\nEscolha tipo de Operação");
            Console.WriteLine("1. Adição (+)");
            Console.WriteLine("2. Subtração (-)");
            Console.WriteLine("3. Multiplicação (*)");
            Console.WriteLine("4. Divisão (/)");
            int options = Convert.ToInt32(Console.ReadLine());

            //IF ELSE

            if (options == 1)
            {
                Console.WriteLine("Soma = " + (num1 + num2));
            }
            else if (options == 2)
            {

                Console.WriteLine("Subtração = " + (num1 - num2));
            }
            else if (options == 3)
            {

                Console.WriteLine("Multiplicação = " + (num1 * num2));
            }
            else if (options == 4)
            {
                if (num2 != 0)
                {
                    Console.WriteLine("Divisão = " + (num1 / num2));
                }
                else
                {
                    Console.WriteLine("Erro: Não é possivel dividir um número por 0");
                }
            }
            else
            {
                Console.WriteLine("Opção inexistente");
            }
            Console.WriteLine("\nDeseja realizar operação novamente? (s/n)");
            string newCalcule = Console.ReadLine();
            if (newCalcule == "s")
            {
                ContinueOperations = true;
            }
            else if(newCalcule == "n")
            {
                ContinueOperations = false;
            }
            else
            {
                Console.WriteLine("Erro: Opção inexistente");
                ContinueOperations = false;
            }
        }
    }
    
}