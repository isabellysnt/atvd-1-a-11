using ConsoleApp9;


class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("===== MENU DE EXERCÍCIOS =====");

        Console.WriteLine("1 - Tabuada");
        Console.WriteLine("2 - Números pares");
        Console.WriteLine("3 - Contagem regressiva");
        Console.WriteLine("4 - Soma intervalo");
        Console.WriteLine("5 - Fatorial");
        Console.WriteLine("6 - Média");
        Console.WriteLine("7 - Potência");
        Console.WriteLine("8 - Escada");
        Console.WriteLine("9 - Número primo");
        Console.WriteLine("10 - Fibonacci");
        Console.WriteLine("11 - Múltiplos de 3 e 5");

        Console.Write("Escolha o exercício: ");
        int opcao = int.Parse(Console.ReadLine());

        Console.Clear();

        switch (opcao)
        {
            case 1:
                Exercicio1.Executar();
                break;

            case 2:
                Exercicio2.Executar();
                break;

            case 3:
                Exercicio3.Executar();
                break;

            case 4:
                Exercicio4.Executar();
                break;

            case 5:
                Exercicio5.Executar();
                break;

            case 6:
                Exercicio6.Executar();
                break;

            case 7:
                Exercicio7.Executar();
                break;

            case 8:
                Exercicio8.Executar();
                break;

            case 9:
                Exercicio9.Executar();
                break;

            case 10:
                Exercicio10.Executar();
                break;

            case 11:
                Exercicio11.Executar();
                break;

            default:
                Console.WriteLine("Opção inválida.");
                break;
        }

        Console.ReadKey();
    }
}
