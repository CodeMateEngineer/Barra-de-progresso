using UnityEngine;
using UnityEngine.UI; // necessário para UI

public class ProgressBar : MonoBehaviour
{
    [Header("Configurações")]
    public float partidaDuracao = 120f; // duração da partida em segundos (ex: 2 minutos = 120 segundos)

    [Header("Referência da Barra de Progresso")]
    public Slider slider; // se for usar um Slider da UI
    // ou
    // public Image barraPreenchimento; // se for usar uma imagem com preenchimento (type = Filled)

    private float tempoInicio;
    private bool partidaAtiva = false;

    void Start()
    {
        IniciarPartida();
    }

    void Update()
    {
        if (partidaAtiva)
        {
            AtualizarBarra();
        }
    }

    void IniciarPartida()
    {
        tempoInicio = Time.time;
        partidaAtiva = true;
        AtualizarBarra(); // inicializa barra zerada
    }

    void AtualizarBarra()
    {
        float tempoDecorrido = Time.time - tempoInicio;
        float progresso = Mathf.Clamp01(tempoDecorrido / partidaDuracao);

        if (slider != null)
        {
            slider.value = progresso;
        }
        // Se estiver usando Image com fill:
        // if (barraPreenchimento != null)
        // {
        //     barraPreenchimento.fillAmount = progresso;
        // }

        if (tempoDecorrido >= partidaDuracao)
        {
            FinalizarPartida();
        }
    }

    void FinalizarPartida()
    {
        partidaAtiva = false;
        Debug.Log("Partida encerrada!");
        // Aqui você pode adicionar a lógica de término da partida
    }
}