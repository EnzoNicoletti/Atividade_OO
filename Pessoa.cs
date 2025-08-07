using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_OO
{
    public class Pessoa(string nome, int idade)
    {
        public string Nome { get; set; } = nome;
        public int Idade { get; set; } = idade;

        public void Envelhecer(int anos)
        {
            if (anos >= 0)
            {
                Idade += anos;
                Console.WriteLine($"{Nome} envelheceu {anos} anos e agora tem {Idade} anos.");
            }
        }
    }
}
