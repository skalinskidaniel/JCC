using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Desenha estrelas (sprite criado por codigo, sem precisar de imagem).
/// Usado na janela de vitoria e nos botoes de fase.
/// </summary>
public static class EstrelasUI
{
    public static readonly Color Dourada = new Color(1f, 0.80f, 0.12f);
    public static readonly Color Apagada = new Color(0.72f, 0.79f, 0.86f);

    private static Sprite estrela;

    public static Sprite SpriteEstrela()
    {
        if (estrela != null) return estrela;

        const int T = 128;
        Texture2D tex = new Texture2D(T, T, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        // Pontos da estrela de 5 pontas (10 vertices, alternando raio externo e interno)
        Vector2[] poly = new Vector2[10];
        float cx = T / 2f;
        float cy = T / 2f - 3f;
        float R = T * 0.47f;
        float r = R * 0.46f;
        for (int i = 0; i < 10; i++)
        {
            float ang = Mathf.PI / 2f + i * Mathf.PI / 5f;
            float raio = (i % 2 == 0) ? R : r;
            poly[i] = new Vector2(cx + Mathf.Cos(ang) * raio, cy + Mathf.Sin(ang) * raio);
        }

        Color[] pixels = new Color[T * T];
        for (int y = 0; y < T; y++)
        {
            for (int x = 0; x < T; x++)
            {
                // 3x3 amostras por pixel = borda suave
                int dentro = 0;
                for (int sy = 0; sy < 3; sy++)
                    for (int sx = 0; sx < 3; sx++)
                        if (DentroDoPoligono(poly, x + (sx + 0.5f) / 3f, y + (sy + 0.5f) / 3f)) dentro++;

                pixels[y * T + x] = new Color(1f, 1f, 1f, dentro / 9f);
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();

        estrela = Sprite.Create(tex, new Rect(0, 0, T, T), new Vector2(0.5f, 0.5f), 100f);
        return estrela;
    }

    private static bool DentroDoPoligono(Vector2[] p, float x, float y)
    {
        bool dentro = false;
        for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
        {
            if (((p[i].y > y) != (p[j].y > y)) &&
                (x < (p[j].x - p[i].x) * (y - p[i].y) / (p[j].y - p[i].y) + p[i].x))
                dentro = !dentro;
        }
        return dentro;
    }

    /// <summary>
    /// Cria uma linha de 3 estrelas. As primeiras "cheias" ficam douradas, as outras apagadas.
    /// </summary>
    public static Image[] CriarLinha(Transform pai, int cheias, float tamanho, Vector2 ancora, Vector2 posicao)
    {
        GameObject linha = new GameObject("Estrelas", typeof(RectTransform));
        linha.transform.SetParent(pai, false);
        RectTransform rl = linha.GetComponent<RectTransform>();
        rl.anchorMin = ancora;
        rl.anchorMax = ancora;
        rl.anchoredPosition = posicao;
        rl.sizeDelta = new Vector2(tamanho * 3.4f, tamanho);

        Image[] imagens = new Image[3];
        float passo = tamanho * 1.1f;
        for (int i = 0; i < 3; i++)
        {
            GameObject go = new GameObject("Estrela" + (i + 1), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(linha.transform, false);

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(tamanho, tamanho);
            rt.anchoredPosition = new Vector2((i - 1) * passo, 0f);

            Image img = go.GetComponent<Image>();
            img.sprite = SpriteEstrela();
            img.color = i < cheias ? Dourada : Apagada;
            img.raycastTarget = false;
            imagens[i] = img;
        }
        return imagens;
    }
}
