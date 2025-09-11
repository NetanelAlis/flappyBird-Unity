
using DefaultNamespace;
using UnityEngine;

public class PlayerController : Singleton<PlayerController>
{
    [SerializeField] private Bird m_Bird;
    [SerializeField] private float m_JumpForce = 5f;
    private bool m_BirdJump;
    private bool m_PlayerActive;

    void Start()
    {
        m_BirdJump = false;
        m_Bird.RigidBody2D.gravityScale = 0;
    }

    void Update()
    {
        if (GameManager.Instance.m_GameState == GameState.InProgress)
        {
            handleBirdJump();
        }
        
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
        if (Input.GetKeyDown(KeyCode.Space)) 
            m_BirdJump = true;
    }

    public void MakeActive()
    {
        m_PlayerActive = true;
        m_Bird.RigidBody2D.gravityScale = 2;
    }
    
}
