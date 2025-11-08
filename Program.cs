// See https://aka.ms/new-console-template for more information
using System.Security.Cryptography.X509Certificates;
using System.Text;

Console.WriteLine("Hello, World!");
// Tipo de Valor (primitivo)
// Tipo Referenciado (objeto)

// Boxing and Unboxing
// x = #0938
Numero x = new Numero { Valor = 5 };
Numero y = x;
// Isolamento do que há no Program.cs e no Teste.cs
// devolução de uma computação sem um return
Teste.Dobro(x); // #0938

Console.WriteLine(x.Valor);
Console.WriteLine(y.Valor);

DateOnly hoje = DateOnly.FromDateTime(DateTime.Now);
Console.WriteLine(hoje);

Teste.Amanhã(ref hoje);

Console.WriteLine(hoje);

DateOnly data2;
Teste.Hoje(out data2);
Console.WriteLine(data2);

Console.Write("Digite um número: ");
string valor = Console.ReadLine();

// apenas declarar
int valorInteiro;
                        // passo minha referência
if (int.TryParse(valor, out valorInteiro))
{
    Console.WriteLine("O novo valor é " + (valorInteiro + 1));
} else
{
    Console.WriteLine($"A string \"{valor}\" não é um número inteiro");
}


// Value Types: são copiados (não há referência)
/*
int x = 5;
int y = x;
// x = 5
// y = 5
x++;
Console.WriteLine(x);
Console.WriteLine(y);

StringBuilder texto1 = new StringBuilder();
texto1.Append("teste");
Console.WriteLine(texto1);

StringBuilder texto2 = texto1;

Console.WriteLine(texto2);

texto2.Append(", mais um teste");
Console.WriteLine(texto2);

Console.WriteLine(texto1);
texto1.Append(". Alguma coisa!");
Console.WriteLine(texto1);
Console.WriteLine(texto2);

// não cria uma cópia (se liga ao x)
ref int a = ref x;
*/

