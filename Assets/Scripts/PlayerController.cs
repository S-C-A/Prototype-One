using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float speed = 5.0f;
    public float turnSpeed;
    private float momentum;
    public InputAction turnAction;
    public Vector2 turnInput;

    void Start()
    {
        turnAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        turnInput = turnAction.ReadValue<Vector2>();
        if (turnInput.y == 1)
        {
            momentum += speed * Time.deltaTime;
        }
        else if (turnInput.y == -1)
        {
            momentum -= speed * Time.deltaTime;
        }
        else
        {
            if (momentum > 0)
            {
                momentum -= (speed / 2) * Time.deltaTime;
            }
            else if (momentum < 0)
            {
                momentum += (speed / 2) * Time.deltaTime;
            }
        }

        transform.Translate(Vector3.forward * Time.deltaTime * momentum);
        transform.Rotate(Vector3.up * Time.deltaTime * turnSpeed * turnInput.x);
    }
}
