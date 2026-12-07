using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


[RequireComponent(typeof(Button))]
public class BotaoFase : MonoBehaviour
{
    
    public string nomeDaCena;

    
    public int numeroFase = 1;

    
    public GameObject iconeCadeado;

    private Button botao;

    void Start()
    {
        botao = GetComponent<Button>();
        AtualizarEstadoDoBotao();
        MostrarEstrelas();
    }

    // Mostra as estrelas conquistadas nesta fase (so aparece depois de completar)
    void MostrarEstrelas()
    {
        int estrelas = ProgressoFases.EstrelasDaFase(numeroFase);
        if (estrelas <= 0) return;

        EstrelasUI.CriarLinha(transform, estrelas, 56f, new Vector2(1f, 0.5f), new Vector2(-130f, 0f));
    }

    void AtualizarEstadoDoBotao()
    {
        bool desbloqueada = ProgressoFases.FaseEstaDesbloqueada(numeroFase);
        botao.interactable = desbloqueada;

        if (iconeCadeado != null)
        {
            iconeCadeado.SetActive(!desbloqueada);
        }
    }

    
    public void CarregarFase()
    {
        if (!ProgressoFases.FaseEstaDesbloqueada(numeroFase))
        {
            Debug.Log($"Fase {numeroFase} ainda est\u00e1 bloqueada!");
            return;
        }

        TelaCarregamento.Carregar(nomeDaCena);
    }
}