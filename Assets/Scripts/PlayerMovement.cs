using UnityEngine;

/// <summary>
/// Script que controla el movimiento del jugador
/// </summary>
public class PlayerMovement : MonoBehaviour
{
    // Velocidad de movimiento del jugador
    public float speed;
    public int Movement = 10;

    // Update se ejecuta una vez por frame
    private void Update()
    {
        // Comprobamos qué tecla se está pulsando para el movimiento del jugador
        if (Input.GetKeyDown(KeyCode.W))
        {
            transform.Translate(Movement * Time.deltaTime,0,0);
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            transform.Translate(-Movement * Time.deltaTime, 0,0);
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            transform.Translate(0, 0,-Movement * Time.deltaTime);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            transform.Translate(0, 0, Movement * Time.deltaTime);
        }
    }
}