public enum EscolhaJogador
{
    Pedra,
    Papel,
    Tesoura
}

public enum ResultadoJogo
{
    jogador1_Vence,
    Jogador2_Vence,
    Empate
}


public class ExecutaJogo
{
    public ResultadoJogo Jogar(EscolhaJogador jogador1, EscolhaJogador jogador2)
    {
        if (jogador1 == jogador2)
        {
            return ResultadoJogo.Empate;
        }



        if ((jogador1 == EscolhaJogador.Pedra && jogador2 == EscolhaJogador.Tesoura) ||
            (jogador1 == EscolhaJogador.Papel && jogador2 == EscolhaJogador.Pedra) ||
            (jogador1 == EscolhaJogador.Tesoura && jogador2 == EscolhaJogador.Papel))
        {
            return ResultadoJogo.jogador1_Vence;
        }

        return ResultadoJogo.Jogador2_Vence;
    }
}


