using UnityEngine;
using UnityEngine.Windows.Speech;

public class BolaBoliche : MonoBehaviour
{
    public float speed = 10f;
    public float lancamentoBola = 20f;
    private Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();    
    }

    // Update is called once per frame
    void Update()
    {
        Movimento();
        LancamentoBola();
    }
    void Movimento()
    {
        float posicaoXatual = transform.position.x;
        if (posicaoXatual < 8 && Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
        else if (posicaoXatual > -8 && Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
    }
    void LancamentoBola()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.forward * lancamentoBola, ForceMode.VelocityChange);
        }
    }
}
