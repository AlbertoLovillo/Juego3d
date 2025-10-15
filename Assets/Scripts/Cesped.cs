using UnityEngine;
using UnityEngine.SceneManagement;

public class Cesped : MonoBehaviour
{   
    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform.CompareTag("Esfera"))
        {
            SceneManager.LoadScene("Nivel1");
        }
    }
}
