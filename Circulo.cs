using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_OO
{
    public class Circulo : Forma
    {
        public int Raio { get; set; }

        public Circulo(int raio)
        {
            Raio = raio;
        }
        public override void calcularArea()
        {
            if (Raio <= 0)
            {
                Console.WriteLine("O raio deve ser maior que zero.");
            }
            else
            {
                double area = Math.PI * Math.Pow(Raio, 2);
                Console.WriteLine($"A área do círculo é: {area}");
            }
        }
    }
}
