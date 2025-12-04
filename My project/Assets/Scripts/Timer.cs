using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Sistema completo de timer com contagem regressiva, eventos e controle de estado
/// </summary>
[System.Serializable]
public class TimerEvent : UnityEvent<float> { }

public class Timer : MonoBehaviour
{
    #region Variáveis Serializadas
    
    [Header("🔧 Configurações do Timer")]
    [SerializeField] private float tempoInicial = 60f;
    [SerializeField] private bool iniciarAutomaticamente = true;
    [SerializeField] private bool contarEmEscalaDeTempo = true;
    
    [Header("📱 Configurações de UI")]
    [SerializeField] private TextMeshProUGUI textoTimer;
    [SerializeField] private bool mostrarMilissegundos = false;
    
    [Header("🎨 Configurações Visuais")]
    [SerializeField] private Color corNormal = Color.white;
    [SerializeField] private Color corAviso = Color.yellow;
    [SerializeField] private Color critico = Color.red;
    [SerializeField] private Color corFinalizado = Color.blue;
    
    [Header("⏰ Limites de Aviso")]
    [SerializeField] private float tempoAviso = 10f;
    [SerializeField] private float tempoCritico = 5f;
    
    [Header("🎯 Eventos")]
    [SerializeField] private UnityEvent onTimerIniciado;
    [SerializeField] private UnityEvent onTimerPausado;
    [SerializeField] private UnityEvent onTimerContinuado;
    [SerializeField] private UnityEvent onTimerReiniciado;
    [SerializeField] private UnityEvent onTimerFinalizado;
    [SerializeField] private TimerEvent onTimerAtualizado;
    [SerializeField] private UnityEvent onAvisoTempo;
    [SerializeField] private UnityEvent onTempoCritico;
    
    #endregion
    
    #region Propriedades Públicas
    
    /// <summary>
    /// Tempo restante atual em segundos
    /// </summary>
    public float TempoRestante { get; private set; }
    
    /// <summary>
    /// Tempo total inicial em segundos
    /// </summary>
    public float TempoTotal { get; private set; }
    
    /// <summary>
    /// Porcentagem do tempo restante (0 a 1)
    /// </summary>
    public float PorcentagemTempo
    {
        get
        {
            if (TempoTotal <= 0) return 0;
            return TempoRestante / TempoTotal;
        }
    }
    
    /// <summary>
    /// Se o timer está atualmente rodando
    /// </summary>
    public bool EstaRodando { get; private set; }
    
    /// <summary>
    /// Se o timer está pausado
    /// </summary>
    public bool EstaPausado { get; private set; }
    
    /// <summary>
    /// Se o timer já finalizou
    /// </summary>
    public bool EstaFinalizado { get; private set; }
    
    /// <summary>
    /// Se já passou pelo tempo de aviso
    /// </summary>
    public bool AvisoAtivado { get; private set; }
    
    /// <summary>
    /// Se já passou pelo tempo crítico
    /// </summary>
    public bool CriticoAtivado { get; private set; }
    
    #endregion
    
    #region Variáveis Privadas
    
    private bool avisoDisparado = false;
    private bool criticoDisparado = false;
    private float tempoDecorrido = 0f;
    
    #endregion
    
    #region Métodos Unity
    
    private void Awake()
    {
        TempoTotal = tempoInicial;
        TempoRestante = tempoInicial;
    }
    
    private void Start()
    {
        ValidarComponentes();
        
        if (iniciarAutomaticamente)
        {
            IniciarTimer();
        }
        else
        {
            AtualizarDisplay();
        }
    }
    
    private void Update()
    {
        if (!EstaRodando || EstaPausado || EstaFinalizado) return;
        
        // Calcula delta time apropriado
        float deltaTime = contarEmEscalaDeTempo ? Time.deltaTime : Time.unscaledDeltaTime;
        
        // Atualiza tempo
        TempoRestante -= deltaTime;
        tempoDecorrido += deltaTime;
        
        // Verifica estados
        VerificarEstados();
        
        // Atualiza display
        AtualizarDisplay();
        
        // Dispara evento de atualização
        onTimerAtualizado?.Invoke(TempoRestante);
        
        // Verifica se finalizou
        if (TempoRestante <= 0)
        {
            FinalizarTimer();
        }
    }
    
    private void OnValidate()
    {
        // Garante que os tempos sejam positivos
        tempoInicial = Mathf.Max(0, tempoInicial);
        tempoAviso = Mathf.Max(0, tempoAviso);
        tempoCritico = Mathf.Max(0, tempoCritico);
        
        // Garante hierarquia correta dos tempos
        if (tempoCritico > tempoAviso)
        {
            tempoCritico = tempoAviso;
        }
    }
    
    #endregion
    
    #region Controle do Timer
    
    /// <summary>
    /// Inicia o timer
    /// </summary>
    public void IniciarTimer()
    {
        if (EstaRodando && !EstaPausado) return;
        
        EstaRodando = true;
        EstaPausado = false;
        EstaFinalizado = false;
        
        ResetarFlagsDeAviso();
        
        onTimerIniciado?.Invoke();
        
        AtualizarDisplay();
    }
    
    /// <summary>
    /// Pausa o timer
    /// </summary>
    public void PausarTimer()
    {
        if (!EstaRodando || EstaPausado || EstaFinalizado) return;
        
        EstaPausado = true;
        onTimerPausado?.Invoke();
    }
    
    /// <summary>
    /// Continua o timer se estiver pausado
    /// </summary>
    public void ContinuarTimer()
    {
        if (!EstaPausado || EstaFinalizado) return;
        
        EstaPausado = false;
        onTimerContinuado?.Invoke();
    }
    
    /// <summary>
    /// Reinicia o timer com o tempo inicial
    /// </summary>
    public void ReiniciarTimer()
    {
        ReiniciarTimer(tempoInicial);
    }
    
    /// <summary>
    /// Reinicia o timer com um tempo específico
    /// </summary>
    /// <param name="novoTempo">Novo tempo em segundos</param>
    public void ReiniciarTimer(float novoTempo)
    {
        TempoTotal = novoTempo;
        TempoRestante = novoTempo;
        tempoDecorrido = 0f;
        
        EstaFinalizado = false;
        EstaPausado = false;
        EstaRodando = true;
        
        ResetarFlagsDeAviso();
        ResetarCores();
        
        onTimerReiniciado?.Invoke();
        AtualizarDisplay();
    }
    
    /// <summary>
    /// Para completamente o timer
    /// </summary>
    public void PararTimer()
    {
        EstaRodando = false;
        EstaPausado = false;
        EstaFinalizado = true;
    }
    
    /// <summary>
    /// Finaliza o timer (quando chega a zero)
    /// </summary>
    private void FinalizarTimer()
    {
        TempoRestante = 0;
        EstaFinalizado = true;
        EstaRodando = false;
        
        if (textoTimer != null)
        {
            textoTimer.color = corFinalizado;
        }
        
        onTimerFinalizado?.Invoke();
        
        // Garante display correto
        AtualizarDisplay();
    }
    
    #endregion
    
    #region Manipulação de Tempo
    
    /// <summary>
    /// Adiciona tempo ao timer
    /// </summary>
    /// <param name="tempoExtra">Tempo a ser adicionado em segundos</param>
    public void AdicionarTempo(float tempoExtra)
    {
        if (EstaFinalizado) return;
        
        TempoRestante += tempoExtra;
        TempoTotal += tempoExtra;
        
        // Reseta flags de aviso se adicionou tempo suficiente
        if (TempoRestante > tempoAviso)
        {
            ResetarFlagsDeAviso();
            ResetarCores();
        }
        
        AtualizarDisplay();
    }
    
    /// <summary>
    /// Remove tempo do timer
    /// </summary>
    /// <param name="tempoRemover">Tempo a ser removido em segundos</param>
    public void RemoverTempo(float tempoRemover)
    {
        if (EstaFinalizado) return;
        
        TempoRestante = Mathf.Max(0, TempoRestante - tempoRemover);
        
        // Força verificação de estados
        VerificarEstados();
        AtualizarDisplay();
        
        // Se chegou a zero, finaliza
        if (TempoRestante <= 0)
        {
            FinalizarTimer();
        }
    }
    
    /// <summary>
    /// Define um novo tempo total
    /// </summary>
    /// <param name="novoTempoTotal">Novo tempo total em segundos</param>
    public void SetTempoTotal(float novoTempoTotal)
    {
        TempoTotal = Mathf.Max(0, novoTempoTotal);
        
        if (TempoRestante > TempoTotal)
        {
            TempoRestante = TempoTotal;
        }
        
        ResetarFlagsDeAviso();
        AtualizarDisplay();
    }
    
    #endregion
    
    #region UI e Display
    
    /// <summary>
    /// Atualiza o display do timer
    /// </summary>
    private void AtualizarDisplay()
    {
        if (textoTimer == null) return;
        
        textoTimer.text = FormatarTempo(TempoRestante);
    }
    
    /// <summary>
    /// Formata o tempo para string
    /// </summary>
    /// <param name="tempoEmSegundos">Tempo em segundos</param>
    /// <returns>String formatada</returns>
    private string FormatarTempo(float tempoEmSegundos)
    {
        if (tempoEmSegundos <= 0) return "00:00";
        
        int minutos = Mathf.FloorToInt(tempoEmSegundos / 60);
        int segundos = Mathf.FloorToInt(tempoEmSegundos % 60);
        
        if (mostrarMilissegundos && tempoEmSegundos < 60)
        {
            int milissegundos = Mathf.FloorToInt((tempoEmSegundos % 1) * 1000);
            return string.Format("{0:00}:{1:00}.{2:000}", minutos, segundos, milissegundos);
        }
        
        return string.Format("{0:00}:{1:00}", minutos, segundos);
    }
    
    /// <summary>
    /// Formata tempo estático (para uso externo)
    /// </summary>
    public static string FormatarTempoEstatico(float tempoEmSegundos, bool mostrarMs = false)
    {
        if (tempoEmSegundos <= 0) return "00:00";
        
        int minutos = Mathf.FloorToInt(tempoEmSegundos / 60);
        int segundos = Mathf.FloorToInt(tempoEmSegundos % 60);
        
        if (mostrarMs && tempoEmSegundos < 60)
        {
            int milissegundos = Mathf.FloorToInt((tempoEmSegundos % 1) * 1000);
            return string.Format("{0:00}:{1:00}.{2:000}", minutos, segundos, milissegundos);
        }
        
        return string.Format("{0:00}:{1:00}", minutos, segundos);
    }
    
    /// <summary>
    /// Atualiza a cor do timer baseado no tempo restante
    /// </summary>
    private void AtualizarCor()
    {
        if (textoTimer == null || EstaFinalizado) return;
        
        if (TempoRestante <= tempoCritico && !CriticoAtivado)
        {
            textoTimer.color = critico;
            CriticoAtivado = true;
        }
        else if (TempoRestante <= tempoAviso && !AvisoAtivado)
        {
            textoTimer.color = corAviso;
            AvisoAtivado = true;
        }
    }
    
    /// <summary>
    /// Reseta as cores para o estado normal
    /// </summary>
    private void ResetarCores()
    {
        if (textoTimer == null) return;
        
        textoTimer.color = corNormal;
    }
    
    #endregion
    
    #region Validação e Utilitários
    
    /// <summary>
    /// Valida componentes necessários
    /// </summary>
    private void ValidarComponentes()
    {
        if (textoTimer == null)
        {
            textoTimer = GetComponent<TextMeshProUGUI>();
            
            if (textoTimer == null)
            {
                Debug.LogWarning("Timer: TextMeshProUGUI não encontrado. Timer funcionará sem UI.", this);
            }
        }
    }
    
    /// <summary>
    /// Verifica e atualiza estados do timer
    /// </summary>
    private void VerificarEstados()
    {
        // Verifica tempo crítico
        if (TempoRestante <= tempoCritico && !criticoDisparado)
        {
            criticoDisparado = true;
            onTempoCritico?.Invoke();
        }
        
        // Verifica tempo de aviso
        if (TempoRestante <= tempoAviso && !avisoDisparado)
        {
            avisoDisparado = true;
            onAvisoTempo?.Invoke();
        }
        
        // Atualiza cor
        AtualizarCor();
    }
    
    /// <summary>
    /// Reseta flags de aviso
    /// </summary>
    private void ResetarFlagsDeAviso()
    {
        AvisoAtivado = false;
        CriticoAtivado = false;
        avisoDisparado = false;
        criticoDisparado = false;
    }
    
    #endregion
    
    #region Getters de Informação
    
    /// <summary>
    /// Obtém o tempo decorrido desde o início
    /// </summary>
    /// <returns>Tempo em segundos</returns>
    public float GetTempoDecorrido()
    {
        return tempoDecorrido;
    }
    
    /// <summary>
    /// Verifica se o tempo está no período de aviso
    /// </summary>
    /// <returns>True se estiver no período de aviso</returns>
    public bool IsTempoAviso()
    {
        return TempoRestante <= tempoAviso && TempoRestante > tempoCritico;
    }
    
    /// <summary>
    /// Verifica se o tempo está no período crítico
    /// </summary>
    /// <returns>True se estiver no período crítico</returns>
    public bool IsTempoCritico()
    {
        return TempoRestante <= tempoCritico && TempoRestante > 0;
    }
    
    /// <summary>
    /// Obtém o tempo formatado como string
    /// </summary>
    /// <returns>Tempo formatado</returns>
    public string GetTempoFormatado()
    {
        return FormatarTempo(TempoRestante);
    }
    
    #endregion
}