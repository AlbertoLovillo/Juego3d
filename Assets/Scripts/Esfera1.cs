using UnityEngine;
using UnityEngine.InputSystem;

public class Esfera1 : MonoBehaviour
{
    public Rigidbody rb;
    public Vector2 mov;
    private float movX;
    private float movY;
    private float velocidad = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnMove(InputValue movimientos)
    {
        mov = movimientos.Get<Vector2>();
        movX = mov.x;
        movY = mov.y;

        Debug.Log(movX + " " + movY);
    }

    private void FixedUpdate()
    {
        // Tambien posible hacer el el Update
        Vector3 movimiento = new Vector3(movX, 0, movY);
        rb.linearVelocity = movimiento * velocidad;

    }
}
