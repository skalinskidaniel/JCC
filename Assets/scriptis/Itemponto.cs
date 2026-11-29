
using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider))]
public class ItemPonto : MonoBehaviour
{
    public int valorPontos = 10;
    public bool destruirAoColetar = true;

    public TMP_Text textoPontos;

    private static int pontos = 0;

    void Start()
    {
        AtualizarTexto();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        pontos += valorPontos;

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
