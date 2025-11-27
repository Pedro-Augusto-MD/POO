using System;

class ContaBancaria
{
    int NumeroDaConta;
    int Saldo;

    public ContaBancaria()
    {
        NumeroDaConta = 0;
        Saldo = 0;
    }

    public int numeroDaConta
    { get { return NumeroDaConta; } set { NumeroDaConta = value; } }

    public int saldo
    { get { return Saldo; } set { Saldo = value; } }

    public void Depositar(int valor)
    {
        Saldo += valor;
    }

    public void Sacar(int valor)
    {
        if (valor <= Saldo)
        {
            Saldo -= valor;
        }
        else
        {
            Console.WriteLine("Saldo insuficiente para saque.");
        }
    }

    public void VerificarSaldo()
    {
        Console.WriteLine("Saldo atual: " + saldo);
    }
    
    public static void Main()
    {
        ContaBancaria conta1 = new ContaBancaria();
        conta1.numeroDaConta = 12345;
        conta1.saldo = 1000;
        conta1.VerificarSaldo();
        Console.Write("Digite o valor que quer depositar: ");
        conta1.Depositar(int.Parse(Console.ReadLine()));
        conta1.VerificarSaldo();
        Console.Write("Digite o valor que quer sacar: ");
        conta1.Sacar(int.Parse(Console.ReadLine()));
        conta1.VerificarSaldo();
    }
}