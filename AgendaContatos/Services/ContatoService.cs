using AgendaContatos.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AgendaContatos.Services
{
    public class ContatoService
    {
        private const string arquivo = "contatos.json";

        public List<Contato> Contatos { get; set; } = new List<Contato>();

        public void Salvar()
        {
            var json = JsonSerializer.Serialize(Contatos);
            File.WriteAllText(arquivo, json);
        }

        public void Carregar()
        {
            if (File.Exists(arquivo))
            {
                var json = File.ReadAllText(arquivo);
                Contatos = JsonSerializer.Deserialize<List<Contato>>(json)
                           ?? new List<Contato>();
            }
        }
    }
}
