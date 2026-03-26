using ProjetoFinal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoFinal.Services
{

    public class SmartNetService
    {
        // Missão 1
        private Dictionary<string, string> dhcp = new();

        // Missão 2
        private Queue<Dispositivo> fila = new();

        // Missão 3
        private List<Dispositivo> ativos = new();

        // Missão 4
        private Stack<string> auditoria = new();

        // ================= DHCP =================
        public void ReservarIP(string mac, string ip)
        {
            if (dhcp.ContainsKey(mac))
            {
                Console.WriteLine("MAC já cadastrado!");
                return;
            }

            dhcp.Add(mac, ip);
            Console.WriteLine("IP reservado com sucesso!");
        }

        // ================= FILA =================
        public void AdicionarFila(Dispositivo d)
        {
            fila.Enqueue(d);
            Console.WriteLine("Dispositivo adicionado à fila.");
        }

        public void ProcessarFila()
        {
            if (fila.Count == 0)
            {
                Console.WriteLine("Fila vazia.");
                return;
            }

            var d = fila.Dequeue();
            d.DataConexao = DateTime.Now;
            ativos.Add(d);

            auditoria.Push($"Dispositivo {d.Nome} autenticado.");
            Console.WriteLine("Dispositivo autenticado!");
        }

        // ================= DASHBOARD =================
        public void ExibirDashboard()
        {
            if (ativos.Count == 0)
            {
                Console.WriteLine("Nenhum dispositivo conectado.");
                return;
            }

            Console.WriteLine("\n===== DASHBOARD =====");

            var total = ativos.Sum(x => x.ConsumoBanda);
            Console.WriteLine($"Consumo total: {total} Mbps");

            Console.WriteLine("\nTop 3 consumo:");
            var top3 = ativos.OrderByDescending(x => x.ConsumoBanda).Take(3);
            foreach (var d in top3)
                Console.WriteLine($"{d.Nome} - {d.ConsumoBanda} Mbps");

            Console.WriteLine("\nFabricantes:");
            var fabricantes = ativos.GroupBy(x => x.Fabricante);
            foreach (var grupo in fabricantes)
                Console.WriteLine($"{grupo.Key}: {grupo.Count()}");

            if (ativos.Any(x => x.ConsumoBanda > 500))
                Console.WriteLine("⚠ ALERTA: consumo anômalo detectado!");
        }

        // ================= RELATÓRIO =================
        public void ImprimirRelatorio(IEnumerable<Dispositivo> colecao)
        {
            foreach (var d in colecao)
            {
                Console.WriteLine($"{d.Nome} | {d.Fabricante} | {d.ConsumoBanda} Mbps");
            }
        }

        // ================= FIREWALL =================
        public void AplicarFirewall(Func<Dispositivo, bool> regra)
        {
            var bloqueados = ativos.Where(regra).ToList();

            foreach (var d in bloqueados)
            {
                ativos.Remove(d);
                auditoria.Push($"Firewall bloqueou {d.Nome}");
            }

            Console.WriteLine($"{bloqueados.Count} dispositivos bloqueados.");
        }

        // ================= AUDITORIA =================
        public void Desfazer()
        {
            if (auditoria.Count == 0)
            {
                Console.WriteLine("Nada para desfazer.");
                return;
            }

            Console.WriteLine("Desfeito: " + auditoria.Pop());
        }

        // ================= AUX =================
        public Queue<Dispositivo> GetFila() => fila;
        public List<Dispositivo> GetAtivos() => ativos;
    }
}
