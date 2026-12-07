using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Janela de VITORIA / DERROTA. Ela e construida inteira por codigo na hora em que
/// aparece, entao NAO precisa montar nada na cena: basta os scripts "ganhar" e "morrer"
/// estarem no jogador, como ja estavam.
///
/// Tambem tem o tocador de sons (TocarSom). Os sons ficam em Assets/Resources/Sons.
/// </summary>
public class JanelaResultado : MonoBehaviour
{
    // ---------------------------------------------------------------- estado estatico

    private static JanelaResultado instancia;

    /// <summary>True assim que o jogador morreu ou venceu (evita disparar duas vezes).</summary>
    public static bool FimDeFase { get; private set; }

    public static void MarcarFim() { FimDeFase = true; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetarEstatico()
    {
        instancia = null;
        FimDeFase = false;
        SceneManager.sceneLoaded -= AoCarregarCena;
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    private static void AoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        FimDeFase = false;
    }

    // ---------------------------------------------------------------- sons

    /// <summary>Toca um som de Assets/Resources/Sons (ex: "splash_agua", "derrota", "vitoria").</summary>
    public static void TocarSom(string nome, float volume = 1f, float pitch = 1f)
    {
        AudioClip clip = Resources.Load<AudioClip>("Sons/" + nome);
        if (clip == null)
        {
            Debug.LogWarning("Som nao encontrado em Resources/Sons: " + nome);
            return;
        }

        GameObject go = new GameObject("Som_" + nome);
        AudioSource fonte = go.AddComponent<AudioSource>();
        fonte.clip = clip;
        fonte.volume = volume;
        fonte.pitch = pitch;
        fonte.spatialBlend = 0f;            // som 2D, ouvido igual em qualquer lugar
        fonte.ignoreListenerPause = true;   // continua tocando com o jogo pausado
        fonte.Play();
        Destroy(go, clip.length / Mathf.Max(0.1f, pitch) + 0.3f);
    }

    // ---------------------------------------------------------------- pontos

    /// <summary>Pontos juntados na fase atual.</summary>
    public static int PontosAtuais()
    {
        int doGerenciador = GerenciadorPontuacao.Instance != null ? GerenciadorPontuacao.Instance.PontosAtuais : 0;
        return Mathf.Max(doGerenciador, ItemPonto.PontosAtuais);
    }

    // ---------------------------------------------------------------- abrir a janela

    /// <param name="vitoria">true = janela de vitoria, false = janela de derrota</param>
    /// <param name="proximaFase">nome da proxima cena (so vitoria). Vazio = nao mostra o botao.</param>
    /// <param name="estrelas">estrelas ganhas, de 1 a 3 (so vitoria)</param>
    /// <param name="metaTresEstrelas">pontos necessarios para 3 estrelas (so vitoria, aparece na janela)</param>
    public static void Mostrar(bool vitoria, string proximaFase = "", int estrelas = 0, int metaTresEstrelas = 0)
    {
        if (instancia != null) return;

        FimDeFase = true;

        GameObject go = new GameObject("JanelaResultado");
        instancia = go.AddComponent<JanelaResultado>();
        instancia.Construir(vitoria, proximaFase, estrelas, PontosAtuais(), metaTresEstrelas);
    }

    // ---------------------------------------------------------------- visual

    private static readonly Color CorVitoria = new Color(0.16f, 0.72f, 0.95f);
    private static readonly Color CorDerrota = new Color(0.90f, 0.27f, 0.32f);
    private static readonly Color CorTexto = new Color(0.10f, 0.22f, 0.38f);

    private static Sprite spriteArredondado;

    private RectTransform janela;
    private Image fundoEscuro;

    private void Construir(bool vitoria, string proximaFase, int estrelas, int pontos, int meta)
    {
        GaranteEventSystem();

        // Canvas por cima de tudo
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;

        CanvasScaler escala = gameObject.AddComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1080f, 1920f);
        escala.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // nunca corta, em qualquer formato de tela

        gameObject.AddComponent<GraphicRaycaster>();

        Color corTema = vitoria ? CorVitoria : CorDerrota;

        // Fundo escurecido (tambem bloqueia cliques no jogo)
        fundoEscuro = CriarImagem("Fundo", transform, new Color(0f, 0f, 0f, 0f));
        fundoEscuro.sprite = null; // retangulo liso, sem cantos arredondados
        Esticar(fundoEscuro.rectTransform);

        // Janela: borda colorida + miolo claro
        Image borda = CriarImagem("Janela", fundoEscuro.transform, corTema);
        janela = borda.rectTransform;
        janela.sizeDelta = new Vector2(860f, vitoria ? 1200f : 880f);
        janela.anchoredPosition = Vector2.zero;
        borda.type = Image.Type.Sliced;

        Image miolo = CriarImagem("Miolo", janela, new Color(0.94f, 0.985f, 1f));
        miolo.type = Image.Type.Sliced;
        Esticar(miolo.rectTransform);
        miolo.rectTransform.offsetMin = new Vector2(14f, 14f);
        miolo.rectTransform.offsetMax = new Vector2(-14f, -14f);

        // Faixa de titulo
        Image faixa = CriarImagem("Faixa", janela, corTema);
        faixa.type = Image.Type.Sliced;
        faixa.rectTransform.anchorMin = new Vector2(0f, 1f);
        faixa.rectTransform.anchorMax = new Vector2(1f, 1f);
        faixa.rectTransform.pivot = new Vector2(0.5f, 1f);
        faixa.rectTransform.sizeDelta = new Vector2(0f, 230f);
        faixa.rectTransform.anchoredPosition = Vector2.zero;

        CriarTexto("Titulo", faixa.transform,
            vitoria ? "VITÓRIA!" : "VOCÊ PERDEU",
            vitoria ? 120f : 100f, Color.white, Vector2.zero, new Vector2(800f, 200f));

        float y;                 // posicao do primeiro botao
        float passo;             // distancia entre botoes
        Image[] estrelasImgs = null;

        if (vitoria)
        {
            CriarTexto("Subtitulo", janela, "Fase concluída!", 58f, CorTexto,
                new Vector2(0f, 310f), new Vector2(760f, 100f));

            // Estrelas: comecam apagadas e acendem uma a uma (AnimarEstrelas)
            estrelasImgs = EstrelasUI.CriarLinha(janela, 0, 150f, new Vector2(0.5f, 0.5f), new Vector2(0f, 190f));

            CriarTexto("Pontos", janela, "Pontos: " + pontos, 64f, corTema,
                new Vector2(0f, 70f), new Vector2(760f, 100f));

            y = -80f;
            passo = 160f;
        }
        else
        {
            CriarTexto("Subtitulo", janela, "Você caiu na água...", 58f, CorTexto,
                new Vector2(0f, 190f), new Vector2(760f, 100f));

            if (pontos > 0)
            {
                CriarTexto("Pontos", janela, "Pontos: " + pontos, 64f, corTema,
                    new Vector2(0f, 90f), new Vector2(760f, 100f));
            }

            y = -40f;
            passo = 165f;
        }

        // Botoes (de cima para baixo)
        if (vitoria)
        {
            if (!string.IsNullOrEmpty(proximaFase) && Application.CanStreamedLevelBeLoaded(proximaFase))
            {
                CriarBotao("Próxima fase", janela, new Vector2(0f, y), CorVitoria, () => IrPara(proximaFase));
                y -= passo;
            }
            CriarBotao("Jogar de novo", janela, new Vector2(0f, y), new Color(0.30f, 0.75f, 0.45f), Recarregar);
            y -= passo;
        }
        else
        {
            CriarBotao("Tentar de novo", janela, new Vector2(0f, y), CorDerrota, Recarregar);
            y -= passo;
        }

        CriarBotao("Menu", janela, new Vector2(0f, y), new Color(0.40f, 0.50f, 0.65f), AbrirMenu);

        // Pausa o jogo e anima a entrada
        Time.timeScale = 0f;
        janela.localScale = Vector3.zero;
        StartCoroutine(AnimarEntrada());

        if (estrelasImgs != null)
            StartCoroutine(AnimarEstrelas(estrelasImgs, Mathf.Clamp(estrelas, 0, 3)));
    }

    private IEnumerator AnimarEstrelas(Image[] imagens, int ganhas)
    {
        yield return new WaitForSecondsRealtime(0.6f);

        for (int i = 0; i < ganhas && i < imagens.Length; i++)
        {
            imagens[i].color = EstrelasUI.Dourada;
            TocarSom("estrela", 0.9f, 1f + 0.18f * i);

            // Estrela "pula": nasce grande e assenta no tamanho normal
            RectTransform rt = imagens[i].rectTransform;
            const float duracao = 0.3f;
            float t = 0f;
            while (t < duracao)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / duracao);
                float suave = 1f - Mathf.Pow(1f - p, 3f);
                rt.localScale = Vector3.one * Mathf.Lerp(1.9f, 1f, suave);
                yield return null;
            }
            rt.localScale = Vector3.one;

            yield return new WaitForSecondsRealtime(0.15f);
        }
    }

    private IEnumerator AnimarEntrada()
    {
        const float duracao = 0.4f;
        float t = 0f;
        while (t < duracao)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / duracao);

            // "EaseOutBack": passa um pouquinho do tamanho e assenta (efeito de pulo)
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float escala = 1f + c3 * Mathf.Pow(p - 1f, 3f) + c1 * Mathf.Pow(p - 1f, 2f);

            janela.localScale = Vector3.one * escala;
            fundoEscuro.color = new Color(0f, 0f, 0f, 0.65f * p);
            yield return null;
        }
        janela.localScale = Vector3.one;
        fundoEscuro.color = new Color(0f, 0f, 0f, 0.65f);
    }

    // ---------------------------------------------------------------- acoes dos botoes

    private void Recarregar()
    {
        IrPara(SceneManager.GetActiveScene().name);
    }

    private void IrPara(string cena)
    {
        Time.timeScale = 1f;
        FimDeFase = false;
        TelaCarregamento.Carregar(cena);
    }

    private void AbrirMenu()
    {
        Time.timeScale = 1f;
        FimDeFase = false;

        if (Application.CanStreamedLevelBeLoaded("menu")) TelaCarregamento.Carregar("menu");
        else if (Application.CanStreamedLevelBeLoaded("menuinicial")) TelaCarregamento.Carregar("menuinicial");
        else SceneManager.LoadScene(0); // a primeira cena do Build Settings
    }

    private void OnDestroy()
    {
        if (instancia == this) instancia = null;
    }

    // ---------------------------------------------------------------- helpers de UI

    private static void GaranteEventSystem()
    {
        if (EventSystem.current != null) return;

        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        InputSystemUIInputModule modulo = es.AddComponent<InputSystemUIInputModule>();
        modulo.AssignDefaultActions();
    }

    private static Sprite SpriteArredondado()
    {
        if (spriteArredondado != null) return spriteArredondado;

        const int tamanho = 64;
        const int raio = 28;
        Texture2D tex = new Texture2D(tamanho, tamanho, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        Color[] pixels = new Color[tamanho * tamanho];
        for (int y = 0; y < tamanho; y++)
        {
            for (int x = 0; x < tamanho; x++)
            {
                float px = x + 0.5f;
                float py = y + 0.5f;
                float cx = Mathf.Clamp(px, raio, tamanho - raio);
                float cy = Mathf.Clamp(py, raio, tamanho - raio);
                float dist = Vector2.Distance(new Vector2(px, py), new Vector2(cx, cy));
                float alfa = Mathf.Clamp01(raio - dist + 0.5f);
                pixels[y * tamanho + x] = new Color(1f, 1f, 1f, alfa);
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();

        spriteArredondado = Sprite.Create(tex, new Rect(0, 0, tamanho, tamanho), new Vector2(0.5f, 0.5f),
            100f, 0, SpriteMeshType.FullRect, new Vector4(raio, raio, raio, raio));
        return spriteArredondado;
    }

    private static Image CriarImagem(string nome, Transform pai, Color cor)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(pai, false);
        Image img = go.GetComponent<Image>();
        img.sprite = SpriteArredondado();
        img.color = cor;
        return img;
    }

    private static void Esticar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static TextMeshProUGUI CriarTexto(string nome, Transform pai, string conteudo, float tamanhoFonte,
        Color cor, Vector2 posicao, Vector2 tamanho)
    {
        GameObject go = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(pai, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = posicao;
        rt.sizeDelta = tamanho;

        TextMeshProUGUI txt = go.GetComponent<TextMeshProUGUI>();
        txt.text = conteudo;
        txt.fontSize = tamanhoFonte;
        txt.fontStyle = FontStyles.Bold;
        txt.alignment = TextAlignmentOptions.Center;
        txt.color = cor;
        txt.raycastTarget = false;
        return txt;
    }

    private static void CriarBotao(string rotulo, Transform pai, Vector2 posicao, Color cor, UnityEngine.Events.UnityAction aoClicar)
    {
        Image img = CriarImagem("Botao_" + rotulo, pai, cor);
        img.type = Image.Type.Sliced;
        img.rectTransform.anchoredPosition = posicao;
        img.rectTransform.sizeDelta = new Vector2(640f, 130f);

        Button botao = img.gameObject.AddComponent<Button>();
        botao.targetGraphic = img;
        botao.onClick.AddListener(aoClicar);

        CriarTexto("Texto", img.transform, rotulo, 62f, Color.white, Vector2.zero, new Vector2(600f, 120f));
    }
}
