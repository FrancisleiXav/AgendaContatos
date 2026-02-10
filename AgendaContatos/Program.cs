using AgendaContatos.Models;
using AgendaContatos.Services;
using System;

namespace AgendaContatos
{
    class Program
    {
        static void ListarContatos(ContatoService service)
        {
            Console.WriteLine("\n--- CONTATOS CADASTRADOS ---");

            if (service.Contatos.Count == 0)
            {
                Console.WriteLine("Nenhum contato cadastrado.");
            }
            else
            {
                foreach (var contato in service.Contatos)
                {
                    Console.WriteLine($"Nome: {contato.Nome} | Telefone: {contato.Telefone}");
                }
            }

            Console.ReadLine();
        }

        static void Main(string[] args)
        {
            var service = new ContatoService();
            service.Carregar();

            int opcao;

            do
            {
                Console.Clear();
                Console.WriteLine("=== AGENDA DE CONTATOS ===");
                Console.WriteLine("1 - Adicionar contato");
                Console.WriteLine("2 - Listar contatos");
                Console.WriteLine("3 - Salvar contatos");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        AdicionarContato(service);
                        break;

                    case 2:
                        ListarContatos(service);
                        break;

                    case 3:
                        service.Salvar();
                        Console.WriteLine("Contatos salvos com sucesso!");
                        Console.ReadLine();
                        break;
                }

            } while (opcao != 0);
        }

        static void AdicionarContato(ContatoService service)
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Telefone: ");
        }
    }
}

