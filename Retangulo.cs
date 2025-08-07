using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_OO
{
    public class Retangulo : Forma
    {
        public int Base { get; set; }
        public int Altura { get; set; }

        public Retangulo(int baseRetangulo, int alturaRetangulo)
        {
            Base = baseRetangulo;
            Altura = alturaRetangulo;
        }
        public override void calcularArea()
        {
            if (Base <= 0 || Altura <= 0)
            {
                Console.WriteLine("Base e altura devem ser maiores que zero.");
            }
            else
            {
                double area = Base * Altura;
                Console.WriteLine($"A área do retângulo é: {area}");
            }
        }
    }
}
