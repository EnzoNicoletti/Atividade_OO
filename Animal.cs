using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_OO
{
    public class Animal(string especie)
    {
        public string? Especie { get; set; } = especie;

        public virtual void EmitirSom()
        {
            Console.WriteLine($"O animal da espécie {Especie} está emitindo um som.");
        }

        public virtual void Exibir()
        {
            Console.WriteLine($"Espécie: {Especie}");
        }
    }
}
