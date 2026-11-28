using UnityEngine;

public class JumpBoost : MonoBehaviour
{
    public float JumpForce  = 500f;
    private Rigidbody rb;

    void Start() {
        rb = GetComponent<Rigidbody>();
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("JumpBoost"))
        {
            rb.AddForce(Vector3.up * JumpForce);
        }
    }
}

