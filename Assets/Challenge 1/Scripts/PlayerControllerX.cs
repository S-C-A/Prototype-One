using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public float speed;
    public float rotationSpeed;
    public float verticalInput;
    public InputAction verticalAction;

    // Start is called before the first frame update
    void Start()
    {
        verticalAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        // get the user's vertical input
        verticalInput = verticalAction.ReadValue<float>();

        // move the plane forward at a constant rate
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // tilt the plane up/down based on up/down arrow keys
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime * verticalInput);
    }
}
