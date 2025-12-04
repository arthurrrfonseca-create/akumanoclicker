using UnityEngine;
using UnityEngine.SceneManagement;

public class BotoesMenu : MonoBehaviour
{
    [Header("Configurações de Cena")]
    [SerializeField] private string nomeCenaJogo = "Jogo";
    [SerializeField] private int indiceCenaJogo = 1;
    
    [Header("Configurações de Transição")]
    [SerializeField] private bool usarCarregamentoAssincrono = false;
    [SerializeField] private bool mostrarLogs = true;
    
    /// <summary>
    /// Inicia o jogo carregando a cena configurada
    /// </summary>
    public void IniciarJogo()
    {
        if (!string.IsNullOrEmpty(nomeCenaJogo))
        {
            CarregarCena(nomeCenaJogo);
        }
        else if (indiceCenaJogo >= 0)
        {
            CarregarCenaPorIndice(indiceCenaJogo);
        }
        else
        {
            Debug.LogError("Nenhuma cena configurada para iniciar o jogo!");
        }
    }
    
    /// <summary>
    /// Carrega uma cena pelo nome
    /// </summary>
    /// <param name="nomeCena">Nome da cena a ser carregada</param>
    public void CarregarCena(string nomeCena)
    {
        if (string.IsNullOrEmpty(nomeCena))
        {
            Debug.LogError("Nome da cena não pode ser vazio!");
            return;
        }
        
        if (mostrarLogs) Debug.Log($"Carregando cena: {nomeCena}");
        
        if (usarCarregamentoAssincrono)
        {
            SceneManager.LoadSceneAsync(nomeCena);
        }
        else
        {
            SceneManager.LoadScene(nomeCena);
        }
    }
    
    /// <summary>
    /// Carrega uma cena pelo índice
    /// </summary>
    /// <param name="indiceCena">Índice da cena no Build Settings</param>
    public void CarregarCenaPorIndice(int indiceCena)
    {
        if (indiceCena < 0 || indiceCena >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError($"Índice de cena inválido: {indiceCena}. Total de cenas: {SceneManager.sceneCountInBuildSettings}");
            return;
        }
        
        if (mostrarLogs) Debug.Log($"Carregando cena com índice: {indiceCena}");
        
        if (usarCarregamentoAssincrono)
        {
            SceneManager.LoadSceneAsync(indiceCena);
        }
        else
        {
            SceneManager.LoadScene(indiceCena);
        }
    }
    
    /// <summary>
    /// Reinicia a cena atual
    /// </summary>
    public void ReiniciarCenaAtual()
    {
        int cenaAtual = SceneManager.GetActiveScene().buildIndex;
        
        if (mostrarLogs) Debug.Log($"Reiniciando cena atual: {cenaAtual}");
        
        if (usarCarregamentoAssincrono)
        {
            SceneManager.LoadSceneAsync(cenaAtual);
        }
        else
        {
            SceneManager.LoadScene(cenaAtual);
        }
    }
    
    /// <summary>
    /// Sai do jogo (funciona no build final)
    /// </summary>
    public void SairDoJogo()
    {
        if (mostrarLogs) Debug.Log("Saindo do jogo...");
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    
    /// <summary>
    /// Volta para o menu principal (cena com índice 0)
    /// </summary>
    public void VoltarParaMenu()
    {
        CarregarCenaPorIndice(0);
    }
}