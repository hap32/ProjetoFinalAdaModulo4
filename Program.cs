using ProjetoFinal.Models;
using ProjetoFinal.Services;

class Program
{
    static void Main()
    {
        var sistema = new SmartNetService();

        while (true)
        {
            Console.WriteLine("\n=== SMARTNET MANAGER ===");
            Console.WriteLine("1 - Reservar IP");
            Console.WriteLine("2 - Adicionar dispositivo à fila");
            Console.WriteLine("3 - Processar fila");
            Console.WriteLine("4 - Dashboard");
            Console.WriteLine("5 - Relatório fila");
            Console.WriteLine("6 - Relatório ativos");
            Console.WriteLine("7 - Firewall Apple");
            Console.WriteLine("8 - Firewall consumo >100");
            Console.WriteLine("9 - Desfazer ação");
            Console.WriteLine("0 - Sair");

            var op = Console.ReadLine();

            switch (op)
            {
                case "1":
                    Console.Write("MAC: ");
                    var mac = Console.ReadLine();
                    Console.Write("IP: ");
                    var ip = Console.ReadLine();
                    sistema.ReservarIP(mac, ip);
                    break;

                case "2":
                    var d = new Dispositivo();
                    Console.Write("Nome: ");
                    d.Nome = Console.ReadLine();
                    Console.Write("MAC: ");
                    d.MacAddress = Console.ReadLine();
                    Console.Write("Fabricante: ");
                    d.Fabricante = Console.ReadLine();
                    Console.Write("Consumo: ");
                    d.ConsumoBanda = double.Parse(Console.ReadLine());

                    sistema.AdicionarFila(d);
                    break;

                case "3":
                    sistema.ProcessarFila();
                    break;

                case "4":
                    sistema.ExibirDashboard();
                    break;

                case "5":
                    sistema.ImprimirRelatorio(sistema.GetFila());
                    break;

                case "6":
                    sistema.ImprimirRelatorio(sistema.GetAtivos());
                    break;

                case "7":
                    sistema.AplicarFirewall(d => d.Fabricante == "Apple");
                    break;

                case "8":
                    sistema.AplicarFirewall(d => d.ConsumoBanda > 100);
                    break;

                case "9":
                    sistema.Desfazer();
                    break;

                case "0":
                    return;
            }
        }
    }
}