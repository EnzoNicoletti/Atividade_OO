using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_OO
{
    public class Livro
    {
        public required string Titulo { get; set; }
        public required string Autor { get; set; }
        public required string Editora { get; set; }
        public required int AnoDeLancamento { get; set; }
        //public Livro(string titulo, string autor, int anoDeLancamento, string editora)
        //{
        //    Titulo = titulo;
        //    Autor = autor;
        //    Editora = editora;
        //    AnoDeLancamento = anoDeLancamento;
        //}

        //public virtual void ExibirDetalhes()
        //{
        //    Console.WriteLine($"Título: {Titulo} | Autor: {Autor} | Editora: {Editora} | Ano de Lançamento: {AnoDeLancamento}.");
        //}
    }
}
