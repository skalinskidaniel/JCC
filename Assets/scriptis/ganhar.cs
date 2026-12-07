using System.Collections;
using UnityEngine;

/// <summary>
/// Fica no jogador. Ao encostar no objeto com a tag "ganhar": conta os pontos da fase,
/// calcula as ESTRELAS (1 a 3), salva o melhor resultado, toca o som de vitoria e abre
/// a JANELA DE VITORIA (com as estrelas e o botao de proxima fase).
/// </summary>
public class ganhar : MonoBehaviour
{
    [Tooltip("Nome da proxima cena. Se estiver vazio ou nao estiver no Build Settings, o botao 'Proxima fase' nao aparece.")]
    public string proximafase = "fase2";
    public int numeroFaseAtual = 1;

    [Tooltip("Pontos para 3 estrelas. Deixe 0 para usar a tabela: fase 1 = 10, fase 2 = 60, fase 3 = 70.")]
    public int pontosParaTresEstrelas = 0;

    [Tooltip("Segundos (em tempo real) entre encostar na chegada e abrir a janela.")]
    public float atrasoParaJanela = 0.4f;

    private int estrelasGanhas;
    private int metaUsada;

    void OnTriggerEnter(Collider other)
    {
        if (JanelaResultado.FimDeFase) return;     // ja morreu ou ja venceu
        if (!other.CompareTag("ganhar")) return;

        JanelaResultado.MarcarFim();
        ProgressoFases.ConcluirFase(numeroFaseAtual);

        int pontos = JanelaResultado.PontosAtuais();
        metaUsada = pontosParaTresEstrelas > 0 ? pontosParaTresEstrelas : ProgressoFases.MetaTresEstrelas(numeroFaseAtual);
        estrelasGanhas = ProgressoFases.CalcularEstrelas(pontos, metaUsada);
        ProgressoFases.SalvarEstrelas(numeroFaseAtual, estrelasGanhas);

        StartCoroutine(MostrarJanela());
    }

    private IEnumerator MostrarJanela()
    {
        if (atrasoParaJanela > 0f)
            yield return new WaitForSecondsRealtime(atrasoParaJanela);

        JanelaResultado.TocarSom("vitoria");
        JanelaResultado.Mostrar(true, proximafase, estrelasGanhas, metaUsada);
    }
}
