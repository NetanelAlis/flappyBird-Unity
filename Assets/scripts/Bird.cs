using UnityEngine;

public class Bird : MonoBehaviour{

[SerializeField] private Rigidbody2D m_RigidBody2D;
private readonly float gravity = 2f;

public Rigidbody2D RigidBody2D => m_RigidBody2D;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stayOnAir();
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameManager.Instance.GameOver();
        }
    }

    private void stayOnAir()
    {
        RigidBody2D.gravityScale = 0;
    }
}
