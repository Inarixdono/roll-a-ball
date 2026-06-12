using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PauseMenu : MonoBehaviour
{
    public GameObject panelPausa;
    public GameObject primerBoton;

    private bool pausado;

    void Start()
    {
        pausado = false;
        if (panelPausa != null) panelPausa.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            if (pausado) Resume(); else Pause();
        }
    }

    public void Pause()
    {
        pausado = true;
        if (panelPausa != null) panelPausa.SetActive(true);
        Time.timeScale = 0f;
        if (primerBoton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(primerBoton);
    }

    public void Resume()
    {
        pausado = false;
        if (panelPausa != null) panelPausa.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToSelector()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SelectorNiveles");
    }
}
