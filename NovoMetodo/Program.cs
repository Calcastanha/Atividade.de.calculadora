// See https://aka.ms/new-console-template for more inform﻿//Código com utilização de métodos  
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks.Dataflow;

double numero1 = LerNumero("Digite o primeiro número:");
double numero2 = LerNumero("Digite o segundo número:");

ExibirMenu();

int opcao = int.Parse(Console.ReadLine());

double resultado = Calcular(opcao, numero1, numero2);

Console.WriteLine($"Resultado: {resultado}");

//Métodos
static double LerNumero(string mensagem)
{
    Console.WriteLine(mensagem);
    return double.Parse(Console.ReadLine());
}

static void ExibirMenu()
{
    Console.WriteLine("Escolha a operação:");
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Divisão");
    Console.WriteLine("5 - Média");
    Console.WriteLine("6 - Dobro");
    Console.WriteLine("7 - Resto");
    Console.WriteLine("8 - Potência");
    Console.WriteLine("9 - Raiz");
    Console.WriteLine("10 - Par ou impar");
}

static double Calcular(int opcao, double numero1, double numero2)
{
    switch (opcao)
    {
        case 1:
            return Somar(numero1, numero2);
        case 2:
            return Subtrair(numero1, numero2);
        case 3:
            return Multiplicar(numero1, numero2);
        case 4:
            return Dividir(numero1, numero2);
        case 5:
            return Media(numero1, numero2);
        case 6:
            return Dobro(numero1, numero2);
        case 7:
            return Resto(numero1, numero2);
        case 8:
            return Potencia(numero1, numero2);
        case 9:
            return Raiz(numero1, numero2);
        case 10:
            return Parada(numero1, numero2);
        default:
            Console.WriteLine("Opção inválida.");
            return 0;
    }
}

static double Somar(double numero1, double numero2)
{
    return numero1 + numero2;
}

static double Subtrair(double numero1, double numero2)
{
    return numero1 - numero2;
}

static double Multiplicar(double numero1, double numero2)
{
    return numero1 * numero2;
}

static double Dividir(double numero1, double numero2)
    {
        return numero1 / numero2;
    }
static double Media(double numero1, double numero2)
    {
        return (numero1 + numero2)/2;
    }
static double Dobro(double numero1, double numero2)
    {
        return (numero1 + numero2)*2;
    }
static double Resto(double numero1, double numero2)
    {
        return (numero1%numero2);
    }
static double Potencia(double numero1, double numero2)
    {
        return Math.Pow(numero1, numero2);
    }
static double Raiz(double numero1, double numero2)
    {
        double numero3 = numero1 + numero2;
        return Math.Sqrt(numero3);
    }
static double Parada(double numero1, double numero2)
    {
        double resto = numero1 % numero2;
        if(resto == 0)
    {
        Console.WriteLine("É par");
    }
    else
    {
        Console.WriteLine("É impar");
    }
    return resto;
    }