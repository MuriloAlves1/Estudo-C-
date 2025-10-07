namespace Aula19;

public class Program
{
    public static void Main()
    {
        // 1.Estrutura
        string path = @"C:\Users\Murilo\Downloads\Teste\";
        string fileName = "lista_de_compras.txt";
        string filePath = path + fileName;

        List<string> shoppingList = new List<string>();


        // 2.Lógica
        if (File.Exists(filePath))
        {
            shoppingList.AddRange(File.ReadAllLines(filePath));
        } while (true)
        {
            Console.WriteLine("┌──────────────────┐");
            Console.WriteLine("| LISTA DE COMPRAS | ");
            Console.WriteLine("└──────────────────┘");
            Console.WriteLine("1.Adicionar item");
            Console.WriteLine("2.Remover item");
            Console.WriteLine("3.Exibir item");
            Console.WriteLine("4.Sair");

            string choiceUser = Console.ReadLine();

            switch (choiceUser)
            {
                case "1":
                    Console.WriteLine("Digite nome do item que deseja adicionar: ");
                    string itemInsert = Console.ReadLine();
                    if (!string.IsNullOrEmpty(itemInsert))
                    {
                        shoppingList.Add(itemInsert);
                        Console.WriteLine($"Item: '{itemInsert}' foi adicionado com sucesso");
                    }
                    else
                    {
                        Console.WriteLine("O item não pode ser vazio!");
                    }
                    break;

                case "2":
                    {
                        Console.WriteLine("Digite o nome do item para remover");
                        string itemRemove = Console.ReadLine();
                        if (shoppingList.Remove(itemRemove))
                        {
                            Console.WriteLine($"Item '{itemRemove}' foi removido com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Item não encontrado");
                        }
                    }

                        break;

                case "3":
                    Console.WriteLine("Itens na sua lista de compras");
                    if (shoppingList.Count == 0)
                    {
                        Console.WriteLine("Lista vazia");
                    }
                    else
                    {
                        for (int i = 0; i < shoppingList.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {shoppingList[i]}");
                        }
                    }
                    break;

                    case "4":
                        File.WriteAllLines(filePath, shoppingList);
                    Console.WriteLine("Lista salva com sucesso!");
                    return;

                default:
                    Console.WriteLine("Opção inválida, tente novamente!");
                    break;
            }



        }
    }
}