using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_OO
{
    public class Carro
    {
        public required string Marca { get; set; }
        public required string Modelo { get; set; }
        public int Velocidade { get; set; }
        public int Acelerar(int valor)
        {
            if (valor > 0)
            {
                Velocidade += valor;
            }
            return Velocidade;
        }

        public int Desacelerar(int valor)
        {

            Velocidade -= valor;
            return Velocidade;
        }
    }
}
