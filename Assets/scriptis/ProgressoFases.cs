using UnityEngine;


public static class ProgressoFases
{
    private const string CHAVE_FASE_MAXIMA = "FaseMaximaDesbloqueada";
    private const string PREFIXO_ESTRELAS = "EstrelasFase_";

    public static int FaseMaximaDesbloqueada
    {
        get => PlayerPrefs.GetInt(CHAVE_FASE_MAXIMA, 1);
        private set => PlayerPrefs.SetInt(CHAVE_FASE_MAXIMA, value);
    }
    
    public static bool FaseEstaDesbloqueada(int numeroFase)
    {
        return numeroFase <= FaseMaximaDesbloqueada;
    }
    
    public static void DesbloquearFase(int numeroFase)
    {
        if (numeroFase > FaseMaximaDesbloqueada)
        {
            FaseMaximaDesbloqueada = numeroFase;
            PlayerPrefs.Save();
        }
    }

    public static void ConcluirFase(int numeroFaseConcluida)
    {
        DesbloquearFase(numeroFaseConcluida + 1);
    }

    // ------------------------------------------------------------ estrelas

    /// <summary>Pontos necessarios para 3 estrelas em cada fase.</summary>
    public static int MetaTresEstrelas(int numeroFase)
    {
        switch (numeroFase)
        {
            case 1: return 10;
            case 2: return 60;
            case 3: return 70;   // ultima fase
            default: return 70;  // fases extras: mesma meta da ultima
        }
    }

    /// <summary>
    /// 3 estrelas = bateu a meta; 2 estrelas = metade da meta ou mais;
    /// 1 estrela = completou a fase.
    /// </summary>
    public static int CalcularEstrelas(int pontos, int metaTresEstrelas)
    {
        if (metaTresEstrelas <= 0 || pontos >= metaTresEstrelas) return 3;
        if (pontos >= Mathf.CeilToInt(metaTresEstrelas * 0.5f)) return 2;
        return 1;
    }

    /// <summary>Melhor resultado da fase (0 = ainda nao completada).</summary>
    public static int EstrelasDaFase(int numeroFase)
    {
        return PlayerPrefs.GetInt(PREFIXO_ESTRELAS + numeroFase, 0);
    }

    /// <summary>Salva so se for melhor que o resultado anterior.</summary>
    public static void SalvarEstrelas(int numeroFase, int estrelas)
    {
        if (estrelas > EstrelasDaFase(numeroFase))
        {
            PlayerPrefs.SetInt(PREFIXO_ESTRELAS + numeroFase, estrelas);
            PlayerPrefs.Save();
        }
    }

    public static void ResetarProgresso()
    {
        PlayerPrefs.DeleteKey(CHAVE_FASE_MAXIMA);
        for (int i = 1; i <= 50; i++) PlayerPrefs.DeleteKey(PREFIXO_ESTRELAS + i);
        PlayerPrefs.Save();
    }
}
