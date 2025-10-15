using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text textoPuntos;
    private int puntos;
    private int totalCubos;
    void Start()
    {
        puntos = 0;
        textoPuntos.text = puntos.ToString();
        totalCubos = transform.childCount;
    }

    private void Update()
    {
        if (puntos >= totalCubos)
        {
            //UnityEngine.SceneManagement.SceneManager.LoadScene("Nivel2");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
    public void SumaPuntos()
    {
        puntos++;
        textoPuntos.text = puntos.ToString();
    }
}
