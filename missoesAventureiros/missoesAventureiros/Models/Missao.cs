using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace missoesAventureiros.Models
{
    public class Missao
    {
        public int Id { get; set; }
        public string Titulo { get; set; } 
        public string Dificuldade { get; set; } 
        public decimal Recompensa { get; set; }
        public bool Concluida { get; set; }

        // Construtor para facilitar a criação
        public Missao(string titulo, string dificuldade, decimal recompensa)
        {
            Titulo = titulo;
            Dificuldade = dificuldade;
            Recompensa = recompensa;
        }

        public override string ToString()
        {
            string status = Concluida ? "[CONCLUÍDA]" : "[PENDENTE]";
            return $"ID: {Id} | {Titulo} ({Dificuldade}) - R$ {Recompensa:F2} {status}";
        }

    }
}
