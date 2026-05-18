using UnityEngine;

public class Player : MonoBehaviour
{

    Rigidbody rb;

    float xInput;
    float zInput;
     public float moveSpeed;

    public AudioClip coinSound;



    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        xInput = Input.GetAxis("Horizontal");
        zInput = Input.GetAxis("Vertical");
    }

    private void FixedUpdate()
    {
        float xVelocity = xInput * moveSpeed;
        float zVelocity = zInput * moveSpeed;

        rb.linearVelocity = new Vector3(xVelocity, rb.linearVelocity.y, zVelocity);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Coin")
        {
            Destroy(collision.gameObject);

        }
    }
}
