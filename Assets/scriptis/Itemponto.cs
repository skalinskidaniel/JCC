using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Collider))]
public class ItemPonto : MonoBehaviour
{
    public int valorPontos = 10;
    public bool destruirAoColetar = true;

    public TMP_Text textoPontos;

    private static int pontos = 0;

    // ---- Reinicio dos pontos ----
    // Morreu, completou a fase ou voltou ao menu = sempre carrega uma cena.
    // A cada cena carregada os pontos voltam a zero.

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Inicializar()
    {
        pontos = 0;
        SceneManager.sceneLoaded -= AoCarregarCena;
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    private static void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        pontos = 0;
    }

    /// <summary>Pontos juntados na fase atual.</summary>
    public static int PontosAtuais => pontos;

    /// <summary>Zera os pontos na hora (se precisar chamar de outro script).</summary>
    public static void ResetarPontos()
    {
        pontos = 0;
    }

    void Start()
    {
        AtualizarTexto();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        pontos += valorPontos;

        // Mantem o GerenciadorPontuacao (e o HUDPontuacao) em dia, se existirem na cena
        if (GerenciadorPontuacao.Instance != null)
            GerenciadorPontuacao.Instance.AdicionarPontos(valorPontos);

        AtualizarTexto();

        if (destruirAoColetar)
            Destroy(gameObject);
    }

    void AtualizarTexto()
    {
        if (textoPontos != null)
        {
            textoPontos.text = "Pontos: " + pontos;
        }
    }
}
