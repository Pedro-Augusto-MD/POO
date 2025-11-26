using System;

class Pessoa
{
    private string Nome;
    private int Idade;
    private string ID;
    public Pessoa(string nome, int idade, string id)
    {
        this.Nome = nome;
        this.Idade = idade;
        this.ID = id;
    }
    public int nome
    { get { return nome; } set { nome = value; } }

    public int idade
    { get { return idade; } set { idade = value; } }

    public int id
    { get { return id; } set { id = value; } }

    public void Apresentar()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Idade: {Idade} anos");
        Console.WriteLine($"ID: {ID}");
    }
}

class Estudante : Pessoa
{
    private string Serie;

    public Estudante(string nome, int idade, string id, string serie) : base(nome, idade, id)
    {
        this.Serie = serie;
    }

    public string serie
    { get { return Serie; } set { Serie = value; } }

    public void ApresentarEstudante()
    {
        Apresentar();
        Console.WriteLine($"Série: {Serie} serie");
    }
}

class Professor : Pessoa
{
    private string Disciplina;
    
    public Professor(string nome, int idade, string id, string disciplina) : base(nome, idade, id)
    {
        this.Disciplina = disciplina;
    }

    public string disciplina
    { get { return Disciplina; } set { Disciplina = value; } }

    public void ApresentarProfessor()
    {
        Apresentar();
        Console.WriteLine($"Disciplina: {Disciplina}");
    }
}

class Program
{
    public static void Main()
    {
        Console.WriteLine("Voce é estudante ou professor?");
        Console.WriteLine("E - Estudante");
        Console.WriteLine("P - Professor");

        string escolha = Console.ReadLine();
        if (escolha.ToUpper() == "E")
        {
            Console.Write("Digite o nome: ");
            string nome = Console.ReadLine();
            Console.Write("Digite a idade: ");
            int.TryParse(Console.ReadLine(), out int idade);
            Console.Write("Digite o ID: ");
            string id = Console.ReadLine();
            Console.Write("Digite a série: ");
            string serie = Console.ReadLine();

            Estudante estudante = new Estudante(nome, idade, id, serie);
            estudante.ApresentarEstudante();
        }else if (escolha.ToUpper() == "P")
        {
            Console.Write("Digite o nome: ");
            string nome = Console.ReadLine();
            Console.Write("Digite a idade: ");
            int.TryParse(Console.ReadLine(), out int idade);
            Console.Write("Digite o ID: ");
            string id = Console.ReadLine();
            Console.Write("Digite a disciplina: ");
            string disciplina = Console.ReadLine();

            Professor professor = new Professor(nome, idade, id, disciplina);
            professor.ApresentarProfessor();
        }
        else
        {
            Console.WriteLine("Opção inválida.");
        }
    }
}