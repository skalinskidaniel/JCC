using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Usa o painel de carregamento que já existe na cena. Ao chamar
/// TelaCarregamento.Carregar("fase1"), mostra o painel, carrega a cena em
/// segundo plano e enche a barra com o progresso real do carregamento.
/// O painel fica escondido o tempo todo, menos durante o carregamento.
///
/// IMPORTANTE: coloque este script num objeto que fica SEMPRE ATIVO
/// (ex: um objeto vazio), e NÃO no próprio painel nem dentro dele.
/// </summary>
public class TelaCarregamento : MonoBehaviour
{
    public static TelaCarregamento Instance { get; private set; }

    [Header("Painel e barra (use um dos dois tipos de barra)")]
    [Tooltip("O painel inteiro de carregamento (fundo + barra). Fica escondido até o carregamento começar.")]
    [SerializeField] private GameObject painel;
    [Tooltip("Se a sua barra for um Slider, arraste aqui.")]
    [SerializeField] private Slider barraSlider;
    [Tooltip("Se a sua barra for uma Image com Image Type = Filled, arraste aqui. Não use junto com o Slider.")]
    [SerializeField] private Image barraImagem;

    [Header("Barra")]
    [Tooltip("Suavização do movimento da barra. Maior = acompanha o carregamento mais de perto.")]
    [SerializeField] private float suavizacaoBarra = 6f;
    [Tooltip("Tempo mínimo mostrando o painel, em segundos. Deixe 0 para a barra seguir só o carregamento real.")]
    [SerializeField] private float tempoMinimoExibicao = 0f;

    private bool carregando;

    private GameObject ObjetoVisual
    {
        get
        {
            if (painel != null) return painel;
            if (barraSlider != null) return barraSlider.gameObject;
            if (barraImagem != null) return barraImagem.gameObject;
            return null;
        }
    }

    private void Awake()
    {
        Instance = this;

        GameObject visual = ObjetoVisual;
        if (visual == gameObject)
        {
            Debug.LogWarning("TelaCarregamento está no mesmo objeto do painel/barra. Mova o script para um objeto vazio sempre ativo.", this);
            return;
        }

        // Esconde o painel/barra enquanto nada está carregando
        if (visual != null) visual.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    /// <summary>
    /// Troca de cena mostrando a barra. Se não existir tela de carregamento
    /// na cena atual, carrega a cena direto.
    /// </summary>
    public static void Carregar(string nomeCena)
    {
        if (Instance != null)
            Instance.Iniciar(nomeCena);
        else
            SceneManager.LoadScene(nomeCena);
    }

    private void Iniciar(string nomeCena)
    {
        if (carregando) return;
        carregando = true;

        Time.timeScale = 1f;
        AtualizarBarra(0f);

        GameObject visual = ObjetoVisual;
        if (visual != null) visual.SetActive(true);

        StartCoroutine(RotinaCarregamento(nomeCena));
    }

    private IEnumerator RotinaCarregamento(string nomeCena)
    {
        // Espera um frame para o painel aparecer antes de começar a carregar
        yield return null;

        AsyncOperation operacao = SceneManager.LoadSceneAsync(nomeCena);
        if (operacao == null)
        {
            Debug.LogError($"Não foi possível carregar a cena '{nomeCena}'. Ela está no Build Settings?");
            GameObject visual = ObjetoVisual;
            if (visual != null) visual.SetActive(false);
            carregando = false;
            yield break;
        }

        // Segura a troca de cena até a barra chegar ao fim
        operacao.allowSceneActivation = false;

        float tempo = 0f;
        float exibido = 0f;

        while (exibido < 1f)
        {
            tempo += Time.unscaledDeltaTime;

            // Enquanto allowSceneActivation é false, o progress da Unity para em 0.9
            float real = Mathf.Clamp01(operacao.progress / 0.9f);

            // Só deixa chegar a 100% depois do tempo mínimo (se houver um)
            float alvo = tempoMinimoExibicao > 0f
                ? Mathf.Min(real, Mathf.Clamp01(tempo / tempoMinimoExibicao))
                : real;

            exibido = Mathf.Lerp(exibido, alvo, 1f - Mathf.Exp(-suavizacaoBarra * Time.unscaledDeltaTime));
            if (alvo >= 1f && exibido > 0.995f) exibido = 1f;

            AtualizarBarra(exibido);
            yield return null;
        }

        // Um frame com a barra cheia antes de trocar de cena
        yield return null;
        operacao.allowSceneActivation = true;
    }

    private void AtualizarBarra(float valor)
    {
        if (barraSlider != null) barraSlider.value = valor;
        if (barraImagem != null) barraImagem.fillAmount = valor;
    }
}