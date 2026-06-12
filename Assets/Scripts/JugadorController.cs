using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class JugadorController : MonoBehaviour
{
    public float velocidad;
    public Text textoContador;
    public Text textoGanar;
    public Text textoTiempo;
    public float tiempoLimite = 60f;

    private Rigidbody rb;
    private int contador;
    private int totalColeccionables;
    private float tiempoRestante;
    private bool juegoTerminado;

    void Start()
    {
        var hud = Object.FindObjectOfType<HudReferences>();
        if (hud != null)
        {
            textoContador = hud.textoContador;
            textoTiempo = hud.textoTiempo;
            textoGanar = hud.textoGanar;
        }

        rb = GetComponent<Rigidbody>();
        contador = 0;
        totalColeccionables = GameObject.FindGameObjectsWithTag("Coleccionable").Length;
        if (tiempoLimite <= 0f) tiempoLimite = 60f;
        tiempoRestante = tiempoLimite;
        juegoTerminado = false;
        UpdateScoreText();
        UpdateTimeText();
        if (textoGanar != null) textoGanar.text = "";
    }

    void Update()
    {
        if (juegoTerminado) return;
        tiempoRestante -= Time.deltaTime;
        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            UpdateTimeText();
            LoseGame();
            return;
        }
        UpdateTimeText();
    }

    void FixedUpdate()
    {
        if (juegoTerminado) return;
        float movimientoH = 0f;
        float movimientoV = 0f;
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) movimientoH -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) movimientoH += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) movimientoV -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) movimientoV += 1f;
        }
        Vector3 movimiento = new Vector3(movimientoH, 0.0f, movimientoV);
        rb.AddForce(movimiento * velocidad);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coleccionable"))
        {
            other.gameObject.SetActive(false);
            contador = contador + 1;
            UpdateScoreText();
        }
    }

    void UpdateScoreText()
    {
        if (textoContador != null)
            textoContador.text = "Coleccionables: " + contador.ToString() + " / " + totalColeccionables.ToString();
        if (totalColeccionables > 0 && contador >= totalColeccionables && !juegoTerminado)
        {
            juegoTerminado = true;
            if (textoGanar != null) textoGanar.text = "\u00A1Ganaste!";
            StartCoroutine(ReturnToSelector());
        }
    }

    void UpdateTimeText()
    {
        if (textoTiempo != null)
            textoTiempo.text = "Tiempo: " + Mathf.CeilToInt(tiempoRestante).ToString();
    }

    void LoseGame()
    {
        juegoTerminado = true;
        if (textoGanar != null) textoGanar.text = "\u00A1Perdiste!";
        StartCoroutine(ReturnToSelector());
    }

    IEnumerator ReturnToSelector()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("SelectorNiveles");
    }
}
