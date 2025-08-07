using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_OO
{
    public class Aluno
    {
        public required string Nome { get; set; }
        public required DateTime Nascimento { get; set; }
        public required int RM { get; set; }
        public string Email { get; set; }
        //public Aluno(string nome, DateTime nascimento, int rm, string email)
        //{
        //    Nome = nome;
        //    Nascimento = new DateTime();
        //    RM = rm;
        //    Email = email;
        //}

        //public void ExibirAluno()
        //{
        //    Console.WriteLine($"Nome: {Nome} | Nascimento: {Nascimento} | RM: {RM} | Email: {Email}.");
        //}
    }
}
