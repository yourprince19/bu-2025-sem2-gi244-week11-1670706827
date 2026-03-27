using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody rb;
   
    private InputAction moveAction;
    private InputAction smashAction;
    private InputAction breakAction;

    public bool hasPowerup = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Transform focalPoint;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("focalPoint").transform;

        moveAction = InputSystem.actions.FindAction("Move");
        smashAction = InputSystem.actions.FindAction("Smash");
        breakAction = InputSystem.actions.FindAction("Break");
    }

    // Update is called once per frame
    void Update()
    {
        var move = moveAction.ReadValue<Vector2>();
        rb.AddForce(move.y * speed * focalPoint.forward);
        if (breakAction.IsPressed())
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            var rb = collision.gameObject.GetComponent<Rigidbody>();
            var dir = collision.transform.position -transform.position;
            rb.AddForce(5 * dir.normalized , ForceMode.Impulse);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PowerUp"))
        {
            hasPowerup = true;
            Destroy(other.gameObject);
        if (countdownRoutine != null)
            {
                StopCoroutine(countdownRoutine);
            }
        countdownRoutine
        }
    }
    IEnumerator PowerUpCountDown()
    {
        yield return new WaitForSeconds(10f);
        hasPowerup = false;
    }

}

