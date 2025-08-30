using EX_1;

class TestClass
{
    static void Menu()
    {
        Console.WriteLine("Qual operação deseja realizar?");
        Console.WriteLine("\nOperações:");
        Console.WriteLine("1- Depositar");
        Console.WriteLine("2- Sacar");
        Console.WriteLine("3- Gerar Relatório");
    }
    static void Main(string[] args)
    {
        
        Console.WriteLine("Qual ID deseja para a conta ? (5 dígitos, somente números)");
        int id = int.Parse(Console.ReadLine());
        Console.WriteLine("Informe seu CPF:");
        string cpf = Console.ReadLine();
        Console.WriteLine("Informe o limite da conta:");
        double limite = double.Parse(Console.ReadLine());
        ContaBancaria contaBancaria = new ContaBancaria(id,cpf,limite);
        string op="";
        double dinheiro;
        while (op != "4")
        {
            Menu();
            op = Console.ReadLine();
            switch (op)
            {
                case "1":
                    Console.WriteLine("Informe o valor para depósito:");
                    dinheiro = double.Parse(Console.ReadLine());
                    contaBancaria.DepositarDinheiro(dinheiro);
                    break;
                case "2":
                    Console.WriteLine("Informe o valor para saque:");
                    dinheiro = double.Parse(Console.ReadLine());
                    contaBancaria.SacarDinheiro(dinheiro);
                    break;
                case "3":
                    Console.WriteLine(contaBancaria.Relatorio());
                    break;
                default:
                    Console.WriteLine("Opção Inválida !");
                    break;
            }
        }
        Console.ReadLine();
    }
}