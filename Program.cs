using System;

class Program
{
    static void Main()

    {
        Console.Write("Digite qualquer Primeiro número: ");
        int numero1 = int.Parse(Console.ReadLine());

        Console.Write("Digite qualquer Segundo número: ");
        int numero2 = int.Parse(Console.ReadLine());

        int resultado = numero1 + numero2;
        Console.WriteLine("Resultado:" + resultado);

     }

}