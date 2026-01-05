using System;
using System.Collections.Generic;
using System.Linq;

class Program
{

    static void Main()
    {

        ExecutaJogo jogar = new ExecutaJogo();
        var vencedor = jogar.Jogar(EscolhaJogador.Pedra, EscolhaJogador.Tesoura);
        Console.WriteLine($"O resultado é: {vencedor}");

    }

}