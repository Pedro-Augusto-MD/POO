using System;

class Livro
{
    private string Titulo;
    private string Autor;
    private int NumeroDePaginas;

    public Livro()
    {
        Titulo = "Sem Título";
        Autor = "Desconhecido";
        NumeroDePaginas = 0;
    }

    public string GetTitulo()
    {
        return Titulo;
    }

    public void SetTitulo(string novoTitulo)
    {
        Titulo = novoTitulo;
    }

    public string GetAutor()
    {
        return Autor;
    }

    public void SetAutor(string novoAutor)
    {
        Autor = novoAutor;
    }

    public int GetNumeroDePaginas()
    {
        return NumeroDePaginas;
    }

    public void SetNumeroDePaginas(int novoNumeroDePaginas)
    {
        NumeroDePaginas = novoNumeroDePaginas;
    }

    public void ExibirInfo()
    {
        Console.WriteLine("Título: " + Titulo);
        Console.WriteLine("Autor: " + Autor);
        Console.WriteLine("Numero de Páginas: " + NumeroDePaginas);
    }

    public static void Main()
    {
        Livro livro1 = new Livro();
        livro1.SetTitulo("1984");
        livro1.SetAutor("George Orwell");
        livro1.SetNumeroDePaginas(328);
        livro1.ExibirInfo();

        Console.WriteLine();

        Livro livro2 = new Livro();
        livro2.ExibirInfo();
    }
}