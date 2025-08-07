using Atividade_OO;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Exercício 1:");
        Livro Jojo = new Livro
        {
            Titulo = "Jojo's Bizarre Adventure",
            Autor = "Hirohiko Araki",
            AnoDeLancamento = 1987,
            Editora = "Shueisha"
        };

        Livro Onepiece = new Livro
        {
            Titulo = "One Piece",
            Autor = "Eiichiro Oda",
            AnoDeLancamento = 1997,
            Editora = "Shueisha"
        };

        Livro Naruto = new Livro
        {
            Titulo = "Naruto",
            Autor = "Masashi Kishimoto",
            AnoDeLancamento = 1999,
            Editora = "Shueisha"
        };

        Console.WriteLine($"Título: {Jojo.Titulo} | Autor: {Jojo.Autor} | Editora: {Jojo.Editora} | Ano de Lançamento: {Jojo.AnoDeLancamento}.");
        Console.WriteLine($"Título: {Onepiece.Titulo} | Autor: {Onepiece.Autor} | Editora: {Onepiece.Editora} | Ano de Lançamento: {Onepiece.AnoDeLancamento}.");
        Console.WriteLine($"Título: {Naruto.Titulo} | Autor: {Naruto.Autor} | Editora: {Naruto.Editora} | Ano de Lançamento: {Naruto.AnoDeLancamento}.");



        //Livro JoJo = new Livro("Jojo's Bizarre Adventure", "Hirohiko Araki", 1987, "Shueisha");
        //Livro OnePiece = new Livro("One Piece", "Eiichiro Oda", 1997, "Shueisha");
        //Livro Naruto = new Livro("Naruto", "Masashi Kishimoto", 1999, "Shueisha");

        //JoJo.ExibirDetalhes();
        //OnePiece.ExibirDetalhes();
        //Naruto.ExibirDetalhes();
        Console.WriteLine("\n-------------------------------------------------------------------------------------");


        //---------------------------------------------------------------------------------------------------------

        Console.WriteLine("Exercício 2:");
        Aluno Maria = new Aluno
        {
            Nome = "Maria Oliveira",
            Nascimento = new DateTime(2000, 5, 15),
            RM = 4269,
            Email = "MariaOliveira.gmail.com"
        };

        Aluno Joao = new Aluno
        {
            Nome = "João Silva",
            Nascimento = new DateTime(1999, 3, 22),
            RM = 5720,
            Email = "JoãoSilva.gmail.com"
        };

        Aluno Zacarias = new Aluno
        {
            Nome = "Zacarias Carvalho",
            Nascimento = new DateTime(2001, 8, 30),
            RM = 1234,
            Email = "ZacariasCarvalho.gmail.com"
        };

        Console.WriteLine($"Nome: {Maria.Nome} | Nascimento: {Maria.Nascimento:dd/MM/yyyy} | RM: {Maria.RM} | Email: {Maria.Email}.");
        Console.WriteLine($"Nome: {Joao.Nome} | Nascimento: {Joao.Nascimento:dd/MM/yyyy} | RM: {Joao.RM} | Email: {Joao.Email}.");
        Console.WriteLine($"Nome: {Zacarias.Nome} | Nascimento: {Zacarias.Nascimento:dd/MM/yyyy} | RM: {Zacarias.RM} | Email: {Zacarias.Email}.");

        //Aluno Maria = new Aluno("Maria Oliveira", , 4269, "MariaOliveira.gmail.com");
        //Aluno Joao = new Aluno("João Silva", , 5720, "JoãoSilva.gmail.com");
        //Aluno Zacarias = new Aluno("Zacarias Carvalho", , 1234, "ZacariasCarvalho.gmail.com");

        //Maria.ExibirAluno();
        //Joao.ExibirAluno();
        //Zacarias.ExibirAluno();

        Console.WriteLine("\n-------------------------------------------------------------------------------------");


        //---------------------------------------------------------------------------------------------------------

        Console.WriteLine("Exercício 3:");
        var produto1 = new Produto
        {
            Codigo = 1,
            Nome = "Caneta",
            Preco = 2.20m,
            Estoque = 2,
        };

        var produto2 = new Produto
        {
            Codigo = 2,
            Nome = "Papel",
            Preco = 10.50m,
            Estoque = 9,
        };

        var produto3 = new Produto
        {
            Codigo = 3,
            Nome = "Tesoura",
            Preco = 9.99m,
            Estoque = 7,
        };

        Console.WriteLine($"\nCodigo: {produto1.Codigo} | Nome: {produto1.Nome} | Preço: {produto1.Preco} | Estoque: {produto1.Estoque} | Valor em estoque: R${produto1.ValorEstoque():0.00}");

        Console.WriteLine($"\nCodigo: {produto2.Codigo} | Nome: {produto2.Nome} | Preço: {produto2.Preco} | Estoque: {produto2.Estoque} | Valor em estoque: R${produto2.ValorEstoque():0.00}");

        Console.WriteLine($"\nCodigo: {produto3.Codigo} | Nome: {produto3.Nome} | Preço: {produto3.Preco} | Estoque: {produto3.Estoque} | Valor em estoque: R${produto3.ValorEstoque():0.00}");
        Console.WriteLine("\n-------------------------------------------------------------------------------------");


        //---------------------------------------------------------------------------------------------------------

        Console.WriteLine("Exercício 4:");
        var carro1 = new Carro
        {
            Marca = "Honda",
            Modelo = "Civic",
            Velocidade = 00,
        };

        var carro2 = new Carro
        {
            Marca = "Chevrolet",
            Modelo = "Onix",
            Velocidade = 00,
        };

        var carro3 = new Carro
        {
            Marca = "Volkswagen",
            Modelo = "Typ",
            Velocidade = 00,
        };

        Console.WriteLine($"\nMarca: {carro1.Marca} | Modelo: {carro1.Modelo} | Velocidade: {carro1.Velocidade} km/h | Velocidade atual: {carro1.Acelerar(30)} Km/h | Velocidade atual: {carro1.Acelerar(20)} Km/h | Velocidade atual: {carro1.Desacelerar(30)} Km/h ");
        Console.WriteLine($"\nMarca: {carro2.Marca} | Modelo: {carro2.Modelo} | Velocidade: {carro2.Velocidade} km/h | Velocidade atual: {carro2.Acelerar(50)} Km/h | Velocidade atual: {carro1.Acelerar(60)} Km/h | Velocidade atual: {carro1.Desacelerar(40)} Km/h)");
        Console.WriteLine($"\nMarca: {carro3.Marca} | Modelo: {carro3.Modelo} | Velocidade: {carro3.Velocidade} km/h | Velocidade atual: {carro3.Acelerar(40)} Km/h | Velocidade atual: {carro1.Acelerar(30)} Km/h | Velocidade atual: {carro1.Desacelerar(10)} Km/h)");
        Console.WriteLine("\n-------------------------------------------------------------------------------------");
        //---------------------------------------------------------------------------------------------------------

        Console.WriteLine("Exercício 5:");
        var f1 = new Funcionario("José António", 40, "Pedreiro");
        var f2 = new Funcionario("Rosa Lopes", 35, "Enfermeira");
        var f3 = new Funcionario("matheus Silva", 30, "Professor");

        f1.ExibirFuncionario();
        f2.ExibirFuncionario();
        f3.ExibirFuncionario();

        f1.Envelhecer(5);
        f2.Envelhecer(4);
        f3.Envelhecer(6);
        Console.WriteLine("\n-------------------------------------------------------------------------------------");


        //---------------------------------------------------------------------------------------------------------

        Console.WriteLine("Exercício 6:");

        Gato gato = new Gato
        {
            Especie = "Siamês",
            Nome = "Mimi",
        };

        Porco porco = new Porco
        {
            Especie = "Porco-da-índia",
            Nome = "Beikon",
        };

        Capivara capivara = new Capivara
        {
            Especie = "Capivara-comum",
            Nome = "Kapi",
        };

        gato.Exibir();
        porco.Exibir();
        capivara.Exibir();

        Console.WriteLine("\n-------------------------------------------------------------------------------------");


        //---------------------------------------------------------------------------------------------------------

        Console.WriteLine("Exercício 7:");

        ContaGenerica conta1 = new ContaGenerica("Itaú", 2039, 1234, 1000.00);
        ContaGenerica conta2 = new ContaGenerica("Bradesco", 2040, 5678, 2000.00);
        ContaGenerica conta3 = new ContaGenerica("Nubank", 2041, 9101, 500.00);

        conta1.Depositar(500.00);
        conta1.InfoConta();
        conta1.Sacar(200.00);

        conta2.InfoConta();
        conta2.Depositar(1000.00);
        conta2.Sacar(2500.00);

        conta3.InfoConta();
        conta3.Depositar(300.00);
        conta3.Sacar(900.00);

        Console.WriteLine("\n-------------------------------------------------------------------------------------");

        //---------------------------------------------------------------------------------------------------------

        Console.WriteLine("Exercício 9:");

        Personagem personagem1 = new Personagem("Rain", "Guerreiro", 8, 13, 18, 8, 50);
        personagem1.apresentarPersonagem();

        Console.WriteLine("\n-------------------------------------------------------------------------------------");


        //---------------------------------------------------------------------------------------------------------

        Console.WriteLine("Exercício 10:");

        gato.EmitirSom();
        porco.EmitirSom();
        capivara.EmitirSom();

        Console.WriteLine("\n-------------------------------------------------------------------------------------");

        //---------------------------------------------------------------------------------------------------------

        Console.WriteLine("Exercício 11:");

        Retangulo retangulo = new Retangulo(10, 5);
        Circulo circulo = new Circulo(7);

        retangulo.calcularArea();
        circulo.calcularArea();

        Console.WriteLine("\n-------------------------------------------------------------------------------------");









    }


}