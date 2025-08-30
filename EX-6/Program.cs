using EX_3;

class Program
{
    static void Menu()
    {
        Console.WriteLine("Qual opção deseja escolher ?");
        Console.WriteLine("Opções:");
        Console.WriteLine("1 - Acelerar");
        Console.WriteLine("2 - Frear");
        Console.WriteLine("3 - Exibir velocidade atual");
        Console.WriteLine("4 - Parar o carro");
    }
    static void Main(string[] args)
    {
        Console.WriteLine("Informe a placa do carro:");
        string placa = Console.ReadLine();
        Carro carro = new Carro(placa);
        string op = "";
        while(op !="4")
        {
            Menu();
            op = Console.ReadLine();
            switch(op)
            {
                case "1":
                    Console.WriteLine("Informe quanto irá acelerar:");
                    int aceleracao = int.Parse(Console.ReadLine());
                    Console.WriteLine($"Velocidade atual:{carro.Acelerar(aceleracao)}");
                    break;
                case "2":
                    Console.WriteLine("Informe quantos km/h irá frear:");
                    int freio = int.Parse(Console.ReadLine());
                    Console.WriteLine($"Velocidade atual:{carro.Frear(freio)}");
                    break;
                case "3":
                    Console.WriteLine($"Velocidade Atual: {carro.ExibirVelocidadeAtual()}km/h");
                    break;
                    case "4":
                    Console.WriteLine("Estacionando...");
                    break;
                    default:
                    Console.WriteLine("Meu carro faz isso não !!!");
                    break;
            }
        }
    }
}