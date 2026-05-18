using UnityEngine;
using UnityEngine.SceneManagement;

public class Test : MonoBehaviour
{
    Rigidbody rb;
    public GameObject winText;
    float xInput;
    float zInput;

    public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            //Destroy(gameObject);
            //rb.AddForce(Vector3.up * 1000);
        }

       // rb.linearVelocity = Vector3.forward * 10;

        if (Input.GetKeyUp(KeyCode.R))
        {
            SceneManager.LoadScene("Level2");
        }

        xInput = Input.GetAxis("Horizontal");
        zInput = Input.GetAxis("Vertical");

        rb.AddForce(new Vector3(xInput, 0, zInput) * speed);
    }

    private void OnMouseDown()
    {
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            //Destroy(gameObject);
            Destroy(collision.gameObject);

            winText.SetActive(true);
        }
    }


}
