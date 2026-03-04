using System;

int numero;
string input;
int divisores = 0;

Console.WriteLine("VERIFICADOR DE NÚMEROS PRIMOS");
Console.WriteLine("Digite um número para verificar:\n");

Console.Write("Digite o número: ");
input = Console.ReadLine();

if (int.TryParse(input, out numero) && numero > 1)
{
    // Conta divisores usando WHILE
    int i = 1;
    while (i <= numero)
    {
        if (numero % i == 0)
            divisores++;
        
        i++;
    }

    // Verifica resultado
    if (divisores == 2)
        Console.WriteLine($"\n{numero} É PRIMO! (divisores: 1 e {numero})");
    else
        Console.WriteLine($"\n{numero} NÃO é primo! ({divisores} divisores encontrados)");
}
else
{
    Console.WriteLine("Digite um número maior que 1!");
}

Console.WriteLine("\nFim do programa.");
Console.ReadKey();
