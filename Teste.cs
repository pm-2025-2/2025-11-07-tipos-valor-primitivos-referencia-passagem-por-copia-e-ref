// class = Criando um Tipo Referenciado (objeto) - são úteis para tipos que têm identidade -> histórico -> entidade.
// struct = Criando um Tipo de Valor (primitivo)
// não têm identidade -> não há entidade -> há apenas o valor.
using System.Data.Common;

class Numero
{
    public int Valor;
}

static class Teste
{
    // passam os parâmetros por cópia 
    // não têm transparência referencial
    // não é pura 
    // (não depende puramente da entrada, não produz um retorno)
    public static void Dobro(Numero n) // #0938
    {
        n.Valor = n.Valor * 2;

    }

    // função puro (sem efeito colateral)
    // transparência referencial
    public static int Dobro(int n) // modo mais seguro e bug-safe
    {
        n = n * 2;
        return n;
    }
    // Em vez de passar por cópia (do valor ou cópia da referência)
    // (que é o padrão), podemos passar por referência,
    // possibilidade de efeito colateral
    public static void Amanhã(ref DateOnly data)
    {
        data = data.AddDays(1);
    }
    // referência de devolução (out -> sai!)
    public static bool Hoje(out DateOnly data)
    {
        data = DateOnly.FromDateTime(DateTime.Now);
        return true;
    }

}


class Aluno
{
    string cpf;
}

class Historico
{
    int matricula;

}

struct Nota
{
    int Valor;
}