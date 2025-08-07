using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_OO
{
    public class Capivara() : Animal("Capivara")
    {
        public string? Nome { get; set; }
        public override void Exibir()
        {
            Console.WriteLine($"Nome: {Nome} | Espécie: {Especie}");
        }
        public override void EmitirSom()
        {
            Console.WriteLine($"{Nome} está assobiando!");
        }
    }
}
