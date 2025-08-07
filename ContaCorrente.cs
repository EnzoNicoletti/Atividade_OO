using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Atividade_OO
{
    public class ContaCorrente : ContaGenerica
    {
        private double Limite { get; set; }

        public ContaCorrente(string banco, int agencia, int conta, double saldo, double limite) : base(banco, agencia, conta, saldo)
        {
            Limite = limite;
        }

        ContaCorrente conta1 = new ContaCorrente("Banco do Brasil", 1234, 56789, 1000.00, 500.00);
        ContaCorrente conta2 = new ContaCorrente("Caixa Econômica", 4321, 98765, 2000.00, 1000.00);
        ContaCorrente conta3 = new ContaCorrente("Santander", 5678, 12345, 1500.00, 750.00);
    }
}
