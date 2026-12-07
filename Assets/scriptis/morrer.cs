using System.Collections;
using UnityEngine;

/// <summary>
/// Fica no jogador. Ao encostar num objeto com a tag "morre" (a agua): toca o som de
/// splash, deixa a bola afundar um instante e abre a JANELA DE DERROTA.
/// </summary>
public class morrer : MonoBehaviour
{
    [Tooltip("Nao e mais usado (a fase agora reinicia pelo botao da janela). Mantido so para nao perder o valor salvo nas cenas.")]
    public float atrasoParaReiniciar = 0f;

    [Tooltip("Segundos (em tempo real) entre cair e abrir a janela. Da tempo de ouvir o splash.")]
    public float atrasoParaJanela = 0.8f;

    [Tooltip("Ligado: qualquer objeto com a tag 'morre' toca o splash. Desligado: so toca se o objeto tiver 'agua' ou 'water' no nome ou na tag.")]
    public bool splashEmTudoQueMata = true;

    void OnTriggerEnter(Collider other)
    {
        if (JanelaResultado.FimDeFase) return;     // ja morreu ou ja venceu
        if (!other.CompareTag("morre")) return;

        JanelaResultado.MarcarFim();

        if (splashEmTudoQueMata || EhAgua(other))
            JanelaResultado.TocarSom("splash_agua");

        StartCoroutine(MostrarJanela());
    }

    private static bool EhAgua(Collider c)
    {
        string nome = c.gameObject.name.ToLowerInvariant();
        string tag = c.tag.ToLowerInvariant();
        return nome.Contains("agua") || nome.Contains("água") || nome.Contains("water")
            || tag.Contains("agua") || tag.Contains("water");
    }

    private IEnumerator MostrarJanela()
    {
        if (atrasoParaJanela > 0f)
            yield return new WaitForSecondsRealtime(atrasoParaJanela);

        JanelaResultado.TocarSom("derrota", 0.8f);   // toca junto com a janela, depois do splash
        JanelaResultado.Mostrar(false);
    }
}
