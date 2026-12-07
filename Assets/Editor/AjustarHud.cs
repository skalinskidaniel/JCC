#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menu: Roll That > Ajustar HUD da cena aberta
///
/// Faz todos os elementos da HUD ficarem SEMPRE no mesmo lugar da tela (mesma proporcao),
/// em qualquer resolucao ou formato de tela:
///  1) Canvas Scaler vira "Scale With Screen Size" (Match = Expand, nada fica cortado);
///  2) cada elemento filho do Canvas passa a ser ancorado na propria posicao
///     (ex: "30% da largura, 80% da altura") em vez de "centro + pixels".
///
/// COMO USAR: abra a cena, deixe a aba Game na resolucao em que voce montou a HUD
/// (ex: 1080x1920) e clique no menu. Pode rodar de novo sem problema.
/// </summary>
public static class AjustarHud
{
    [MenuItem("Roll That/Ajustar HUD da cena aberta")]
    public static void Ajustar()
    {
        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        int elementos = 0;
        int telas = 0;

        foreach (Canvas canvas in canvases)
        {
            if (!canvas.isRootCanvas || canvas.renderMode == RenderMode.WorldSpace) continue;

            RectTransform raiz = canvas.GetComponent<RectTransform>();
            Vector2 tam = raiz.rect.size;
            if (tam.x <= 0f || tam.y <= 0f) continue;

            // 1) Ancora os filhos ANTES de mexer no scaler (usa o tamanho atual do canvas)
            foreach (Transform t in raiz)
            {
                RectTransform filho = t as RectTransform;
                if (filho == null) continue;
                if (filho.anchorMin != filho.anchorMax) continue; // esticado: ja e proporcional

                Vector2 ponto = new Vector2(
                    filho.anchorMin.x * tam.x + filho.anchoredPosition.x,
                    filho.anchorMin.y * tam.y + filho.anchoredPosition.y);
                Vector2 novaAncora = new Vector2(ponto.x / tam.x, ponto.y / tam.y);
                Vector2 tamanho = filho.rect.size;

                Undo.RecordObject(filho, "Ajustar HUD");
                filho.anchorMin = novaAncora;
                filho.anchorMax = novaAncora;
                filho.anchoredPosition = Vector2.zero;
                filho.sizeDelta = tamanho;
                EditorUtility.SetDirty(filho);
                elementos++;
            }

            // 2) Canvas Scaler
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = Undo.AddComponent<CanvasScaler>(canvas.gameObject);
            Undo.RecordObject(scaler, "Ajustar HUD");

            if (scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize)
            {
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(Mathf.Round(tam.x), Mathf.Round(tam.y));
            }
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            EditorUtility.SetDirty(scaler);

            EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
            telas++;
        }

        EditorUtility.DisplayDialog("Roll That",
            "HUD ajustada!\n\nCanvas: " + telas + "\nElementos ancorados: " + elementos +
            "\n\nSalve a cena (Ctrl+S).", "OK");
    }
}
#endif
