
using DefaultNamespace;
using UnityEngine;

public class PlayerController : Singleton<PlayerController>
{
    [SerializeField] private Bird m_Bird;
    [SerializeField] private float m_JumpForce = 5f;

    private bool m_BirdJump;

    void Update()
    {
        handleBirdJump();
    }
    

    void FixedUpdate()
    {
        if (m_BirdJump)
        {
            m_Bird.RigidBody2D.linearVelocity = Vector2.zero;
            m_Bird.RigidBody2D.AddForce(Vector2.up * m_JumpForce, ForceMode2D.Impulse);
            m_BirdJump = false;
        }
    }

    void handleBirdJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) 
            m_BirdJump = true;
    }
    
    
}
