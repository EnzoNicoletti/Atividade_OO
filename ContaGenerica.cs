using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_OO
{
    public class ContaGenerica
    {
        private string? Banco { get; set; }
        private int Agencia { get; set; }
        private int Conta { get; set; }
        private double Saldo { get; set; }

        public ContaGenerica(string banco, int agencia, int conta, double saldo)
        {
            Banco = banco;
            Agencia = agencia;
            Conta = conta;
            Saldo = saldo;
        }

        public void InfoConta()
        {
            Console.WriteLine($"Banco: {Banco}, Agência: {Agencia}, Conta: {Conta}, Saldo: R${Saldo}");
        }

        public void Depositar(double valor)
        {
            Saldo += valor;
            Console.WriteLine($"Depósito de R${valor} realizado. Saldo atual: R${Saldo}");
        }

        public void Sacar(double valor)
        {
            if (valor > Saldo)
            {
                Console.WriteLine("Saldo insuficiente para saque.");
            }
            else
            {
                Saldo -= valor;
                Console.WriteLine($"Saque de R${valor} realizado. Saldo atual: R${Saldo}");
            }
        }
    }
}
