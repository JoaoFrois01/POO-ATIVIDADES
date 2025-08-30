using EX_2;
using System.Security.Cryptography;

class Program
{
    static void Menu()
    {
        Console.WriteLine("Qual opção deseja escolher ?");
        Console.WriteLine("Opções:");
        Console.WriteLine("1 - Adicionar Avaliação");
        Console.WriteLine("2 - Calcular média de avaliação");
        Console.WriteLine("3 - Calcular tempo estimado de leitura");
        Console.WriteLine("4 - Relatório");
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Informe o nome do livro:");
        string titulo = Console.ReadLine();
        Console.WriteLine("Informe o nome do autor do livro:");
        string autor = Console.ReadLine();
        Console.WriteLine("Informe o número de páginas");
        int numeroPaginas = int.Parse(Console.ReadLine());
        Livro livro = new Livro(titulo, autor, numeroPaginas);
        string op = "";
        while (op != "5")
        {
            Menu();
            op = Console.ReadLine();
            switch (op)
            {
                
                case "1":
                    Console.WriteLine("Qual a sua avaliação para o livro (valores de 0 a 5) ?");
                    int avaliacao = int.Parse(Console.ReadLine());
                    livro.AdicionarAvaliacao(avaliacao);
                    break;
                case "2":
                    Console.WriteLine($"Média de Avalição: {livro.CalcularMediaAvaliacao()} de 5");
                    break;
                case "3":
                    Console.WriteLine("Informe o tempo que gastou para ler uma página:");
                    int minutos = int.Parse(Console.ReadLine());
                    Console.WriteLine($"O tempo estimado para terminar o livro será de: {livro.CalcularTempoLeitura(minutos)} minutos");
                    break;
                case "4":
                    Console.WriteLine(livro.Relatorio());
                    break;
                default:
                    Console.WriteLine("Opção Inválida !");
                    break;
            }
        }


    }
}