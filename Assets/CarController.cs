using UnityEngine;

public class CarController : MonoBehaviour
{
    public float motorForce = 8f;
    public float turnSpeed = 80f;

    Rigidbody rb;

    bool forward;
    bool reverse;
    bool left;
    bool right;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float move = 0;

        if (forward)
            move = motorForce;

        if (reverse)
            move = -motorForce;

        rb.MovePosition(
            rb.position +
            transform.forward * move * Time.fixedDeltaTime
        );

        float turn = 0;

        if (left)
            turn = -turnSpeed;

        if (right)
            turn = turnSpeed;

        Quaternion rot =
            Quaternion.Euler(
                0,
                turn * Time.fixedDeltaTime,
                0);

        rb.MoveRotation(rb.rotation * rot);
    }

    public void SetForward(bool value)
    {
        forward = value;
    }

    public void SetReverse(bool value)
    {
        reverse = value;
    }

    public void SetLeft(bool value)
    {
        left = value;
    }

    public void SetRight(bool value)
    {
        right = value;
    }
}