using System;

class Caneta
{
    private string Cor;
    private int TintaRestante;

    public Caneta()
    {
        Cor = "Desconhecido";
        TintaRestante = 0;
    }

    public string cor
    { get { return Cor; }  set { Cor = value; } }

    public int tintaRestante
    { get { return TintaRestante; } set { TintaRestante = value; } }

    public void Escrever(string escrita)
    {
        string[] palavras = escrita.Split(' '); 
        int totalPalavras = palavras.Length;

        if (totalPalavras <= TintaRestante)
        {
            Console.WriteLine($"Voce escreveu: {escrita}");

            TintaRestante -= totalPalavras; 
        }else 
        if (totalPalavras > TintaRestante)
        {
            Console.WriteLine("Tinta insuficiente para escrever essa frase!");
        }
    }

    public void TrocarDeCor(string novaCor)
    {
        if ((novaCor == "PRETO") || (novaCor == "VERDE") || (novaCor == "VERMELHO") || (novaCor == "AZUL") || (novaCor == "preto") || (novaCor == "verde") || (novaCor == "vermelho") || (novaCor == "azul") || (novaCor == "Preto") || (novaCor == "Verde") || (novaCor == "Vermelho") || (novaCor == "Azul"))
        {
            Cor = novaCor;
        }else { Console.WriteLine("Essa opcao de cor nao esta disponivel"); }
    }

    public void VerifRestoTinta()
    {
        if (TintaRestante == 0) 
        {
            Console.WriteLine($"A caneta esta vazia!");
        }
        else
        {
            Console.WriteLine($"A caneta ainda tem {TintaRestante} de tinta!");
        }
    }

    public void VerificarCor()
    {
        Console.WriteLine($"Cor atual: {Cor}");
    }

    public void EncherTinta()
    {
        TintaRestante = 15;
        Console.WriteLine($"Agora a caneta esta cheia! ({TintaRestante} de tinta)");
    }

    public static void Main()
    {
        Caneta caneta1 = new Caneta();
        caneta1.tintaRestante = 15;
        caneta1.cor = "Azul";
        
        Console.WriteLine("Deseja escrever?");
        Console.WriteLine("S = Sim");
        Console.WriteLine("N = Nao");
        
        string esc = Console.ReadLine();

        if ((esc == "S") || (esc == "s"))
        {
            caneta1.VerificarCor();
            Console.Write("Digite oque voce quer escrever: ");
            caneta1.Escrever(Console.ReadLine());
        }else{}

        Console.WriteLine("Deseja mudar de cor?");
        Console.WriteLine("S = Sim");
        Console.WriteLine("N = Nao");
        
    string mudcor = Console.ReadLine();

        if ((mudcor == "S") || (mudcor == "s"))
        {
            caneta1.VerificarCor();
            Console.WriteLine("Qual cor voce quer mudar?");
            Console.WriteLine("Cores possiveis: Preto, Verde, Azul e Vermelho");
            Console.Write("Digite a cor: ");
            caneta1.TrocarDeCor(Console.ReadLine());
            caneta1.VerificarCor();
        }else{}

        Console.WriteLine("Deseja saber se ainda tem tinta na caneta?");
        Console.WriteLine("S = Sim");
        Console.WriteLine("N = Nao");

        string veriftinta = Console.ReadLine();

        if ((veriftinta == "S") || (veriftinta == "s"))
        {
            caneta1.VerificarCor();
            caneta1.VerifRestoTinta();
        }else{}

        Console.WriteLine("Deseja encher a tinta da caneta?");
        Console.WriteLine("S = Sim");
        Console.WriteLine("N = Nao");
        
        string encher = Console.ReadLine();

        if ((encher == "S") || (encher == "s"))
        {
            caneta1.VerificarCor();
            caneta1.EncherTinta();
        }else{}
    }
}


